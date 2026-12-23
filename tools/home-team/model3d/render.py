"""Renders the owner's 3D model of Sprig (source/, sent on 2026-12-22) to transparent PNG frames, offline.

    python -I tools/home-team/model3d/render.py <out folder> [<part> <parts>]

Needs Blender as a Python module (pip install bpy==5.2.6, Python 3.13). Every clip whole, at its own 24 frames a second, from
the front through one fixed camera, the light matched to the video Sprig's (team-sprig-bag). <part> of <parts> takes every
n-th frame, so several can run at once.
"""
import math
import os
import sys

import bpy
import mathutils
import numpy as np

HERE = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, HERE)
import addon_utils  # noqa: E402

addon_utils.enable("io_scene_fbx")
import fbxskin  # noqa: E402

SOURCE = os.path.join(HERE, "source")
CLIPS = ("Idle", "LookInBag", "Joy", "Wave")
FPS = 24
SIZE = (600, 640)      # The picture; the hero stands about 425 px tall in it, as the video takes' heroes.
SPAN, AIM = 3.02, 1.2  # The world's height the picture shows, and the height it is aimed at.
PITCH, DISTANCE = 4, 9
AMBIENT, KEY, FILL = 0.88, 1.4, 0.35

out = sys.argv[1]
part, parts = (int(sys.argv[2]), int(sys.argv[3])) if len(sys.argv) > 3 else (0, 1)
bpy.ops.wm.read_factory_settings(use_empty=True)
addon_utils.enable("io_scene_fbx")
scene = bpy.context.scene

# The meshes with their materials from Blender's importer; their vertices are set by fbxskin.
anims = fbxskin.Fbx(os.path.join(SOURCE, "SprigDefault@Anims.fbx"))
clips = anims.clips()
meshes = []
for name in ("SprigDefault.fbx", "SprigDefault_Satchel.fbx"):
    before = set(bpy.data.objects)
    bpy.ops.import_scene.fbx(filepath=os.path.join(SOURCE, name))
    new = [o for o in bpy.data.objects if o not in before]
    skinned = list(fbxskin.Fbx(os.path.join(SOURCE, name)).meshes().values())[0]
    for o in new:
        if o.type != "MESH":
            o.hide_render = True
            continue
        n = len(o.data.vertices)
        assert n == len(skinned["v"])
        co = np.empty(n * 3, "f")
        o.data.vertices.foreach_get("co", co)
        world = (np.c_[co.reshape(-1, 3), np.ones(n)] @ np.array(o.matrix_world).T)[:, :3]
        rest, _ = fbxskin.skin(skinned)
        axes, *_ = np.linalg.lstsq(np.c_[rest, np.ones(n)], world, rcond=None)
        assert np.abs(np.c_[rest, np.ones(n)] @ axes - world).max() < 1e-4, "the rest pose does not fit"
        o.modifiers.clear()
        o.parent = None
        o.matrix_world = mathutils.Matrix.Identity(4)
        if o.data.has_custom_normals:
            bpy.context.view_layer.objects.active = o
            bpy.ops.mesh.customdata_custom_splitnormals_clear()
        o.data.shade_smooth()
        meshes.append((o, skinned, axes, n))


def pose(clip, frame):
    bones = anims.pose(clips[clip], frame / FPS)
    for o, skinned, axes, n in meshes:
        v, _ = fbxskin.skin(skinned, bones)
        o.data.vertices.foreach_set("co", (np.c_[v, np.ones(n)] @ axes).astype("f").ravel())
        o.data.update()


def sun(angles, energy, size, color):
    light = bpy.data.lights.new("sun", "SUN")
    light.energy, light.angle, light.color = energy, math.radians(size), color
    o = bpy.data.objects.new("sun", light)
    o.rotation_euler = [math.radians(a) for a in angles]
    scene.collection.objects.link(o)


scene.world = bpy.data.worlds.new("sky")
scene.world.use_nodes = True
sky = scene.world.node_tree.nodes["Background"]
sky.inputs[0].default_value, sky.inputs[1].default_value = (1, 1, 1, 1), AMBIENT
sun((50, 0, -35), KEY, 40, (1, 0.97, 0.9))
sun((60, 0, 50), FILL, 60, (1, 1, 1))

camera = bpy.data.objects.new("camera", bpy.data.cameras.new("camera"))
scene.collection.objects.link(camera)
scene.camera = camera
to = mathutils.Vector((0, -math.cos(math.radians(PITCH)), math.sin(math.radians(PITCH))))
camera.location = mathutils.Vector((0, 0, AIM)) + to * DISTANCE
camera.rotation_euler = (-to).to_track_quat("-Z", "Y").to_euler()
camera.data.sensor_fit = "VERTICAL"
camera.data.angle = 2 * math.atan(SPAN / 2 / DISTANCE)

render = scene.render
render.engine = "CYCLES"
render.film_transparent = True
render.resolution_x, render.resolution_y = SIZE
render.use_persistent_data = True
render.threads_mode, render.threads = "FIXED", max(1, (os.cpu_count() or 4) // parts)
render.image_settings.file_format, render.image_settings.color_mode = "PNG", "RGBA"
scene.view_settings.view_transform = "Standard"
cycles = scene.cycles
cycles.device, cycles.samples, cycles.max_bounces, cycles.use_denoising = "CPU", 24, 2, True
cycles.use_adaptive_sampling, cycles.adaptive_threshold, cycles.adaptive_min_samples = True, 0.05, 8

frames = [(c, f) for c in CLIPS for f in range(int(round(max(t[-1] for t, _ in clips[c].values()) * FPS)) + 1)]
for clip, frame in frames[part::parts]:
    pose(clip, frame)
    render.filepath = os.path.join(out, "%s-%03d.png" % (clip, frame))
    bpy.ops.render.render(write_still=True)
