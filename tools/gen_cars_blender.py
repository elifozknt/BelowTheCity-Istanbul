"""Procedurally models the original luxury vehicles of BELOW THE CITY (no third-party assets):
  Car_LuxSedan.fbx  - long four-door luxury sedan (also used for the taxi)
  Car_LuxVan.fbx    - luxury executive MPV / delivery van
  Car_LuxWheel.fbx  - one 20" multi-spoke alloy wheel (axle on X, outer face at +X)
Material slot names are remapped to URP materials by BTCAssetFactory.Part6 (Car_Paint, Car_Accent,
Car_Chrome, Car_Trim, Car_Glass, Car_LED_Head, Car_LED_Tail, Car_Underglow, Car_Interior, Tire, Rim, Rim_Dark,
Brake_Caliper).

Usage:  blender -b --python tools/gen_cars_blender.py -- <out dir> [preview.png]

Modelling convention inside this script: car space (x right, y up, z forward, metres, ground at y = 0)
like Unity. to_b() converts to Blender space before the mesh is created.
"""
import math
import sys

import bmesh
import bpy
import numpy as np
from mathutils import Vector
from scipy.interpolate import PchipInterpolator

argv = sys.argv[sys.argv.index("--") + 1:] if "--" in sys.argv else []
OUT = argv[0] if argv else "/tmp/cars"
PREVIEW = argv[1] if len(argv) > 1 else None


WHEEL_R = 0.40   # 21" rim + low-profile tyre; BTCAssetFactory.Part6.LuxWheelRadius must match


def to_b(x, y, z):
    # Blender FBX export (forward -Z, up Y, baked) + Unity's X mirror turn Blender (X, Y, Z) into
    # Unity (-X, Z, -Y), so car space maps to Blender as (-x, -z, y). Checked with assimp: LED_Head at +Z.
    return Vector((-x, -z, y))


# ---------------------------------------------------------------- materials
def material(name, color, metal=0.0, rough=0.5, emit=None, strength=0.0, alpha=1.0, coat=0.0):
    m = bpy.data.materials.get(name) or bpy.data.materials.new(name)
    m.use_nodes = True
    p = m.node_tree.nodes.get("Principled BSDF")
    p.inputs["Base Color"].default_value = (*color, 1.0)
    p.inputs["Metallic"].default_value = metal
    p.inputs["Roughness"].default_value = rough
    if "Coat Weight" in p.inputs:
        p.inputs["Coat Weight"].default_value = coat
    if emit is not None:
        p.inputs["Emission Color"].default_value = (*emit, 1.0)
        p.inputs["Emission Strength"].default_value = strength
    if alpha < 1.0:
        p.inputs["Alpha"].default_value = alpha
        m.blend_method = "BLEND"
    m.diffuse_color = (*color, alpha)
    return m


MATS = {}


def build_materials():
    MATS["Car_Paint"] = material("Car_Paint", (0.02, 0.025, 0.035), 0.6, 0.18, coat=1.0)
    MATS["Car_Accent"] = material("Car_Accent", (0.9, 0.35, 0.05), 0.3, 0.3)
    MATS["Car_Chrome"] = material("Car_Chrome", (0.92, 0.92, 0.95), 1.0, 0.06)
    MATS["Car_Trim"] = material("Car_Trim", (0.012, 0.012, 0.014), 0.0, 0.35)
    MATS["Car_Glass"] = material("Car_Glass", (0.02, 0.03, 0.05), 0.0, 0.03, alpha=0.45)
    MATS["Car_LED_Head"] = material("Car_LED_Head", (0.9, 0.95, 1.0), 0.0, 0.2, (0.75, 0.92, 1.0), 12.0)
    MATS["Car_LED_Tail"] = material("Car_LED_Tail", (0.6, 0.0, 0.02), 0.0, 0.2, (1.0, 0.02, 0.08), 10.0)
    MATS["Car_Underglow"] = material("Car_Underglow", (0.1, 0.8, 1.0), 0.0, 0.5, (0.0, 0.85, 1.0), 6.0)
    MATS["Car_Interior"] = material("Car_Interior", (0.09, 0.055, 0.04), 0.0, 0.6)
    MATS["Tire"] = material("Tire", (0.018, 0.018, 0.02), 0.0, 0.85)
    MATS["Rim"] = material("Rim", (0.8, 0.81, 0.85), 0.9, 0.22)
    MATS["Rim_Dark"] = material("Rim_Dark", (0.04, 0.04, 0.045), 0.8, 0.35)
    MATS["Brake_Caliper"] = material("Brake_Caliper", (0.9, 0.05, 0.35), 0.2, 0.3, (0.9, 0.05, 0.35), 0.6)


