#!/usr/bin/env python3
"""Offline preprocessing of the owner's Kling takes (the owner's "Animation Preprocessing Pipeline" of 2026-12-18).

For every look of tools/home-team/takes.json that carries "preprocess" (or every look named with --only), on the take
as delivered, still on its chroma background:

1. Input analysis: the stream's fps, size, frame count and timestamps; every frame decoded; the mean absolute
   difference (MAE) of each frame to the one before; active runs, static holds and near-duplicate frames
   (A, A', B, B', ...: a frame almost equal to the one before while both its neighbours move), and per run whether the
   cadence is paired (the take encoded at 24 fps with about 12 motion samples a second).
2. Motion interpolation: in a paired run each near-duplicate A' is replaced by the pose between A and B at t = 0.5,
   from bidirectional dense optical flow (DIS, medium preset, finest scale 0), the flows smoothed, both frames warped
   back to the middle with cv2.remap (bicubic) and blended where each is visible (forward-backward consistency); a large
   move (a jump) is first aligned by a similarity transform from tracked features (Lucas-Kanade, RANSAC), half of it
   applied to each side. Original frames, holds, timing and frame count stay.
3. Segmentation: the canonical Home Pose (the look's pose frame, 1 by default), each frame's distance to it (the
   silhouette's mismatch and the colour inside it), the actions as the runs away from the pose, in the take's order
   01 Idle, 02 Special and 03 Joy; anything else is flagged for review.
4. Home Pose consistency: an action that does not start or end on the pose is pulled to it over its first or last
   4-18 frames (by how far it is), along the same flow-based in-between with smoothstep easing, so its first and last
   frames are the pose.
5. Output, before the chroma key (which tools/heroanim/import-hero-video.mjs takes off): a lossless processed take
   (FFV1) and its manifest in content/work/home-team/<id>/, a report per take and per action
   (tools/home-team/reports/<id>.json and .md) and a side-by-side preview (left the take as delivered, right the
   processed one) in content/work/home-team/<id>/compare.mp4.

Run (needs ffmpeg, numpy and opencv-python-headless, see requirements.txt):

    python3 tools/home-team/preprocess.py [--only id,id] [--report-only] [--no-preview]

The importer then reads the processed take for such a look (its "preprocess" key) and the manifest's clips.
"""
import argparse
import hashlib
import json
import math
import os
import subprocess
import sys
from pathlib import Path

import cv2
import numpy as np

REPO = Path(__file__).resolve().parents[2]
CONFIG = REPO / 'tools/home-team/takes.json'
WORK = REPO / 'content/work/home-team'
REPORTS = REPO / 'tools/home-team/reports'

# Thresholds (MAE on 0-255 over the whole frame at the take's own size).
ACTIVE = 1.0          # a frame step above this moves
HOLD = 0.6            # a frame step below this is still
DUP_RATIO = 0.35      # a near-duplicate's step is under this share of both its neighbours'
PAIRED_SHARE = 0.3    # a run is paired when at least this share of its frames are near-duplicates...
PAIRED_GAPS = 0.7     # ...and at least this share of the gaps between them are exactly 2 frames
LARGE_MOVE = 8.0      # median flow on the figure (pixels at the take's size) above which the move is aligned first
FLOW_SIGMA = 1.5      # Gaussian smoothing of the flow fields
POSE_SIL = 0.6        # a frame is on the pose: silhouette mismatch under this % ...
POSE_COL = 6.0        # ... and colour MAE inside the figure under this
MIN_ACTION = 5        # an action is at least this many frames
MERGE_GAP = 8         # two runs off the pose this close are one action
REVIEW_SIL = 15.0     # a pose correction over this silhouette mismatch (%) is flagged for review
GHOST_LEVEL = 40.0    # two warped halves differing by more than this (0-255) at a pixel disagree there
ARTIFACT = 3.0        # an in-between where they disagree over more than this share (%) of the figure is flagged
ACTIONS = ['Idle', 'Special', 'Joy']
EDGE_SOFTNESS = 1.4   # the in-between figure's edge, in pixels (the takes' own edges are about as soft)
KEY = [np.zeros(3, np.float32)]  # the take's flat key colour (set per take)


def sha256(path):
    h = hashlib.sha256()
    with open(path, 'rb') as f:
        for chunk in iter(lambda: f.read(1 << 20), b''):
            h.update(chunk)
    return h.hexdigest()


