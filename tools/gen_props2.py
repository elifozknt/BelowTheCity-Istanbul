"""PART 14 props for Below The City (own models). Usage: python tools/gen_props2.py <fbx out> [preview.png]"""
import bpy, bmesh, math, random, sys, os
from mathutils import Matrix, Vector, Euler
random.seed(11)
OUT = sys.argv[1]; PRE = sys.argv[2] if len(sys.argv) > 2 else None
bpy.ops.wm.read_factory_settings(use_empty=True)
sc = bpy.context.scene
P = {'Bark': ((.16, .10, .06), .9, 0, 0), 'PalmBark': ((.23, .16, .10), .95, 0, 0), 'Leaf': ((.07, .17, .035), .6, 0, 0), 'LeafLight': ((.13, .26, .05), .6, 0, 0),
     'PalmLeaf': ((.06, .15, .04), .5, 0, 0), 'Concrete': ((.42, .41, .39), .8, 0, 0), 'Black': ((.02, .022, .028), .5, 0, 0), 'Metal': ((.35, .36, .38), .3, .8, 0),
     'Glass': ((.55, .75, .8), .08, 0, 0), 'WoodDark': ((.09, .045, .025), .7, 0, 0), 'Wood': ((.24, .11, .045), .65, 0, 0), 'White': ((.85, .85, .83), .6, 0, 0),
     'GlowGold': ((1, .5, .12), .4, 0, 4), 'GlowTurq': ((.02, .8, .75), .4, 0, 4), 'Stone': ((.23, .21, .2), .9, 0, 0), 'Brass': ((.75, .47, .14), .3, .8, 0), 'Soil': ((.05, .03, .02), 1, 0, 0),
     'Orange': ((.9, .28, .02), .55, 0, 0), 'GlowWhite': ((.9, .92, 1), .4, 0, 2.5)}
def mat(n):
    k = 'BTCP_' + n; m = bpy.data.materials.get(k)
    if m: return m
    c, r, me, e = P[n]; m = bpy.data.materials.new(k); m.use_nodes = True
    b = m.node_tree.nodes['Principled BSDF']; b.inputs['Base Color'].default_value = (*c, 1); b.inputs['Roughness'].default_value = r; b.inputs['Metallic'].default_value = me
    if e: b.inputs['Emission Color'].default_value = (*c, 1); b.inputs['Emission Strength'].default_value = e
    if n == 'Glass': b.inputs['Alpha'].default_value = .2
    return m
class B:
    def __init__(s, n): s.n = n; s.bm = bmesh.new(); s.m = []; s.soft = {}
    def idx(s, m):
        if m not in s.m: s.m.append(m)
        return s.m.index(m)
    def _f(s, vs, m, smooth):
        i = s.idx(m)
        for f in {f for v in vs for f in v.link_faces}: f.material_index = i; f.smooth = smooth and len(f.verts) <= 4
    def X(s, l, r, d): return Matrix.Translation(l) @ Euler([math.radians(a) for a in r]).to_matrix().to_4x4() @ Matrix.Diagonal((*d, 1))
    def box(s, m, l, d, r=(0, 0, 0)): s._f(bmesh.ops.create_cube(s.bm, size=1, matrix=s.X(l, r, d))['verts'], m, False)
    def sph(s, m, l, d, u=10, v=7): s._f(bmesh.ops.create_uvsphere(s.bm, u_segments=u, v_segments=v, radius=.5, matrix=s.X(l, (0, 0, 0), d))['verts'], m, True)
    def cyl(s, m, l, r1, h, r2=None, rot=(0, 0, 0), n=14): s._f(bmesh.ops.create_cone(s.bm, cap_ends=True, segments=n, radius1=r1, radius2=r1 if r2 is None else r2, depth=h, matrix=s.X(l, rot, (1, 1, 1)))['verts'], m, True)
    def rod(s, m, p, q, r, r2=None, n=8):
        p, q = Vector(p), Vector(q); d = q - p
        s._f(bmesh.ops.create_cone(s.bm, cap_ends=True, segments=n, radius1=r, radius2=r if r2 is None else r2, depth=d.length, matrix=Matrix.Translation((p + q) / 2) @ d.to_track_quat('Z', 'Y').to_matrix().to_4x4())['verts'], m, True)
    def tor(s, m, l, R, r, rot=(0, 0, 0), a=24, b=5):
        X = s.X(l, rot, (1, 1, 1)); g = [[s.bm.verts.new(X @ Vector(((R + r * math.cos(6.28319 * j / b)) * math.cos(6.28319 * i / a), (R + r * math.cos(6.28319 * j / b)) * math.sin(6.28319 * i / a), r * math.sin(6.28319 * j / b)))) for j in range(b)] for i in range(a)]
        for i in range(a):
            for j in range(b): s.bm.faces.new((g[i][j], g[(i + 1) % a][j], g[(i + 1) % a][(j + 1) % b], g[i][(j + 1) % b]))
        s._f([v for q in g for v in q], m, True)
    def quad(s, m, pts, normal=None):
        vs = [s.bm.verts.new(p) for p in pts]; f = s.bm.faces.new(vs); f.material_index = s.idx(m); f.smooth = True
        if normal is not None:
            for v in vs: s.soft[v] = normal
    def done(s, loc=(0, 0, 0)):
        s.bm.verts.index_update(); soft = {v.index: n for v, n in s.soft.items()}
        me = bpy.data.meshes.new(s.n); s.bm.to_mesh(me); s.bm.free()
        for m in s.m: me.materials.append(mat(m))
        if soft:
            base = [Vector(n.vector) for n in me.corner_normals]
            me.normals_split_custom_set([soft.get(l.vertex_index, base[i]) for i, l in enumerate(me.loops)])
        o = bpy.data.objects.new(s.n, me); sc.collection.objects.link(o); o['loc'] = loc; return o