def mat_index(obj, name):
    mats = obj.data.materials
    for i, m in enumerate(mats):
        if m.name == name:
            return i
    mats.append(MATS[name])
    return len(mats) - 1


# ---------------------------------------------------------------- helpers
def new_obj(name, bm):
    me = bpy.data.meshes.new(name)
    bm.to_mesh(me)
    bm.free()
    ob = bpy.data.objects.new(name, me)
    bpy.context.scene.collection.objects.link(ob)
    return ob


def set_all_material(ob, name):
    idx = mat_index(ob, name)
    for p in ob.data.polygons:
        p.material_index = idx


def apply_modifiers(ob):
    bpy.context.view_layer.objects.active = ob
    for o in bpy.context.selected_objects:
        o.select_set(False)
    ob.select_set(True)
    for m in list(ob.modifiers):
        bpy.ops.object.modifier_apply(modifier=m.name)


def shade_smooth(ob, angle=40.0):
    for p in ob.data.polygons:
        p.use_smooth = True
    bpy.context.view_layer.objects.active = ob
    ob.select_set(True)
    try:
        bpy.ops.object.shade_smooth_by_angle(angle=math.radians(angle))
    except Exception:
        try:
            ob.data.use_auto_smooth = True
            ob.data.auto_smooth_angle = math.radians(angle)
        except Exception:
            pass


def box(name, center, size, mat, bevel=0.0):
    bm = bmesh.new()
    bmesh.ops.create_cube(bm, size=1.0)
    for v in bm.verts:
        v.co = to_b(center[0] + v.co.x * size[0], center[1] + v.co.y * size[1], center[2] + v.co.z * size[2])
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    ob = new_obj(name, bm)
    set_all_material(ob, mat)
    if bevel > 0:
        m = ob.modifiers.new("bevel", "BEVEL")
        m.width = bevel
        m.segments = 2
        apply_modifiers(ob)
    return ob


def cylinder_x(name, center, radius, length, mat, segs=24, caps=True):
    """Cylinder with its axis on car X."""
    bm = bmesh.new()
    bmesh.ops.create_cone(bm, cap_ends=caps, segments=segs, radius1=radius, radius2=radius, depth=length)
    for v in bm.verts:   # created along Blender Z: map Z -> car x
        x, y, z = v.co.z, v.co.x, v.co.y
        v.co = to_b(center[0] + x, center[1] + y, center[2] + z)
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    ob = new_obj(name, bm)
    set_all_material(ob, mat)
    return ob


def cylinder_z(name, center, radius, length, mat, segs=16):
    """Cylinder with its axis on car Z (forward), e.g. exhaust tips."""
    bm = bmesh.new()
    bmesh.ops.create_cone(bm, cap_ends=True, segments=segs, radius1=radius, radius2=radius, depth=length)
    for v in bm.verts:
        x, y, z = v.co.x, v.co.y, v.co.z
        v.co = to_b(center[0] + x, center[1] + y, center[2] + z)
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    ob = new_obj(name, bm)
    set_all_material(ob, mat)
    return ob


def join(objs, name):
    bpy.ops.object.select_all(action="DESELECT")
    for o in objs:
        o.select_set(True)
    bpy.context.view_layer.objects.active = objs[0]
    bpy.ops.object.join()
    ob = bpy.context.view_layer.objects.active
    ob.name = name
    ob.data.name = name
    return ob


# Right half of the body cross-section, bottom centre -> top centre, normalised to [-1, 1]:
# tucked-under rocker, near-vertical door, crisp shoulder crease, gently crowned hood/deck.
BODY_HALF = [(0.0, -1.0), (0.55, -1.0), (0.8, -0.97), (0.92, -0.86), (0.97, -0.62), (0.99, -0.3), (1.0, 0.05),
             (1.0, 0.32), (0.995, 0.5), (0.985, 0.6), (0.95, 0.74), (0.86, 0.86), (0.66, 0.94), (0.35, 0.985), (0.0, 1.0)]


