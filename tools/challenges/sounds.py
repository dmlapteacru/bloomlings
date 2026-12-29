#!/usr/bin/env python3
"""The challenge pages' sounds: the owner's videos' own, at their own pace (a hurried sound is a squeak), pieces of them laid where the faster frames of frames.py have what they
belong to: the splash as the fish comes out, the float as it falls back into the pond, the light as it goes on.

    playtest/audio/luckycatch-catch.m4a, movienight-popcorn.m4a, -drinks.m4a, -reel.m4a, -tickets.m4a

A piece is (at, frame, seconds): from `at` seconds into the event the video's sound from its frame `frame` on; it fades into the next one over JOIN.

    python3 tools/challenges/sounds.py            (ffmpeg, numpy; seconds)
"""
import os, subprocess
import numpy as np
HERE = os.path.dirname(os.path.abspath(__file__)); REPO = os.path.normpath(os.path.join(HERE, '..', '..')); OUT = os.path.join(REPO, 'playtest/audio'); RATE, FPS, JOIN = 44100, 24., .06
SOUNDS = {
    # The bite in 18 frames, the leap from frame 94 at 0.75 s, the fish off the hook from frame 172 at 1.83 s and gone at 2.29 s, the float in the water (frame 214) at 2.96 s.
    'luckycatch-catch': ('lucky-catch.mp4', [(0, 76, 1.83), (1.83, 172, 1.03), (2.86, 211.6, 1.2)]),
    'movienight-popcorn': ('movie-night.mp4', [(0, 19, 1.7)]),
    # The cups come in from frame 104 at 0.125 s.
    'movienight-drinks': ('movie-night.mp4', [(0, 101, 1.8)]),
    # The reel comes down in 1.1 s, clicks into the projector at 1.9 s, the light goes on (frame 408) at 2.35 s.
    'movienight-reel': ('movie-night.mp4', [(0, 230, 1.35), (1.35, 351, .75), (2.1, 402, 1.2)]),
    # The tickets fall from frame 460 at 0.083 s.
    'movienight-tickets': ('movie-night.mp4', [(0, 458, 2.1)]),
}


def sound(video):
    raw = subprocess.run(['ffmpeg', '-v', 'error', '-i', os.path.join(HERE, 'source', video), '-ac', '2', '-ar', str(RATE), '-f', 'f32le', '-'], capture_output=True, check=True).stdout; return np.frombuffer(raw, np.float32).reshape(-1, 2)


def main():
    heard = {v: sound(v) for v, _ in SOUNDS.values()}
    for name, (video, pieces) in SOUNDS.items():
        src = heard[video]; out = np.zeros((int((pieces[-1][0] + pieces[-1][2]) * RATE), 2), np.float32); n = int(JOIN * RATE)
        for k, (at, frame, seconds) in enumerate(pieces):
            last = k == len(pieces) - 1; a, i = int(at * RATE), int(frame / FPS * RATE); part = src[i:i + int((seconds + (0 if last else JOIN)) * RATE)][:len(out) - a].copy(); up = np.sin(np.linspace(0, np.pi / 2, n))[:, None]
            part[:n] *= up if k else np.minimum(1, up * 4); part[-(n if not last else 4 * n):] *= np.cos(np.linspace(0, np.pi / 2, n if not last else 4 * n))[:, None]; out[a:a + len(part)] += part
        path = os.path.join(OUT, name + '.m4a'); subprocess.run(['ffmpeg', '-v', 'error', '-y', '-f', 'f32le', '-ar', str(RATE), '-ac', '2', '-i', '-', '-c:a', 'aac', '-b:a', '96k', '-map_metadata', '-1', path], input=out.tobytes(), check=True); print(name, f'{len(out) / RATE:.2f} s', os.path.getsize(path) // 1024, 'KB')


if __name__ == '__main__': main()