def probe(path):
    out = subprocess.run(['ffprobe', '-v', 'error', '-select_streams', 'v:0', '-show_entries',
                          'stream=width,height,r_frame_rate,avg_frame_rate,nb_frames,duration,codec_name,pix_fmt',
                          '-of', 'json', str(path)], capture_output=True, check=True, text=True).stdout
    s = json.loads(out)['streams'][0]
    times = subprocess.run(['ffprobe', '-v', 'error', '-select_streams', 'v:0', '-show_entries',
                            'frame=best_effort_timestamp_time', '-of', 'csv=p=0', str(path)],
                           capture_output=True, check=True, text=True).stdout.split()
    num, den = (int(x) for x in s['r_frame_rate'].split('/'))
    fps = num / den
    stamps = [float(t) for t in times if t and t != 'N/A']
    steps = np.diff(stamps) if len(stamps) > 1 else np.array([1 / fps])
    return {
        'codec': s.get('codec_name'), 'pixFmt': s.get('pix_fmt'), 'width': int(s['width']), 'height': int(s['height']),
        'fps': fps, 'avgFps': s.get('avg_frame_rate'), 'frames': len(stamps), 'duration': float(s.get('duration', 0) or 0),
        'firstTimestamp': stamps[0] if stamps else 0.0,
        'uniformTimestamps': bool(np.all(np.abs(steps - 1 / fps) < 0.25 / fps)),
        'stepMin': float(steps.min()), 'stepMax': float(steps.max()),
    }


def decode(path, w, h):
    raw = subprocess.run(['ffmpeg', '-v', 'error', '-i', str(path), '-f', 'rawvideo', '-pix_fmt', 'rgb24', '-'],
                         capture_output=True, check=True).stdout
    return np.frombuffer(raw, np.uint8).reshape(-1, h, w, 3).copy()


def figure(frame, green):
    """The figure's mask: pixels where the key colour's share is low (as the importer's ratio key)."""
    f = frame.astype(np.float32)
    key = f[..., 1] if green else f[..., 2]
    other = np.maximum(f[..., 0], f[..., 2]) if green else np.maximum(f[..., 0], f[..., 1])
    return ((key - other) / (key + 15.0)) < 0.22


def mae(a, b, mask=None):
    d = np.abs(a.astype(np.int16) - b.astype(np.int16)).astype(np.float32)
    if mask is None:
        return float(d.mean())
    m = mask.astype(np.float32)
    return float((d.mean(axis=2) * m).sum() / max(1.0, m.sum()))


def pose_distance(a, pose, green, ma=None, mp=None):
    """Silhouette mismatch (%) and colour MAE inside the figures, at a quarter of the size."""
    sa = cv2.resize(a, None, fx=0.25, fy=0.25, interpolation=cv2.INTER_AREA)
    sp = cv2.resize(pose, None, fx=0.25, fy=0.25, interpolation=cv2.INTER_AREA)
    ma = figure(sa, green) if ma is None else ma
    mp = figure(sp, green) if mp is None else mp
    sil = float((ma != mp).mean() * 100.0)
    col = mae(sa, sp, ma | mp)
    return sil, col


# ---------------------------------------------------------------- optical flow

_dis = None


def dis():
    global _dis
    if _dis is None:
        _dis = cv2.DISOpticalFlow_create(cv2.DISOPTICAL_FLOW_PRESET_MEDIUM)
        _dis.setFinestScale(0)
    return _dis


def flow(a, b):
    ga = cv2.cvtColor(a, cv2.COLOR_RGB2GRAY)
    gb = cv2.cvtColor(b, cv2.COLOR_RGB2GRAY)
    f = dis().calc(ga, gb, None)
    return cv2.GaussianBlur(f, (0, 0), FLOW_SIGMA)


def remap(img, fx, fy, interp=cv2.INTER_CUBIC):
    return cv2.remap(img, fx, fy, interp, borderMode=cv2.BORDER_REPLICATE)