def leaves(b, c, r, n, size, mats):
    for _ in range(n):
        d = Vector((random.gauss(0, 1), random.gauss(0, 1), random.gauss(0, 1))).normalized(); p = Vector(c) + Vector((d.x * r[0], d.y * r[1], d.z * r[2])) * random.uniform(.72, 1.05)
        q = Euler([random.uniform(0, 6.28) for _ in range(3)]).to_matrix(); u, v = q @ Vector((size, 0, 0)), q @ Vector((0, size * .5, 0)); w = random.uniform(.8, 1.3)
        b.quad(random.choice(mats), [p - u * w, p - v * w, p + u * w, p + v * w], (d + Vector((0, 0, .35))).normalized())
out = []
# palm: 6.4 m, crown separate use is not needed
b = B('BTC_Palm'); prev = Vector((0, 0, 0))
for i in range(16):
    z = (i + 1) * .4; p = Vector((.35 * (z / 6.4) ** 2, 0, z)); b.rod('PalmBark', prev, p + Vector((0, 0, .02)), .15 - .003 * i, .185 - .004 * i, 10); prev = p
top = prev
b.sph('PalmBark', top + Vector((0, 0, .1)), (.42, .42, .6))
for k in range(5): a = k * 1.256; b.sph('Orange', top + Vector((.26 * math.cos(a), .26 * math.sin(a), -.18)), (.2, .2, .34), 6, 5)
for ring, (cnt, up, ln) in enumerate(((9, .95, 2.3), (10, .45, 2.7), (8, -.05, 2.4))):
    for k in range(cnt):
        a = 6.28319 * k / cnt + ring * .35 + random.uniform(-.08, .08); d = Vector((math.cos(a), math.sin(a), 0)); side = Vector((-d.y, d.x, 0)); pts = []
        for i in range(13):
            t = i / 12; pts.append(top + Vector((0, 0, .2)) + d * (ln * (t ** .92)) + Vector((0, 0, ln * (up * t - (1.05 + .25 * up) * t * t))))
        for i in range(12): b.rod('PalmLeaf', pts[i], pts[i + 1], .022 * (1 - i / 13) + .004, n=3)
        for i in range(1, 13):
            t = i / 12; w = .62 * math.sin(math.pi * min(1, t * .86 + .12)) + .05; fw = (pts[i] - pts[i - 1]).normalized()
            for sg in (-1, 1):
                tip = pts[i] + side * sg * w * .82 + fw * w * .55 + Vector((0, 0, -w * .35)); bw = fw * .075
                b.quad('PalmLeaf' if (i + k) % 3 else 'LeafLight', [pts[i] - bw, pts[i] + bw, tip + bw * .15, tip - bw * .15], (Vector((0, 0, 1)) + side * sg * .35).normalized())
out.append(b.done((-7, 1, 0)))
# street tree in a planter with bench
b = B('BTC_StreetTree')
b.box('Concrete', (0, 0, .24), (1.7, 1.7, .48)); b.box('Soil', (0, 0, .485), (1.5, 1.5, .02))
for y in (-.98, .98): b.box('Wood', (0, y, .44), (1.7, .3, .05)); b.box('Black', (0, y * .96, .4), (1.6, .2, .03))
b.rod('Bark', (0, 0, .4), (.06, .02, 2.5), .13, .09); heads = []
for k in range(6):
    a = k * 1.047 + .3; e = Vector((1.05 * math.cos(a), 1.05 * math.sin(a), 3.6 + .35 * (k % 2))); b.rod('Bark', (.06, .02, 2.2 + .08 * k), e, .055, .02, 6); heads.append(e)
