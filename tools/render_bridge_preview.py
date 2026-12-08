"""Blender preview of the PART 6 bridge layout (mirrors IstanbulScenery.Bridge / BridgeGeometry.cs) - a layout check,
not the in-game look. Usage: blender -b --python tools/render_bridge_preview.py -- out.png"""
import math
import sys

import bpy
from mathutils import Vector

OUT = sys.argv[sys.argv.index("--") + 1]
BX, DHW, RHW = 90.0, 8.0, 6.0
RS, MS, ME, RE, DH = 30.0, 190.0, 560.0, 720.0, 14.0
TA, TB, TT = 230.0, 520.0, 75.0


def smooth(t):
    t = min(max(t, 0.0), 1.0)
    return t * t * (3 - 2 * t)


def lerp(a, b, t): return a + (b - a) * t


def deck_y(z):
    if z <= RS: return 0.15
    if z < MS: return lerp(0.15, DH, smooth((z - RS) / (MS - RS)))
    if z <= ME: return DH
    if z < RE: return lerp(DH, 0.02, smooth((z - ME) / (RE - ME)))
    return 0.02


def inv_lerp(a, b, v): return min(max((v - a) / (b - a), 0.0), 1.0)


def cable_y(z):
    sag, ba, bb = DH + 2.5, 150.0, 600.0
    if z < TA: return lerp(deck_y(ba) + 1, TT - 1, inv_lerp(ba, TA, z))
    if z > TB: return lerp(TT - 1, deck_y(bb) + 1, inv_lerp(TB, bb, z))
    mid, half = (TA + TB) / 2, (TB - TA) / 2
    u = (z - mid) / half
    return sag + (TT - 1 - sag) * u * u


def U(x, y, z): return Vector((x, z, y))   # Unity -> Blender (preview only)


def mat(name, col, emit=0.0, metal=0.0, rough=0.5):
    m = bpy.data.materials.new(name)
    m.use_nodes = True
    p = m.node_tree.nodes["Principled BSDF"]
    p.inputs["Base Color"].default_value = (*col, 1)
    p.inputs["Metallic"].default_value = metal
    p.inputs["Roughness"].default_value = rough
    if emit:
        p.inputs["Emission Color"].default_value = (*col, 1)
        p.inputs["Emission Strength"].default_value = emit
    return m


def box(center, size, m, rot_dir=None):
    bpy.ops.mesh.primitive_cube_add(size=1, location=U(*center))
    o = bpy.context.object
    o.scale = (size[0], size[2], size[1])
    if rot_dir is not None:
        d = U(*rot_dir).normalized()
        o.rotation_mode = "QUATERNION"
        o.rotation_quaternion = d.to_track_quat("Y", "Z")
    o.data.materials.append(m)
    return o


def beam(p0, p1, t, m):
    p0, p1 = Vector(p0), Vector(p1)
    d = p1 - p0
    return box(tuple((p0 + p1) / 2), (t, t, d.length), m, tuple(d))


bpy.ops.wm.read_factory_settings(use_empty=True)
concrete = mat("concrete", (0.4, 0.4, 0.42))
asphalt = mat("asphalt", (0.05, 0.05, 0.06), rough=0.3)
steel = mat("steel", (0.7, 0.72, 0.75), metal=0.6, rough=0.4)
led = mat("led", (0.6, 0.25, 1.0), emit=12)
deckled = mat("deckled", (0.4, 0.2, 1.0), emit=8)
water = mat("water", (0.02, 0.04, 0.12), metal=0.2, rough=0.08)
ground = mat("ground", (0.3, 0.29, 0.3))
bld = mat("bld", (0.55, 0.45, 0.4))
win = mat("win", (1.0, 0.7, 0.35), emit=6)

# water + shores
box((0, -1.6, 340), (1400, 0.2, 640), water)
box((0, -0.5, -31), (220, 1, 147), ground)
box((100, -0.5, 747), (160, 1, 190), ground)