def blend_dense(a, b, t, green):
    """The frame at t between a and b: both warped back along the bidirectional flow and blended where each is seen.
    Returns the frame and the mean disagreement of the two warped halves inside the figure (an artifact gauge)."""
    if t <= 0.0:
        return a.copy(), 0.0
    if t >= 1.0:
        return b.copy(), 0.0
    h, w = a.shape[:2]
    f01 = flow(a, b)
    f10 = flow(b, a)
    gx, gy = np.meshgrid(np.arange(w, dtype=np.float32), np.arange(h, dtype=np.float32))
    # Flows from the in-between to each side (the quadratic approximation of the bidirectional flows).
    ft0 = -(1 - t) * t * f01 + t * t * f10
    ft1 = (1 - t) * (1 - t) * f01 - t * (1 - t) * f10
    w0 = remap(a, gx + ft0[..., 0], gy + ft0[..., 1]).astype(np.float32)
    w1 = remap(b, gx + ft1[..., 0], gy + ft1[..., 1]).astype(np.float32)
    # Where a side is occluded its flow does not come back (forward-backward check): lean on the other side there.
    back0 = remap(f10, gx + f01[..., 0], gy + f01[..., 1], cv2.INTER_LINEAR)
    back1 = remap(f01, gx + f10[..., 0], gy + f10[..., 1], cv2.INTER_LINEAR)
    e0 = np.linalg.norm(f01 + back0, axis=2)
    e1 = np.linalg.norm(f10 + back1, axis=2)
    e0t = remap(e0, gx + ft0[..., 0], gy + ft0[..., 1], cv2.INTER_LINEAR)
    e1t = remap(e1, gx + ft1[..., 0], gy + ft1[..., 1], cv2.INTER_LINEAR)
    # The share of side 0, (1 - t) e^(-e0/2) over the sum with t e^(-e1/2), in a form that never underflows where both
    # checks fail (the flat key colour, where the flow is arbitrary).
    z = np.clip((e0t - e1t) / 2.0, -30.0, 30.0)
    s0 = 1.0 / (1.0 + (t / (1.0 - t)) * np.exp(z))
    # Where the two warped halves still differ strongly (an eye opening, a head turning: no flow carries that) a blend
    # would show both, a ghost: there the nearer side is taken whole (the first at t = 0.5), eased over a few pixels.
    differ = cv2.GaussianBlur(np.abs(w0 - w1).mean(axis=2), (0, 0), 2.0)
    take = np.clip((differ - 0.6 * GHOST_LEVEL) / (0.8 * GHOST_LEVEL), 0.0, 1.0)
    s0 = s0 * (1.0 - take) + (1.0 if t <= 0.5 else 0.0) * take
    colour = w0 * s0[..., None] + w1 * (1.0 - s0)[..., None]
    if green is None:
        # A whole scene, no key colour (an avatar's loop): the colour is the frame.
        out = np.clip(colour + 0.5, 0, 255).astype(np.uint8)
        return out, float((np.abs(w0 - w1).mean(axis=2) > GHOST_LEVEL).mean() * 100.0)
    # The figure on its own: each side's silhouette carried along its flow, the in-between's outline from their signed
    # distances blended by t (no ghost edge where they disagree), the colour from the side that has the figure there
    # (both blended where both do, the nearest figure colour where neither), laid over the flat key colour.
    m0 = remap(figure(a, green).astype(np.float32), gx + ft0[..., 0], gy + ft0[..., 1], cv2.INTER_LINEAR) > 0.5
    m1 = remap(figure(b, green).astype(np.float32), gx + ft1[..., 0], gy + ft1[..., 1], cv2.INTER_LINEAR) > 0.5
    sd = (1 - t) * signed_distance(m0) + t * signed_distance(m1)
    alpha = np.clip(0.5 - sd / EDGE_SOFTNESS, 0.0, 1.0)
    only0, only1 = m0 & ~m1, m1 & ~m0
    colour[only0] = w0[only0]
    colour[only1] = w1[only1]
    missing = (alpha > 0) & ~m0 & ~m1
    if missing.any():
        known = np.clip(colour + 0.5, 0, 255).astype(np.uint8)
        colour = cv2.inpaint(known, missing.astype(np.uint8) * 255, 3, cv2.INPAINT_TELEA).astype(np.float32)
    out = colour * alpha[..., None] + KEY[0] * (1.0 - alpha[..., None])
    out = np.clip(out + 0.5, 0, 255).astype(np.uint8)
    # The ghost gauge: the share (%) of the figure where the two warped halves still disagree strongly (an eye that
    # opens, a head that turns: what no flow can carry).
    both = m0 & m1
    disagreement = float((np.abs(w0 - w1).mean(axis=2)[both] > GHOST_LEVEL).mean() * 100.0) if both.any() else 0.0
    return out, disagreement


def signed_distance(mask):
    """Distance to the mask's edge in pixels: positive outside, negative inside."""
    inside = mask.astype(np.uint8)
    out = cv2.distanceTransform(1 - inside, cv2.DIST_L2, 5)
    within = cv2.distanceTransform(inside, cv2.DIST_L2, 5)
    return out - within