heads.append(Vector((.05, 0, 4.5)))
for h in heads: leaves(b, h, (1.0, 1.0, .85), 150, .17, ['Leaf', 'Leaf', 'LeafLight'])
leaves(b, (0, 0, .62), (.7, .7, .16), 90, .1, ['LeafLight', 'Leaf'])
out.append(b.done((-3.6, 1.2, 0)))
# balcony, wall at y=+0 -> outside is -y
b = B('BTC_Balcony')
b.box('White', (0, -.62, 0), (3.0, 1.24, .16)); b.box('GlowGold', (0, -.62, -.085), (2.2, .05, .01))
b.box('Glass', (0, -1.2, .55), (2.94, .02, .9)); 
for x in (-1.47, 1.47): b.box('Glass', (x, -.6, .55), (.02, 1.18, .9)); b.box('Black', (x, -.6, 1.02), (.05, 1.24, .04))
b.box('Black', (0, -1.2, 1.02), (3.0, .05, .04))
b.cyl('Concrete', (-1.15, -.85, .26), .17, .36, .21); leaves(b, (-1.15, -.85, .72), (.27, .27, .34), 70, .11, ['Leaf', 'LeafLight'])
b.box('Concrete', (.95, -1.02, .2), (.85, .24, .24)); leaves(b, (.95, -1.02, .42), (.42, .14, .16), 70, .08, ['LeafLight', 'Leaf'])
b.box('Wood', (.15, -.5, .46), (.5, .5, .04)); b.box('Wood', (.38, -.5, .72), (.04, .5, .5), (0, 12, 0))
for x in (-.06, .36):
    for y in (-.7, -.3): b.rod('Black', (x, y, .45), (x, y, .08), .012, n=5)
out.append(b.done((0, 1.6, 2.6)))
# lobby entrance, wall at y=0
b = B('BTC_Entrance')
b.box('Black', (0, -.05, 1.4), (3.2, .12, 2.8)); b.box('WoodDark', (0, -.115, 1.3), (2.7, .01, 2.4))   # lobby seen through the glass
for i in range(13): b.box('Wood', (-1.2 + i * .2, -.13, 1.45), (.11, .03, 2.0))
b.box('GlowGold', (0, -.14, 2.38), (2.6, .04, .05)); b.box('GlowGold', (0, -.14, .5), (2.6, .04, .03)); b.box('Concrete', (0, -.13, .24), (2.7, .04, .46))
for x in (-.75, .75): b.box('GlowWhite', (x, -.15, 1.75), (.07, .05, .42)); b.box('Brass', (x, -.14, 1.75), (.13, .04, .5))
b.box('Glass', (0, -.2, 1.3), (2.8, .02, 2.45))
for x in (-1.4, -.02, .02, 1.4): b.box('Black', (x, -.2, 1.3), (.05, .06, 2.5))
for x in (-.12, .12): b.rod('Metal', (x, -.26, .8), (x, -.26, 1.7), .016)
b.box('Black', (0, -.85, 2.86), (3.8, 1.7, .12)); b.box('GlowWhite', (0, -.85, 2.795), (3.2, .06, .01)); b.box('GlowWhite', (0, -1.3, 2.795), (3.2, .06, .01))
for x in (-1.85, 1.85): b.box('Concrete', (x, -.55, .3), (.5, .5, .6)); leaves(b, (x, -.55, .95), (.3, .3, .42), 110, .1, ['Leaf', 'LeafLight'])
b.box('Concrete', (0, -.8, .03), (3.2, 1.3, .06))
out.append(b.done((4, 1.6, 0)))
# bus stop
b = B('BTC_BusStop')
for x in (-1.9, 1.9):
    for y in (-.55, .55): b.box('Black', (x, y, 1.25), (.08, .08, 2.5))
b.box('Black', (0, 0, 2.55), (4.2, 1.6, .12)); b.box('GlowWhite', (0, 0, 2.485), (3.6, .08, .01)); b.box('Glass', (0, .58, 1.3), (3.7, .02, 2.0))
b.box('Wood', (-.3, .3, .5), (2.4, .42, .06)); b.box('Black', (-1.2, .3, .25), (.06, .36, .5)); b.box('Black', (.6, .3, .25), (.06, .36, .5))
b.box('Black', (1.55, 0, 1.3), (.16, 1.1, 1.9)); b.box('GlowTurq', (1.46, 0, 1.3), (.01, .95, 1.7)); b.box('GlowGold', (0, -.81, 2.55), (1.6, .01, .08))
out.append(b.done((8.6, 1.4, 0)))
# four symbol stones
def stone(n, draw):
    b = B(n); b.box('Stone', (0, 0, .15), (1.0, .7, .3)); b.box('Stone', (0, 0, .95), (.78, .36, 1.4)); b.cyl('Stone', (0, 0, 1.65), .39, .372, rot=(90, 0, 0), n=20)
    b.tor('Brass', (0, -.19, 1.45), .31, .02, (90, 0, 0)); draw(b); return b