def body_section():
    right = BODY_HALF
    left = [(-x, y) for (x, y) in reversed(right[1:-1])]
    # ring: bottom centre, right side up, top centre, left side down
    return right + left


def superellipse(n, count):
    """Closed ring of (X, Y) in [-1,1], starting at the bottom centre, counter-clockwise seen from the front."""
    pts = []
    for i in range(count):
        a = -math.pi / 2 + 2 * math.pi * i / count
        c, s = math.cos(a), math.sin(a)
        pts.append((math.copysign(abs(c) ** (2 / n), c), math.copysign(abs(s) ** (2 / n), s)))
    return pts


def loft(name, stations, ring_fn, cap=True):
    """stations: list of z; ring_fn(z) -> list of (x, y) points (same count every station)."""
    bm = bmesh.new()
    rings = []
    for z in stations:
        rings.append([bm.verts.new(to_b(x, y, z)) for (x, y) in ring_fn(z)])
    n = len(rings[0])
    for a, b in zip(rings[:-1], rings[1:]):
        for i in range(n):
            j = (i + 1) % n
            bm.faces.new((a[i], a[j], b[j], b[i]))
    if cap:
        bm.faces.new(list(reversed(rings[0])))
        bm.faces.new(rings[-1])
    bmesh.ops.remove_doubles(bm, verts=bm.verts, dist=1e-4)
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    return new_obj(name, bm)


def pchip(points):
    zs, ys = zip(*sorted(points))
    f = PchipInterpolator(np.array(zs), np.array(ys))
    return lambda z: float(f(min(max(z, zs[0]), zs[-1])))


# ---------------------------------------------------------------- vehicle specs
SEDAN = dict(
    name="Car_LuxSedan", half_len=2.45, half_w=0.965, wheel_z=(1.45, -1.45), wheel_r=WHEEL_R, arch_r=0.46,
    plan_p_front=5.0, plan_p_rear=7.0,
    bottom=[(-2.45, 0.36), (-2.1, 0.27), (-1.5, 0.23), (1.5, 0.23), (2.05, 0.26), (2.45, 0.34)],
    top=[(-2.45, 0.86), (-2.25, 0.95), (-1.8, 0.99), (-1.35, 1.0), (0.95, 0.97), (1.6, 0.92), (2.2, 0.83), (2.45, 0.7)],
    belt=0.99,
    glass_z=(1.02, -1.5),
    glass_top=[(1.02, 1.0), (0.55, 1.26), (0.12, 1.43), (-0.55, 1.45), (-1.05, 1.31), (-1.5, 1.01)],
    glass_w=(0.9, 0.67),
    b_pillar=(-0.3, -0.19), c_pillar_z=-0.92,
    seat_rows=[0.12, -0.78], seat_top=0.52,
)

VAN = dict(
    name="Car_LuxVan", half_len=2.55, half_w=0.98, wheel_z=(1.6, -1.6), wheel_r=WHEEL_R, arch_r=0.47,
    plan_p_front=4.5, plan_p_rear=12.0,
    bottom=[(-2.55, 0.33), (-2.25, 0.26), (-1.8, 0.24), (1.8, 0.24), (2.2, 0.27), (2.55, 0.36)],
    top=[(-2.55, 1.08), (-2.3, 1.1), (1.55, 1.1), (1.95, 1.04), (2.3, 0.94), (2.55, 0.76)],
    belt=1.1,
    glass_z=(1.62, -2.5),
    glass_top=[(1.62, 1.11), (1.15, 1.52), (0.7, 1.9), (0.3, 1.97), (-2.2, 1.98), (-2.5, 1.95)],
    glass_w=(0.93, 0.84),
    b_pillar=(0.42, 0.53), c_pillar_z=None, d_pillar=(-0.95, -0.85),
    seat_rows=[0.95, -0.15, -1.15], seat_top=0.75,
)