def silhouette_iou(mask_a, mask_b, m=None):
    if m is not None:
        h, w = mask_a.shape
        mask_a = cv2.warpAffine(mask_a.astype(np.uint8), m[:2], (w, h), flags=cv2.INTER_NEAREST) > 0
    union = (mask_a | mask_b).sum()
    return float((mask_a & mask_b).sum() / union) if union else 1.0


def alignment(a, b, green):
    """An affine transform (3x3) taking a's figure onto b's for a large move, or None: the candidates are the
    Lucas-Kanade tracked features' full and partial (similarity) affine fits (RANSAC) and the fit of the silhouettes'
    extents; the one that lays a's silhouette best on b's wins, if it beats leaving it where it is."""
    ga = cv2.cvtColor(a, cv2.COLOR_RGB2GRAY)
    gb = cv2.cvtColor(b, cv2.COLOR_RGB2GRAY)
    ma, mb = figure(a, green), figure(b, green)
    candidates = []
    grow = cv2.dilate(ma.astype(np.uint8) * 255, np.ones((9, 9), np.uint8))
    pts = cv2.goodFeaturesToTrack(ga, maxCorners=500, qualityLevel=0.01, minDistance=5, mask=grow)
    if pts is not None and len(pts) >= 12:
        nxt, status, _ = cv2.calcOpticalFlowPyrLK(ga, gb, pts, None, winSize=(31, 31), maxLevel=5)
        good = status.reshape(-1) == 1
        p0, p1 = pts[good].reshape(-1, 2), nxt[good].reshape(-1, 2)
        if len(p0) >= 12:
            for fit in (cv2.estimateAffine2D, cv2.estimateAffinePartial2D):
                m, inliers = fit(p0, p1, method=cv2.RANSAC, ransacReprojThreshold=2.0)
                if m is not None and inliers is not None and int(inliers.sum()) >= 12:
                    candidates.append(np.vstack([m, [0, 0, 1]]))
    ya, xa = np.nonzero(ma)
    yb, xb = np.nonzero(mb)
    if len(xa) > 100 and len(xb) > 100:
        ax0, ax1, ay0, ay1 = np.percentile(xa, 0.5), np.percentile(xa, 99.5), np.percentile(ya, 0.5), np.percentile(ya, 99.5)
        bx0, bx1, by0, by1 = np.percentile(xb, 0.5), np.percentile(xb, 99.5), np.percentile(yb, 0.5), np.percentile(yb, 99.5)
        sx, sy = (bx1 - bx0) / max(1.0, ax1 - ax0), (by1 - by0) / max(1.0, ay1 - ay0)
        candidates.append(np.array([[sx, 0, bx0 - sx * ax0], [0, sy, by0 - sy * ay0], [0, 0, 1]], np.float64))
    best, score = None, silhouette_iou(ma, mb)
    for m in candidates:
        iou = silhouette_iou(ma, mb, m)
        if iou > score + 0.01:
            best, score = m, iou
    return best


def fraction(m, t):
    """The share t of an affine move: the matrix's linear blend with the identity (the shapes barely turn)."""
    return (1.0 - t) * np.eye(3) + t * m


def between(a, b, t, green):
    """The in-between at t; a large move is aligned by an affine transform first, its share t applied to a and the
    rest taken back off b. Returns (frame, disagreement, aligned). With green None the frames are whole scenes (no key
    colour): no alignment, no silhouette."""
    if green is None:
        out, dis_ = blend_dense(a, b, t, None)
        return out, dis_, False
    f = flow(cv2.resize(a, None, fx=0.5, fy=0.5), cv2.resize(b, None, fx=0.5, fy=0.5)) * 2.0
    mask = cv2.resize(figure(a, green).astype(np.uint8), (f.shape[1], f.shape[0])) > 0
    moved = float(np.median(np.linalg.norm(f[mask], axis=1))) if mask.any() else 0.0
    ma, mb = figure(a, green), figure(b, green)
    ya, yb = np.nonzero(ma)[0], np.nonzero(mb)[0]
    shift = abs(float(np.median(ya)) - float(np.median(yb))) if len(ya) and len(yb) else 0.0
    if max(moved, shift) > LARGE_MOVE:
        m = alignment(a, b, green)
        if m is not None:
            h, w = a.shape[:2]
            mt = fraction(m, t)
            at = cv2.warpAffine(a, mt[:2], (w, h), flags=cv2.INTER_CUBIC, borderMode=cv2.BORDER_REPLICATE)
            bt = cv2.warpAffine(b, (mt @ np.linalg.inv(m))[:2], (w, h), flags=cv2.INTER_CUBIC,
                                borderMode=cv2.BORDER_REPLICATE)
            out, dis_ = blend_dense(at, bt, t, green)
            return out, dis_, True
    out, dis_ = blend_dense(a, b, t, green)
    return out, dis_, False