y = -.195
def wave(b):
    for k in range(3):
        z = 1.33 + k * .12; pr = None
        for i in range(13):
            p = (-.21 + i * .035, y, z + .032 * math.sin(i * 1.05))
            if pr: b.rod('GlowTurq', pr, p, .012, n=5)
            pr = p
def sun(b):
    b.tor('GlowTurq', (0, y, 1.45), .10, .014, (90, 0, 0), 16)
    for k in range(8): a = k * .785; b.rod('GlowTurq', (.14 * math.cos(a), y, 1.45 + .14 * math.sin(a)), (.22 * math.cos(a), y, 1.45 + .22 * math.sin(a)), .012, n=5)
def tower(b):
    L = [((-.07, 1.25), (-.07, 1.52)), ((.07, 1.25), (.07, 1.52)), ((-.11, 1.52), (.11, 1.52)), ((-.10, 1.53), (0, 1.68)), ((.10, 1.53), (0, 1.68)), ((-.11, 1.25), (.11, 1.25)), ((0, 1.32), (0, 1.42))]
    for p, q in L: b.rod('GlowTurq', (p[0], y, p[1]), (q[0], y, q[1]), .013, n=5)
def tree(b):
    b.rod('GlowTurq', (0, y, 1.23), (0, y, 1.5), .014, n=5)
    for z, w in ((1.36, .15), (1.46, .13), (1.55, .08)):
        for s in (-1, 1): b.rod('GlowTurq', (0, y, z - .05), (s * w, y, z + .05), .012, n=5)
    b.rod('GlowTurq', (0, y, 1.5), (0, y, 1.67), .012, n=5)
for i, (n, d) in enumerate((('Wave', wave), ('Sun', sun), ('Tower', tower), ('Tree', tree))): out.append(stone('BTC_Symbol_' + n, d).done((-3.2 + i * 1.7, -2.4, 0)))
os.makedirs(OUT, exist_ok=True)
for o in out:
    for q in sc.objects: q.select_set(q == o)
    bpy.context.view_layer.objects.active = o
    bpy.ops.export_scene.fbx(filepath=f'{OUT}/{o.name}.fbx', use_selection=True, object_types={'MESH'}, apply_scale_options='FBX_SCALE_ALL', axis_forward='-Z', axis_up='Y', bake_space_transform=True, mesh_smooth_type='FACE', add_leaf_bones=False, bake_anim=False, path_mode='STRIP')
    print('MODEL', o.name, sum(len(p.vertices) - 2 for p in o.data.polygons), [round(x, 2) for x in o.dimensions])
if PRE:
    for o in out: o.location = o['loc']
    bpy.ops.mesh.primitive_plane_add(size=60); fl = bpy.context.object; m = bpy.data.materials.new('f'); m.use_nodes = True; m.node_tree.nodes['Principled BSDF'].inputs['Base Color'].default_value = (.2, .19, .19, 1); fl.data.materials.append(m)
    w = bpy.data.worlds.new('w'); sc.world = w; w.use_nodes = True; bg = w.node_tree.nodes['Background']; bg.inputs[0].default_value = (.55, .62, .8, 1); bg.inputs[1].default_value = .8
    d = bpy.data.lights.new('s', 'SUN'); d.energy = 3.2; d.color = (1, .82, .62); d.angle = .03; s = bpy.data.objects.new('s', d); s.rotation_euler = (.9, .25, -.5); sc.collection.objects.link(s)
    c = bpy.data.cameras.new('c'); co = bpy.data.objects.new('c', c); sc.collection.objects.link(co); sc.camera = co; co.location = (.8, -15.5, 3.4); co.rotation_euler = (Vector((.8, 0, 2.6)) - co.location).to_track_quat('-Z', 'Y').to_euler(); c.lens = 28
    sc.render.engine = 'CYCLES'; sc.cycles.samples = 32; sc.cycles.use_denoising = True; sc.cycles.max_bounces = 4; sc.render.resolution_x = 1500; sc.render.resolution_y = 640
    sc.render.filepath = PRE; bpy.ops.render.render(write_still=True)