# ---------------------------------------------------------------- body
def make_body(spec, lod=0):
    L, W = spec["half_len"], spec["half_w"]
    bottom, top = pchip(spec["bottom"]), pchip(spec["top"])

    def half_width(z):
        p = spec["plan_p_front"] if z > 0 else spec["plan_p_rear"]
        t = min(abs(z) / L, 0.999)
        return W * (1 - t ** p) ** (1 / p)

    ring = body_section()

    def body_ring(z):
        w, yb, yt = half_width(z), bottom(z), top(z)
        yc, hh = (yb + yt) / 2, (yt - yb) / 2
        return [(X * w, yc + Y * hh) for (X, Y) in ring]

    n_end, n_mid = (6, 34) if lod == 0 else (3, 14)
    ts = np.concatenate([np.linspace(-0.985, -0.8, n_end), np.linspace(-0.76, 0.76, n_mid), np.linspace(0.8, 0.985, n_end)])
    body = loft("Body", [t * L for t in ts], body_ring)
    set_all_material(body, "Car_Paint")
    if lod == 0:
        sub = body.modifiers.new("sub", "SUBSURF")
        sub.levels = 1
        apply_modifiers(body)

    # Wheel arches: boolean cut, the cut faces become black wheel-well liners.
    cutters = []
    for wz in spec["wheel_z"]:
        for side in (-1, 1):
            c = cylinder_x("cut", (side * (W - 0.12 + 0.3), spec["wheel_r"] + 0.02, wz), spec["arch_r"], 0.6 + 0.24,
                           "Car_Trim", segs=28 if lod == 0 else 14)
            cutters.append(c)
    cut = join(cutters, "Cutters")
    b = body.modifiers.new("arches", "BOOLEAN")
    b.operation = "DIFFERENCE"
    b.solver = "EXACT"
    b.object = cut
    try:
        b.material_mode = "TRANSFER"
    except Exception:
        pass
    apply_modifiers(body)
    bpy.data.objects.remove(cut)
    return body, half_width, bottom, top


def make_glasshouse(spec, half_width, lod=0):
    """Glass greenhouse lofted on the beltline. Materials are assigned per (station, ring segment), so the
    roof / pillar / glass borders are clean straight lines instead of normal-based stair steps."""
    z0, z1 = spec["glass_z"]
    gtop = pchip(spec["glass_top"])
    belt = spec["belt"]
    wb_k, wt_k = spec["glass_w"]
    n_exp, M = 4.2, (40 if lod == 0 else 18)
    phis = [math.pi * (1 - k / (M - 1)) for k in range(M)]          # left (pi) -> roof (pi/2) -> right (0)
    upper = []
    for f in phis:
        c, s_ = math.cos(f), math.sin(f)
        upper.append((math.copysign(abs(c) ** (2 / n_exp), c), abs(s_) ** (2 / n_exp)))
    gmax = max(y for _, y in spec["glass_top"])
    zs_fine = np.linspace(z1, z0, 400)
    roof_z = [z for z in zs_fine if gtop(z) >= gmax - 0.045]
    roof_back, roof_front = min(roof_z), max(roof_z)

    def ring(z):
        yb = belt - 0.06
        yt = max(gtop(z), belt + 0.015)
        wb = half_width(z) * wb_k
        wt = half_width(z) * wt_k
        return [(X * (wb + (wt - wb) * (Y ** 1.1)), yb + Y * (yt - yb)) for (X, Y) in upper]

    bp0, bp1 = spec["b_pillar"]
    dp = spec.get("d_pillar")
    cz = spec.get("c_pillar_z")

    def face_mat(za, zb, ja):
        zm = (za + zb) / 2
        if ja >= M - 1:
            return "Car_Trim"                                   # closing face under the belt
        f = (phis[ja] + phis[ja + 1]) / 2
        deg = math.degrees(f)
        edge = min(deg, 180 - deg)                              # 0 = bottom of the side window, 90 = roof centre
        if edge < 4:
            return "Car_Trim"                                   # window seal
        if 33 <= edge < 47:
            return "Car_Trim"                                   # A-pillar / roof rail / C-pillar edge
        if edge >= 47:                                          # top part
            if roof_back <= zm <= roof_front:
                return "Car_Paint"                              # roof
            return "Car_Glass"                                  # windscreen / rear window
        # side windows
        if bp0 <= zm <= bp1 or (dp and dp[0] <= zm <= dp[1]):
            return "Car_Trim"
        if cz is not None and zm < cz:
            return "Car_Paint"                                  # fastback C-pillar
        if zm > roof_front + 0.05 and edge > 26:
            return "Car_Trim"                                   # A-pillar foot
        return "Car_Glass"

    stations = list(np.linspace(z1, z0, 44 if lod == 0 else 18))
    bm = bmesh.new()
    rings = [[bm.verts.new(to_b(x, y, z)) for (x, y) in ring(z)] for z in stations]
    names = ["Car_Glass", "Car_Paint", "Car_Trim"]
    for si in range(len(stations) - 1):
        A, B = rings[si], rings[si + 1]
        for j in range(M):
            k = (j + 1) % M
            fc = bm.faces.new((A[j], A[k], B[k], B[j]))
            fc.material_index = names.index(face_mat(stations[si], stations[si + 1], j))
    for r, cap_name in ((rings[0], "Car_Glass"), (rings[-1], "Car_Glass")):
        fc = bm.faces.new(r)
        fc.material_index = names.index(cap_name)
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    gh = new_obj("Glasshouse", bm)
    for n in names:
        gh.data.materials.append(MATS[n])
    return gh