# ---------------------------------------------------------------- analysis

def runs(flags):
    out, start = [], None
    for i, f in enumerate(list(flags) + [False]):
        if f and start is None:
            start = i
        elif not f and start is not None:
            out.append((start, i - 1))
            start = None
    return out


def analyse_motion(frames):
    n = len(frames)
    d = np.zeros(n, np.float32)
    for i in range(1, n):
        d[i] = mae(frames[i], frames[i - 1])
    dup = np.zeros(n, bool)
    for i in range(1, n - 1):
        lo = min(d[i - 1], d[i + 1])
        dup[i] = lo > ACTIVE and d[i] < DUP_RATIO * lo
    active = np.zeros(n, bool)
    for i in range(n):
        active[i] = max(d[i], d[i + 1] if i + 1 < n else 0.0) > ACTIVE
    holds = [r for r in runs(d < HOLD) if r[1] - r[0] >= 2]
    motion_runs = []
    for a, b in runs(active):
        idx = [i for i in range(a, b + 1) if dup[i]]
        gaps = np.diff(idx) if len(idx) > 1 else np.array([])
        paired = len(idx) >= PAIRED_SHARE * (b - a + 1) and len(idx) >= 3 and \
            (len(gaps) == 0 or float((gaps == 2).mean()) >= PAIRED_GAPS)
        motion_runs.append({'from': a + 1, 'to': b + 1, 'frames': b - a + 1, 'nearDuplicates': len(idx),
                            'paired': bool(paired)})
    return d, dup, active, holds, motion_runs


def segment(frames, pose_index, green):
    pose = frames[pose_index]
    sp = cv2.resize(pose, None, fx=0.25, fy=0.25, interpolation=cv2.INTER_AREA)
    mp = figure(sp, green)
    dist = [pose_distance(f, pose, green, mp=mp) for f in frames]
    on_pose = np.array([s < POSE_SIL and c < POSE_COL for s, c in dist])
    spans = [r for r in runs(~on_pose) if r[1] - r[0] + 1 >= MIN_ACTION and r[0] > pose_index]
    notes = []
    peak = lambda r: max(dist[i][1] for i in range(r[0], r[1] + 1))
    while len(spans) > len(ACTIONS):
        k = min(range(len(spans) - 1), key=lambda j: spans[j + 1][0] - spans[j][1])
        if spans[k + 1][0] - spans[k][1] <= MERGE_GAP:
            # An action that only brushes the pose on its way is one action.
            notes.append(f'actions {spans[k][0] + 1}-{spans[k][1] + 1} and {spans[k + 1][0] + 1}-{spans[k + 1][1] + 1} joined')
            spans[k:k + 2] = [(spans[k][0], spans[k + 1][1])]
        else:
            # Otherwise the faintest stir (a blink) is no action.
            weak = min(range(len(spans)), key=lambda j: peak(spans[j]))
            notes.append(f'a stir at {spans[weak][0] + 1}-{spans[weak][1] + 1} left out')
            del spans[weak]
    if len(spans) < len(ACTIONS):
        # Two actions that never pass the pose between them are split at the longest hold inside (a stance of its own);
        # the pose correction then takes each to the pose and back.
        d = np.zeros(len(frames), np.float32)
        for i in range(1, len(frames)):
            d[i] = mae(frames[i], frames[i - 1])
        while len(spans) < len(ACTIONS):
            k = max(range(len(spans)), key=lambda j: spans[j][1] - spans[j][0]) if spans else None
            if k is None:
                break
            a0, b0 = spans[k]
            holds = [h for h in runs(d[a0:b0 + 1] < HOLD) if h[1] - h[0] >= 3 and h[0] > MIN_ACTION and
                     (b0 - a0) - h[1] > MIN_ACTION]
            if not holds:
                break
            h0, h1 = max(holds, key=lambda h: h[1] - h[0])
            notes.append(f'actions split at the hold {a0 + h0 + 1}-{a0 + h1 + 1}, a stance off the pose')
            spans[k:k + 1] = [(a0, a0 + h0 - 1), (a0 + h1 + 1, b0)]
    if len(spans) < len(ACTIONS):
        notes.append(f'only {len(spans)} actions found away from the pose: review')
    clips = []
    for k, (a, b) in enumerate(spans[:len(ACTIONS)]):
        # From the last frame on the pose before it to the first one back on it (or the take's first or last frame).
        clips.append({'name': ACTIONS[k], 'from': max(1, a), 'to': min(len(frames), b + 2)})
    return clips, dist, notes, on_pose