stations = [z for z in range(int(RS), int(MS), 6)] + [MS, ME] + [z for z in range(int(ME) + 6, int(RE), 6)] + [RE]
for z0, z1 in zip(stations[:-1], stations[1:]):
    p0, p1 = Vector((BX, deck_y(z0), z0)), Vector((BX, deck_y(z1), z1))
    d = p1 - p0
    mid = (p0 + p1) / 2
    box(tuple(mid - Vector((0, 1, 0))), (DHW * 2, 2, d.length + 0.1), concrete, tuple(d))
    box(tuple(mid + Vector((0, 0.03, 0))), (RHW * 2, 0.06, d.length + 0.1), asphalt, tuple(d))
    for s in (-1, 1):
        box(tuple(mid + Vector((s * (DHW + 0.03), -0.5, 0))), (0.06, 0.18, d.length), deckled, tuple(d))
for z in range(54, int(MS), 24):
    top = deck_y(z) - 2
    if top > 1:
        for s in (-1, 1):
            box((BX + s * 5, (top - 3) / 2, z), (1.8, top + 3, 2.2), concrete)
for z in range(int(ME) + 20, int(RE) - 20, 24):
    top = deck_y(z) - 2
    if top > 1:
        for s in (-1, 1):
            box((BX + s * 5, (top - 3) / 2, z), (1.8, top + 3, 2.2), concrete)
for tz in (TA, TB):
    for s in (-1, 1):
        lx = BX + s * (DHW + 3.5)
        box((lx, (TT - 2) / 2, tz), (3.2, TT + 2, 4), steel)
        box((lx - s * 1.65, TT / 2 + 8, tz - 2.05), (0.25, TT - 16, 0.12), led)
    span = 2 * (DHW + 3.5) + 3.2
    for y, h in ((TT - 3, 3), (46, 2.2), (DH - 2.6, 2)):
        box((BX, y, tz), (span, h, 3.4), steel)
for s in (-1, 1):
    cx = BX + s * (DHW + 3.5)
    z = 150.0
    while z < 600:
        z2 = min(z + 10, 600)
        beam((cx, cable_y(z), z), (cx, cable_y(z2), z2), 0.7, led)
        z += 10
    z = 160.0
    while z < 600:
        top = (cx, cable_y(z) - 0.3, z)
        bot = (BX + s * (DHW + 0.1), deck_y(z) + 0.2, z)
        if top[1] - bot[1] > 1 and abs(z - TA) > 3 and abs(z - TB) > 3:
            beam(bot, top, 0.12, steel)
        z += 10

# a few blocks on both shores for scale
import random
random.seed(3)
for _ in range(60):
    x, z = random.uniform(-100, 100), random.uniform(-100, 10)
    h = random.uniform(9, 40)
    box((x, h / 2, z), (12, h, 12), bld)
for _ in range(25):
    x, z = random.uniform(105, 175), random.uniform(680, 790)
    h = random.uniform(9, 22)
    box((x, h / 2, z), (12, h, 12), bld)
for _ in range(120):
    box((random.uniform(-100, 175), random.uniform(3, 30), random.choice([random.uniform(-100, 10), random.uniform(680, 790)])),
        (1.2, 1.6, 0.2), win)

world = bpy.data.worlds.new("w")
world.use_nodes = True
bg = world.node_tree.nodes["Background"]
bg.inputs[0].default_value = (0.35, 0.18, 0.3, 1)
bg.inputs[1].default_value = 0.6
bpy.context.scene.world = world
bpy.ops.object.light_add(type="SUN", rotation=(math.radians(80), 0, math.radians(-40)))
bpy.context.object.data.energy = 1.2
bpy.context.object.data.color = (1, 0.6, 0.4)

bpy.ops.object.camera_add(location=U(-40, 45, -20))
cam = bpy.context.object
cam.rotation_euler = (U(110, 10, 400) - U(-40, 45, -20)).to_track_quat("-Z", "Y").to_euler()
cam.data.lens = 26
cam.data.clip_end = 3000
sc = bpy.context.scene
sc.camera = cam
sc.render.engine = "BLENDER_EEVEE" if False else "CYCLES"
sc.cycles.samples = 24
sc.cycles.use_denoising = False
sc.render.resolution_x, sc.render.resolution_y = 1280, 640
sc.render.filepath = OUT
bpy.ops.render.render(write_still=True)