def make_details(spec, half_width, bottom, top, lod=0):
    L, W = spec["half_len"], spec["half_w"]
    parts = []
    belt = spec["belt"]
    zf, zr = spec["glass_z"]

    # Chrome beltline strips.
    for side in (-1, 1):
        zs = np.linspace(zr + 0.05, zf - 0.08, 24)
        for a, b in zip(zs[:-1], zs[1:]):
            zm = (a + b) / 2
            parts.append(box("belt", (side * (half_width(zm) * spec["glass_w"][0] + 0.012), belt - 0.045, zm),
                             (0.018, 0.022, (b - a) + 0.002), "Car_Chrome"))
    def end_z(x, front=True):
        """z of the body surface at lateral offset x on the nose (front) or tail."""
        sgn = 1.0 if front else -1.0
        for i in range(400):
            z = sgn * L * (0.999 - i * 0.002)
            if half_width(z) >= abs(x) + 0.005:
                return z
        return 0.0

    def strip(name, y, x0, x1, height, mat, front=True, depth=0.05, proud=0.012):
        """Light bar or trim that follows the curved nose/tail in plan view."""
        xs = np.linspace(x0, x1, max(2, int((x1 - x0) / 0.06) + 1))
        for a, b in zip(xs[:-1], xs[1:]):
            xm = (a + b) / 2
            z = end_z(xm, front)
            zc = z - (depth / 2 - proud) * (1 if front else -1)
            parts.append(box(name, (xm, y, zc), (b - a + 0.004, height, depth), mat))

    zn = end_z(0)
    nose_top, nose_bot = top(zn), bottom(zn)
    # Front: slim LED headlamps joined by a full-width light bar (the neon signature), chrome grille.
    lamp_y = nose_top - 0.08
    for side in (-1, 1):
        x0, x1 = (W * 0.45, W * 0.86)
        strip("headlamp_bezel", lamp_y, side * x1 if side < 0 else x0, side * x0 if side < 0 else x1, 0.1,
              "Car_Trim", depth=0.06, proud=0.006)
        strip("headlamp", lamp_y, side * x1 if side < 0 else x0, side * x0 if side < 0 else x1, 0.045,
              "Car_LED_Head", depth=0.06, proud=0.014)
    strip("ledbar", nose_top - 0.025, -W * 0.86, W * 0.86, 0.018, "Car_LED_Head", proud=0.01)
    gw = 0.6 if spec["name"] == "Car_LuxSedan" else 0.78
    gh_ = min(0.3, (nose_top - nose_bot) * 0.55)
    gy = lamp_y - 0.06 - gh_ / 2
    zg = end_z(gw / 2)
    parts.append(box("grille_frame", (0, gy, zg + 0.0), (gw + 0.06, gh_ + 0.05, 0.06), "Car_Chrome", bevel=0.01))
    parts.append(box("grille_back", (0, gy, zg + 0.01), (gw, gh_, 0.06), "Car_Trim"))
    for i in range(int(gh_ / 0.04) if lod == 0 else 0):
        parts.append(box("slat", (0, gy - gh_ / 2 + 0.02 + i * 0.04, zg + 0.035), (gw, 0.012, 0.02), "Car_Chrome"))
    strip("intake", nose_bot + 0.1, -W * 0.7, W * 0.7, 0.07, "Car_Trim", proud=0.008)
    for side in (-1, 1):   # vertical LED "fangs" in the bumper corners
        x = side * W * 0.78
        parts.append(box("fang", (x, nose_bot + 0.16, end_z(x) - 0.01), (0.04, 0.12, 0.05), "Car_LED_Head"))

    # Rear: full-width red LED bar + lamp clusters, diffuser, exhausts.
    zt = end_z(0, False)
    tail_top, tail_bot = top(zt), bottom(zt)
    ty = tail_top - 0.07
    strip("tailbar", ty, -W * 0.9, W * 0.9, 0.03, "Car_LED_Tail", front=False, proud=0.012)
    for side in (-1, 1):
        a, b = (W * 0.55, W * 0.88)
        strip("taillamp", ty - 0.04, -b if side < 0 else a, -a if side < 0 else b, 0.07, "Car_LED_Tail",
              front=False, proud=0.008)
    strip("diffuser", tail_bot + 0.07, -W * 0.65, W * 0.65, 0.09, "Car_Trim", front=False, proud=0.01)
    for side in (-1, 1):
        x = side * 0.5
        parts.append(cylinder_z("exhaust", (x, tail_bot + 0.09, end_z(x, False) + 0.03), 0.045, 0.1, "Car_Chrome"))
    zback = zt
    # Plate recesses (blank: the game prints its own plates).
    parts.append(box("plate_r", (0, ty - 0.2, zback + 0.005), (0.52, 0.12, 0.03), "Car_Trim"))
    # Door handles, mirrors.
    door_z = [zf - 0.55, spec["b_pillar"][0] - 0.45] if spec["name"] == "Car_LuxSedan" else [zf - 0.5]
    for side in (-1, 1):
        for z in door_z:
            parts.append(box("handle", (side * (half_width(z) * 0.985 + 0.005), belt - 0.14, z), (0.02, 0.025, 0.16), "Car_Chrome"))
        mz = zf - 0.12
        mx = half_width(mz) * spec["glass_w"][0]
        parts.append(box("mirror_arm", (side * (mx + 0.06), belt + 0.03, mz - 0.02), (0.14, 0.04, 0.05), "Car_Trim"))
        parts.append(box("mirror", (side * (mx + 0.15), belt + 0.07, mz), (0.18, 0.11, 0.07), "Car_Paint", bevel=0.02))
        parts.append(box("mirror_led", (side * (mx + 0.19), belt + 0.04, mz + 0.01), (0.08, 0.012, 0.06), "Car_LED_Head"))
        # Side sills and accent stripe (neon/brand colour per variant).
        zs = np.linspace(-L * 0.6, L * 0.6, 2)
        parts.append(box("sill", (side * (W - 0.05), bottom(0) + 0.06, 0), (0.06, 0.08, L * 1.15), "Car_Trim"))
        parts.append(box("accent", (side * (W * 0.995), bottom(0) + 0.27, 0), (0.012, 0.03, L * 1.12), "Car_Accent"))
    if lod > 0:
        return parts
    # Door shut lines (thin dark seams on the flanks).
    seams = [zf - 0.02, spec["b_pillar"][0] + 0.03, spec["b_pillar"][1] - 0.03]
    seams.append(zr + 0.32 if spec["name"] == "Car_LuxSedan" else spec["b_pillar"][0] - 1.15)
    for side in (-1, 1):
        for z in seams:
            y0, y1 = bottom(z) + 0.12, belt - 0.03
            parts.append(box("seam", (side * (half_width(z) * 0.998), (y0 + y1) / 2, z), (0.006, y1 - y0, 0.007), "Car_Trim"))
        # Fuel flap.
        if side < 0: parts.append(box("flap", (-1 * (half_width(zr + 0.6) * 0.996), belt - 0.18, zr + 0.6), (0.006, 0.12, 0.12), "Car_Trim"))
    if spec["name"] == "Car_LuxVan":
        for side in (-1, 1):   # roof rails + sliding-door rail
            parts.append(box("rail", (side * 0.7, 1.99, -0.5), (0.04, 0.04, 3.4), "Car_Chrome", bevel=0.01))
            parts.append(box("door_rail", (side * (W * 0.99), 1.0, -0.6), (0.012, 0.02, 1.8), "Car_Chrome"))
    # Interior: seats and dashboard (visible through the glass).
    seat_rows = spec["seat_rows"]
    st = spec["seat_top"]
    for z in seat_rows:
        for side in (-1, 1):
            parts.append(box("seat", (side * 0.42, st - 0.08, z), (0.5, 0.16, 0.55), "Car_Interior", bevel=0.03))
            parts.append(box("seatback", (side * 0.42, st + 0.3, z - 0.3), (0.5, 0.66, 0.12), "Car_Interior", bevel=0.03))
            parts.append(box("headrest", (side * 0.42, st + 0.72, z - 0.31), (0.26, 0.16, 0.1), "Car_Interior", bevel=0.03))
    # Steering wheel (driver on the left) - the courier's hands rest on it while driving.
    sw = cylinder_x("steering", (0, 0, 0), 0.18, 0.03, "Car_Trim", 24)
    tilt = math.radians(62)
    for v in sw.data.vertices:
        x, y, z = -v.co.x, v.co.z, -v.co.y          # car space, axis on x
        # turn the axis from x to z (facing the driver), then tilt the top towards the driver
        x, z = z, -x
        y, z = y * math.cos(tilt) - z * math.sin(tilt), y * math.sin(tilt) + z * math.cos(tilt)
        v.co = to_b(-0.42 + x, st + 0.38 + y, seat_rows[0] + 0.5 + z)
    parts.append(sw)
    dash_z = zf - 0.25
    parts.append(box("dash", (0, belt - 0.12, dash_z), (1.6, 0.22, 0.35), "Car_Trim", bevel=0.02))
    parts.append(box("floor", (0, 0.42, (zf + zr) / 2), (1.7, 0.05, abs(zf - zr) + 0.2), "Car_Interior"))
    return parts