def correction_length(sil, col):
    """4-18 frames by how far the pose is: the silhouette's mismatch (%) or the colour's (a turned head) / 6."""
    far = max(sil, col / 6.0)
    return 5 if far < 1.5 else 10 if far < 5.0 else 15


# ---------------------------------------------------------------- one take

def process(look, report_only, preview):
    lid = look['id']
    source = REPO / look['source']
    if sha256(source) != look['sha256']:
        raise SystemExit(f'{lid}: source changed: {look["source"]}')
    green = look['key']['channel'] == 'green'
    KEY[0] = np.array(look['key']['background'], np.float32)
    info = probe(source)
    frames = decode(source, info['width'], info['height'])
    n = len(frames)
    fps = info['fps']
    print(f'{lid}: {info["width"]}x{info["height"]} {fps:g} fps, {n} frames', flush=True)

    d, dup, active, holds, motion_runs = analyse_motion(frames)
    paired = np.zeros(n, bool)
    for r in motion_runs:
        if r['paired']:
            for i in range(r['from'] - 1, r['to']):
                paired[i] = dup[i]
    out = frames.copy()
    marks = [''] * n
    artifacts = []
    interpolated = []
    if not report_only:
        for i in np.flatnonzero(paired):
            frame, gauge, aligned = between(frames[i - 1], frames[i + 1], 0.5, green)
            out[i] = frame
            marks[i] = 'in-between' + (' (aligned)' if aligned else '')
            interpolated.append(int(i + 1))
            if gauge > ARTIFACT:
                artifacts.append({'frame': int(i + 1), 'kind': 'in-between', 'disagreement': round(gauge, 1)})

    pose_index = int(look.get('pose', 1)) - 1
    clips, dist, notes, _ = segment(out, pose_index, green)
    if look.get('clips') and not look.get('preprocess', {}).get('segment', True):
        clips = [dict(c) for c in look['clips']]
        notes.append('clips taken from takes.json')
    pose = out[pose_index]
    clip_reports = []
    for c in clips:
        a, b = c['from'] - 1, c['to'] - 1
        start_sil, start_col = pose_distance(out[a], pose, green)
        end_sil, end_col = pose_distance(out[b], pose, green)
        fixes = []
        if not report_only:
            length = b - a + 1
            if not (start_sil < POSE_SIL and start_col < POSE_COL):
                k = min(correction_length(start_sil, start_col), length // 2)
                for j in range(k):
                    t = j / k
                    e = t * t * (3 - 2 * t)
                    frame, gauge, _ = between(pose, out[a + j], e, green)
                    out[a + j] = frame
                    marks[a + j] = (marks[a + j] + ' ' if marks[a + j] else '') + 'from pose'
                    if gauge > ARTIFACT:
                        artifacts.append({'frame': a + j + 1, 'kind': 'from pose', 'disagreement': round(gauge, 1)})
                fixes.append({'end': 'start', 'frames': k, 'silhouette': round(start_sil, 2)})
                if start_sil > REVIEW_SIL:
                    notes.append(f'{c["name"]}: its start is far from the pose ({start_sil:.1f} %): review')
            if not (end_sil < POSE_SIL and end_col < POSE_COL):
                k = min(correction_length(end_sil, end_col), length // 2)
                for j in range(k):
                    t = (j + 1) / k
                    e = t * t * (3 - 2 * t)
                    at = b - k + 1 + j
                    frame, gauge, _ = between(out[at], pose, e, green)
                    out[at] = frame
                    marks[at] = (marks[at] + ' ' if marks[at] else '') + 'to pose'
                    if gauge > ARTIFACT:
                        artifacts.append({'frame': at + 1, 'kind': 'to pose', 'disagreement': round(gauge, 1)})
                fixes.append({'end': 'end', 'frames': k, 'silhouette': round(end_sil, 2)})
                if end_sil > REVIEW_SIL:
                    notes.append(f'{c["name"]}: its end is far from the pose ({end_sil:.1f} %): review')
        after_start = pose_distance(out[a], pose, green)
        after_end = pose_distance(out[b], pose, green)
        span = range(a, b + 1)
        dups_in = int(sum(dup[i] for i in span))
        moving = int(sum(active[i] for i in span))
        clip_reports.append({
            'name': c['name'], 'from': c['from'], 'to': c['to'], 'frames': b - a + 1,
            'duration': round((b - a + 1) / fps, 3), 'sourceFps': fps,
            'effectiveMotionFps': round(fps * (moving - dups_in) / moving, 1) if moving else fps,
            'nearDuplicates': dups_in, 'interpolated': int(sum(1 for i in span if 'in-between' in marks[i])),
            'poseAtStart': {'silhouette': round(start_sil, 2), 'colour': round(start_col, 1)},
            'poseAtEnd': {'silhouette': round(end_sil, 2), 'colour': round(end_col, 1)},
            'poseAtStartAfter': {'silhouette': round(after_start[0], 2), 'colour': round(after_start[1], 1)},
            'poseAtEndAfter': {'silhouette': round(after_end[0], 2), 'colour': round(after_end[1], 1)},
            'corrections': fixes,
            'artifacts': [x for x in artifacts if c['from'] <= x['frame'] <= c['to']],
        })

    if artifacts:
        notes.append(f'{len(artifacts)} frame(s) with parts no flow carries (an eye opening, a head turning), taken from '
                     f'the nearer frame there (see Artifacts): review')
    moving = int(active.sum())
    dups = int(dup.sum())
    report = {
        'id': lid, 'source': look['source'], 'sha256': look['sha256'], 'input': info,
        'effectiveMotionFps': round(fps * (moving - dups) / moving, 1) if moving else fps,
        'nearDuplicates': dups, 'interpolated': len(interpolated),
        'pairedRuns': sum(1 for r in motion_runs if r['paired']), 'runs': motion_runs,
        'holds': [{'from': a + 1, 'to': b + 1} for a, b in holds],
        'pose': pose_index + 1, 'clips': clip_reports, 'notes': notes,
        'opencv': cv2.__version__, 'numpy': np.__version__,
        'params': {'active': ACTIVE, 'hold': HOLD, 'dupRatio': DUP_RATIO, 'pairedShare': PAIRED_SHARE,
                   'pairedGaps': PAIRED_GAPS, 'largeMove': LARGE_MOVE, 'flowSigma': FLOW_SIGMA, 'poseSil': POSE_SIL,
                   'poseCol': POSE_COL, 'minAction': MIN_ACTION, 'mergeGap': MERGE_GAP, 'reviewSil': REVIEW_SIL, 'ghostLevel': GHOST_LEVEL, 'artifact': ARTIFACT,
                   'edgeSoftness': EDGE_SOFTNESS},
        'reportOnly': report_only,
    }
    REPORTS.mkdir(parents=True, exist_ok=True)
    (REPORTS / f'{lid}.json').write_text(json.dumps(report, indent=1, ensure_ascii=False) + '\n')
    (REPORTS / f'{lid}.md').write_text(markdown(report))
    if report_only:
        return report

    work = WORK / lid
    work.mkdir(parents=True, exist_ok=True)
    processed = work / 'processed.mkv'
    write_video(out, processed, fps, ['-c:v', 'ffv1', '-level', '3', '-pix_fmt', 'bgr0'])
    manifest = {
        'source': {'file': look['source'], 'sha256': look['sha256']},
        'processed': {'file': os.path.relpath(processed, REPO), 'sha256': sha256(processed)},
        'fps': fps, 'frames': n, 'pose': pose_index + 1,
        'clips': [{'name': c['name'], 'from': c['from'], 'to': c['to']} for c in clips],
    }
    (work / 'manifest.json').write_text(json.dumps(manifest, indent=1) + '\n')
    if preview:
        compare(frames, out, marks, clips, fps, work / 'compare.mp4')
    return report


def write_video(frames, path, fps, codec):
    h, w = frames.shape[1:3]
    proc = subprocess.Popen(['ffmpeg', '-v', 'error', '-y', '-f', 'rawvideo', '-pix_fmt', 'rgb24', '-s', f'{w}x{h}',
                             '-r', f'{fps:g}', '-i', '-', *codec, str(path)], stdin=subprocess.PIPE)
    for f in frames:
        proc.stdin.write(np.ascontiguousarray(f).tobytes())
    proc.stdin.close()
    if proc.wait() != 0:
        raise SystemExit('ffmpeg failed writing ' + str(path))


def compare(before, after, marks, clips, fps, path):
    """Left the take as delivered, right the processed one, with the frame, its action and what was done to it."""
    names = {}
    for c in clips:
        for i in range(c['from'] - 1, c['to']):
            names[i] = c['name']
    pad = 44
    frames = []
    for i, (a, b) in enumerate(zip(before, after)):
        h, w = a.shape[:2]
        canvas = np.zeros((h + pad, 2 * w + 8, 3), np.uint8)
        canvas[:] = (24, 30, 52)
        canvas[pad:, :w] = a
        canvas[pad:, w + 8:] = b
        cv2.putText(canvas, f'as delivered  {i + 1}', (10, 30), cv2.FONT_HERSHEY_SIMPLEX, 0.7, (255, 255, 255), 2)
        label = f'processed  {names.get(i, "rest")}' + (f'  [{marks[i]}]' if marks[i] else '')
        colour = (255, 214, 96) if marks[i] else (255, 255, 255)
        cv2.putText(canvas, label, (w + 18, 30), cv2.FONT_HERSHEY_SIMPLEX, 0.7, colour, 2)
        frames.append(canvas)
    write_video(np.stack(frames), path, fps, ['-c:v', 'libx264', '-crf', '17', '-pix_fmt', 'yuv420p'])


def markdown(r):
    i = r['input']
    lines = [f'# {r["id"]}', '',
             f'Source `{r["source"]}` (`{r["sha256"][:16]}…`): {i["width"]} × {i["height"]}, {i["fps"]:g} fps '
             f'({"uniform" if i["uniformTimestamps"] else "uneven"} timestamps), {i["frames"]} frames, '
             f'{i["duration"]:.2f} s, {i["codec"]} {i["pixFmt"]}.', '',
             f'Effective motion: {r["effectiveMotionFps"]} fps; near-duplicates {r["nearDuplicates"]}, '
             f'in paired runs {r["pairedRuns"]} of {len(r["runs"])}; interpolated {r["interpolated"]}'
             + (' (report only, nothing processed)' if r['reportOnly'] else '') + '.', '',
             f'Home Pose: frame {r["pose"]}.', '',
             '| Action | Frames | Duration | Motion fps | Near-dup | Interpolated | Pose at start | Pose at end | Corrections | Artifacts |',
             '|---|---|---|---|---|---|---|---|---|---|']
    for c in r['clips']:
        fix = ', '.join(f'{x["end"]} {x["frames"]} fr' for x in c['corrections']) or '—'
        art = ', '.join(f'{x["frame"]} ({x["kind"]}, {x["disagreement"]} %)' for x in c['artifacts']) or '—'
        lines.append(f'| {c["name"]} | {c["from"]}–{c["to"]} ({c["frames"]}) | {c["duration"]:.2f} s | '
                     f'{c["effectiveMotionFps"]} | {c["nearDuplicates"]} | {c["interpolated"]} | '
                     f'{c["poseAtStart"]["silhouette"]} % → {c["poseAtStartAfter"]["silhouette"]} % | '
                     f'{c["poseAtEnd"]["silhouette"]} % → {c["poseAtEndAfter"]["silhouette"]} % | {fix} | {art} |')
    if r['notes']:
        lines += ['', 'Review:', ''] + [f'- {n}' for n in r['notes']]
    lines += ['', f'OpenCV {r["opencv"]}, NumPy {r["numpy"]}.', '']
    return '\n'.join(lines)


def main():
    ap = argparse.ArgumentParser(description=__doc__.split('\n\n')[0])
    ap.add_argument('--config', default=str(CONFIG))
    ap.add_argument('--only', default='')
    ap.add_argument('--report-only', action='store_true', help='analyse only: the report, no processed take')
    ap.add_argument('--no-preview', action='store_true')
    args = ap.parse_args()
    config = json.loads(Path(args.config).read_text())
    only = [x for x in args.only.split(',') if x]
    looks = [l for l in config['looks'] if (l['id'] in only if only else 'preprocess' in l)]
    if not looks:
        sys.exit('no look to preprocess')
    for look in looks:
        r = process(look, args.report_only or 'preprocess' not in look, not args.no_preview)
        print(f'  motion {r["effectiveMotionFps"]} fps, near-duplicates {r["nearDuplicates"]}, interpolated '
              f'{r["interpolated"]}; actions ' + ', '.join(f'{c["name"]} {c["from"]}-{c["to"]}' for c in r['clips'])
              + ('; ' + '; '.join(r['notes']) if r['notes'] else ''), flush=True)


if __name__ == '__main__':
    main()
