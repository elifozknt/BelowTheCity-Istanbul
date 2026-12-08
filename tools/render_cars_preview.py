"""Renders a preview of the generated vehicle FBX files (imports them back, so it also checks the export).
Usage: blender -b --python tools/render_cars_preview.py -- <fbx dir> <out.png> [camera preset]"""
import math
import sys

import bpy
from mathutils import Vector

argv = sys.argv[sys.argv.index("--") + 1:]
SRC, OUT = argv[0], argv[1]
PRESET = argv[2] if len(argv) > 2 else "front34"

bpy.ops.wm.read_factory_settings(use_empty=True)
scene = bpy.context.scene


def imp(path):
    before = set(bpy.data.objects)
    bpy.ops.import_scene.fbx(filepath=path)
    return [o for o in bpy.data.objects if o not in before]


def u2b(x, y, z):   # Unity (x right, y up, z fwd) -> Blender (x, z, y)... with the mirror handled by FBX import
    return Vector((x, z, y))


def place_car(fbx, offset_x, wheel_z, paint, accent):
    objs = imp(f"{SRC}/{fbx}")
    for o in list(objs):
        if o.name.startswith(("Body_Lo", "Wheel_Lo")):
            bpy.data.objects.remove(o)
            objs.remove(o)
    for o in objs:
        o.location += Vector((offset_x, 0, 0))
        for slot in o.material_slots:
            if slot.material and slot.material.name.startswith("Car_Paint"):
                slot.material = paint
            if slot.material and slot.material.name.startswith("Car_Accent"):
                slot.material = accent
    for (x, z) in [(-0.85, wheel_z[0]), (0.85, wheel_z[0]), (-0.85, wheel_z[1]), (0.85, wheel_z[1])]:
        w = imp(f"{SRC}/Car_LuxWheel.fbx")
        for o in list(w):
            if o.name.startswith("Wheel_Lo"):
                bpy.data.objects.remove(o)
                w.remove(o)
        for o in w:
            o.location = Vector((offset_x - x, -z, 0.40))   # car (x, z) -> Blender (-x, -z)
            if x < 0:
                o.rotation_euler = (o.rotation_euler[0], o.rotation_euler[1], o.rotation_euler[2] + math.pi)
    return objs


def mat(name, color, metal, rough, coat=1.0):
    m = bpy.data.materials.new(name)
    m.use_nodes = True
    p = m.node_tree.nodes["Principled BSDF"]
    p.inputs["Base Color"].default_value = (*color, 1)
    p.inputs["Metallic"].default_value = metal
    p.inputs["Roughness"].default_value = rough
    p.inputs["Coat Weight"].default_value = coat
    return m


black = mat("PaintBlack", (0.01, 0.012, 0.016), 0.7, 0.2)
pearl = mat("PaintPearl", (0.75, 0.74, 0.72), 0.5, 0.2)
taxi = mat("PaintTaxi", (0.95, 0.68, 0.03), 0.4, 0.25)
orange = mat("Orange", (1.0, 0.35, 0.03), 0.2, 0.3, 0)
cyan = mat("Cyan", (0.0, 0.8, 1.0), 0.0, 0.3, 0)

place_car("Car_LuxSedan.fbx", -2.6, (1.45, -1.45), black, cyan)
place_car("Car_LuxVan.fbx", 0.0, (1.6, -1.6), pearl, orange)
place_car("Car_LuxSedan.fbx", 2.6, (1.45, -1.45), taxi, black)

# Ground: wet asphalt.
bpy.ops.mesh.primitive_plane_add(size=60)
g = bpy.context.object
gm = mat("Ground", (0.02, 0.02, 0.025), 0.0, 0.18, 0)
g.data.materials.append(gm)

# Neon lights.
def area(loc, color, power, size=4.0, rot=(0, 0, 0)):
    bpy.ops.object.light_add(type="AREA", location=loc, rotation=rot)
    l = bpy.context.object
    l.data.energy = power
    l.data.color = color
    l.data.size = size
    return l

area((-6, -6, 5), (1.0, 0.15, 0.7), 1400, 6, (math.radians(50), math.radians(-35), 0))
area((6, -6, 5), (0.1, 0.8, 1.0), 1400, 6, (math.radians(50), math.radians(35), 0))
area((0, 6, 7), (1.0, 0.85, 0.7), 900, 8, (math.radians(-40), 0, 0))
area((0, 0, 9), (0.9, 0.9, 1.0), 300, 12)
area((14, 0, 3), (1.0, 1.0, 1.0), 900, 10, (0, math.radians(80), 0))

world = bpy.data.worlds.new("w")
world.use_nodes = True
world.node_tree.nodes["Background"].inputs[0].default_value = (0.06, 0.07, 0.12, 1)
scene.world = world

cams = {
    "front34": ((7.5, -9.0, 2.6), (0, 0, 0.75)),
    "rear34": ((-7.5, 9.0, 2.6), (0, 0, 0.75)),
    "side": ((13.0, 0.0, 1.4), (0, 0, 0.8)),
    "detail": ((7.0, -4.2, 1.5), (2.6, -0.6, 0.7)),
}
loc, target = cams[PRESET]
bpy.ops.object.camera_add(location=loc)
cam = bpy.context.object
d = Vector(target) - Vector(loc)
cam.rotation_euler = d.to_track_quat("-Z", "Y").to_euler()
cam.data.lens = 40
scene.camera = cam

scene.render.engine = "CYCLES"
scene.cycles.samples = 48
scene.cycles.use_denoising = False
scene.render.resolution_x = 1280
scene.render.resolution_y = 640
scene.view_settings.view_transform = "AgX" if "AgX" in [i.identifier for i in scene.view_settings.bl_rna.properties["view_transform"].enum_items] else "Filmic"
scene.render.filepath = OUT
bpy.ops.render.render(write_still=True)

# Orientation report: where did the headlight material end up?
for o in bpy.data.objects:
    if o.type == "MESH" and o.name.startswith("Body_Hi"):
        ys = [ (o.matrix_world @ v.co).y for v in o.data.vertices]
        print("BODY", o.name, "minY", round(min(ys), 2), "maxY", round(max(ys), 2))