def make_underglow(spec):
    L, W = spec["half_len"], spec["half_w"]
    ob = box("Underglow", (0, 0.2, 0), (W * 1.3, 0.008, L * 1.3), "Car_Underglow")
    return ob


def build_vehicle(spec):
    """Body_Hi (LOD0), Body_Lo (LOD1, ~1/5 of the triangles, no interior) and the underglow plane."""
    bpy.ops.wm.read_factory_settings(use_empty=True)
    build_materials()
    out = []
    for lod, name in ((0, "Body_Hi"), (1, "Body_Lo")):
        body, hw, bottom, top = make_body(spec, lod)
        gh = make_glasshouse(spec, hw, lod)
        details = make_details(spec, hw, bottom, top, lod)
        merged = join([body, gh] + details, name)
        shade_smooth(merged, 35)
        out.append(merged)
    glow = make_underglow(spec)
    return out[0], out[1], glow


# ---------------------------------------------------------------- wheel
def make_wheel(lod=0):
    R, rim_r, half = WHEEL_R, 0.29, 0.13
    # Tyre: lathe a rounded-rectangle profile (radial r, axial a) around car X.
    prof = []
    rc = 0.055
    corners = [(R - rc, half - rc, 0), (R - rc, -half + rc, -90), ]
    for i in range(7):
        a = math.radians(90 - i * 15)
        prof.append((R - rc + rc * math.sin(a), half - rc + rc * math.cos(a)))
    for i in range(7):
        a = math.radians(i * 15)
        prof.append((R - rc + rc * math.cos(a), -half + rc - rc * math.sin(a)))
    prof = [(rim_r, half - 0.01)] + prof + [(rim_r, -half + 0.01)]
    bm = bmesh.new()
    rings = []
    segs = 36 if lod == 0 else 14
    for s in range(segs):
        ang = 2 * math.pi * s / segs
        ca, sa = math.cos(ang), math.sin(ang)
        rings.append([bm.verts.new(to_b(a, r * ca, r * sa)) for (r, a) in prof])
    for s in range(segs):
        A, B = rings[s], rings[(s + 1) % segs]
        for i in range(len(prof) - 1):
            bm.faces.new((A[i], A[i + 1], B[i + 1], B[i]))
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    for f in bm.faces:   # normals point away from the axle, inward-facing ones get flipped
        c = f.calc_center_median()
        radial = Vector((0, c.y, c.z))   # axle is Blender X either way
        if f.normal.dot(radial) < -0.2 and abs(c.x) < half - 0.02:
            f.normal_flip()
    tyre = new_obj("tyre", bm)
    set_all_material(tyre, "Tire")
    parts = [tyre]
    # Rim barrel + dark recess + face ring.
    if lod > 0:   # far away: a flat rim face is enough
        parts.append(cylinder_x("face", (half - 0.03, 0, 0), rim_r, 0.02, "Rim", 12))
        w = join(parts, "Wheel_Lo")
        shade_smooth(w, 30)
        return w
    parts.append(cylinder_x("barrel", (0, 0, 0), rim_r, half * 2 - 0.02, "Rim_Dark", 36, caps=False))
    parts.append(cylinder_x("recess", (0.0, 0, 0), rim_r - 0.005, 0.01, "Rim_Dark", 36))
    parts.append(cylinder_x("lip", (half - 0.02, 0, 0), rim_r + 0.006, 0.025, "Rim", 36, caps=False))
    parts.append(cylinder_x("hub", (half - 0.025, 0, 0), 0.06, 0.04, "Rim", 20))
    parts.append(cylinder_x("cap", (half - 0.002, 0, 0), 0.035, 0.012, "Rim_Dark", 16))
    # Brake disc + caliper.
    parts.append(cylinder_x("disc", (-0.02, 0, 0), 0.2, 0.025, "Rim", 32))
    parts.append(box("caliper", (0.01, 0.1, 0.13), (0.07, 0.12, 0.09), "Brake_Caliper", bevel=0.01))
    # 10 twin spokes.
    for i in range(10):
        ang = 2 * math.pi * i / 10
        for off in (-0.08, 0.08):
            a = ang + off * 0.35
            r_mid = (0.06 + rim_r) / 2
            sp = box("spoke", (0, 0, 0), (0.03, rim_r - 0.05, 0.026), "Rim")
            # rotate around the axle
            for v in sp.data.vertices:
                x, y, z = -v.co.x, v.co.z, -v.co.y   # back to car space
                y += r_mid
                ny = y * math.cos(a) - z * math.sin(a)
                nz = y * math.sin(a) + z * math.cos(a)
                v.co = to_b(x + half - 0.04, ny, nz)
            parts.append(sp)
    w = join(parts, "Wheel_Hi")
    shade_smooth(w, 30)
    return w


# ---------------------------------------------------------------- export / preview
def export(path, objs):
    bpy.ops.object.select_all(action="DESELECT")
    for o in objs:
        o.select_set(True)
    bpy.ops.export_scene.fbx(filepath=path, use_selection=True, apply_unit_scale=True,
                             apply_scale_options="FBX_SCALE_UNITS", bake_space_transform=True,
                             axis_forward="-Z", axis_up="Y", object_types={"MESH"}, mesh_smooth_type="FACE",
                             use_mesh_modifiers=True, add_leaf_bones=False, path_mode="COPY")


def stats(ob):
    me = ob.data
    me.calc_loop_triangles()
    return len(me.vertices), len(me.loop_triangles)


def main():
    import os
    os.makedirs(OUT, exist_ok=True)
    report = []
    for spec in (SEDAN, VAN):
        hi, lo, glow = build_vehicle(spec)
        export(f"{OUT}/{spec['name']}.fbx", [hi, lo, glow])
        report.append((spec["name"] + " LOD0", stats(hi)))
        report.append((spec["name"] + " LOD1", stats(lo)))
        bpy.ops.wm.save_as_mainfile(filepath=f"/tmp/{spec['name']}.blend")
    bpy.ops.wm.read_factory_settings(use_empty=True)
    build_materials()
    whi, wlo = make_wheel(0), make_wheel(1)
    export(f"{OUT}/Car_LuxWheel.fbx", [whi, wlo])
    report.append(("Car_LuxWheel LOD0", stats(whi)))
    report.append(("Car_LuxWheel LOD1", stats(wlo)))
    bpy.ops.wm.save_as_mainfile(filepath="/tmp/Car_LuxWheel.blend")
    for name, (v, t) in report:
        print(f"MODEL {name}: {v} verts, {t} tris")


main()
