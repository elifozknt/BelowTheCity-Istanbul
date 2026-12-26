"""PART 16 models for Below The City (own designs): dragon in parts, nostalgic tram, phone box, generator, battery, valve, ring.
Usage: python tools/gen_story_models.py <fbx out> [preview folder]      Coordinates below are Unity's (x right, y up, z forward)."""
import bpy, bmesh, math, random, sys, os
from mathutils import Matrix, Vector
random.seed(16); R = random.Random(16)
OUT = sys.argv[1]; PRE = sys.argv[2] if len(sys.argv) > 2 else None
bpy.ops.wm.read_factory_settings(use_empty=True); sc = bpy.context.scene
P = {'DragonA': ((.013, .155, .165), .38, .35, 0), 'DragonB': ((.016, .19, .195), .34, .35, 0), 'DragonC': ((.010, .115, .135), .42, .35, 0), 'DragonBelly': ((.55, .33, .09), .4, .35, 0),
     'DragonWing': ((.03, .26, .27), .55, 0, .10), 'Horn': ((.45, .36, .24), .5, 0, 0), 'Leather': ((.2, .085, .035), .6, 0, 0), 'Red': ((.55, .03, .025), .35, 0, 0), 'Brass': ((.75, .47, .14), .3, .8, 0),
     'GlowGold': ((1, .5, .12), .4, 0, 3), 'GlowTurq': ((.02, .8, .75), .4, 0, 3), 'GlowWhite': ((.9, .92, 1), .4, 0, 1.8), 'Black': ((.02, .022, .028), .5, 0, 0), 'Metal': ((.35, .36, .38), .3, .8, 0),
     'Cream': ((.85, .76, .58), .6, 0, 0), 'Wood': ((.24, .11, .045), .65, 0, 0), 'WoodDark': ((.09, .045, .025), .7, 0, 0), 'Glass': ((.55, .75, .8), .08, 0, 0), 'Concrete': ((.42, .41, .39), .8, 0, 0),
     'Orange': ((.9, .28, .02), .55, 0, 0), 'Blue': ((.03, .16, .32), .4, 0, 0), 'White': ((.85, .85, .83), .6, 0, 0), 'Lemon': ((.9, .68, .05), .55, 0, 0)}
def mat(n):
    k = 'BTCP_' + n; m = bpy.data.materials.get(k)
    if m: return m
    c, r, me, e = P[n]; m = bpy.data.materials.new(k); m.use_nodes = True; b = m.node_tree.nodes['Principled BSDF']
    b.inputs['Base Color'].default_value = (*c, 1); b.inputs['Roughness'].default_value = r; b.inputs['Metallic'].default_value = me
    if e: b.inputs['Emission Color'].default_value = (*c, 1); b.inputs['Emission Strength'].default_value = e
    if n == 'Glass': b.inputs['Alpha'].default_value = .18
    return m
def V(p): return Vector((-p[0], -p[2], p[1]))            # Unity -> Blender
class B:
    def __init__(s, n): s.n = n; s.bm = bmesh.new(); s.m = []
    def i(s, m):
        if m not in s.m: s.m.append(m)
        return s.m.index(m)
    def face(s, vs, m, smooth=False):
        try: f = s.bm.faces.new(vs)
        except ValueError: return
        f.material_index = s.i(m); f.smooth = smooth
    def poly(s, pts, m, both=0.0, smooth=False):
        """flat piece; both > 0: a second side that far behind it"""
        P0 = [V(p) for p in pts]; s.face([s.bm.verts.new(p) for p in P0], m, smooth)
        if both:
            n = (P0[1] - P0[0]).cross(P0[2] - P0[0]).normalized(); s.face([s.bm.verts.new(p - n * both) for p in reversed(P0)], m, smooth)
    def box(s, m, c, d, bevel=0):
        X = Matrix.Translation(V(c)) @ Matrix.Diagonal((d[0], d[2], d[1], 1)); vs = bmesh.ops.create_cube(s.bm, size=1, matrix=X)['verts']
        fs = {f for v in vs for f in v.link_faces}
        for f in fs: f.material_index = s.i(m)
        if bevel:
            r = bmesh.ops.bevel(s.bm, geom=list({e for f in fs for e in f.edges}), offset=bevel, segments=2, affect='EDGES', profile=.7)
            for f in r['faces']: f.material_index = s.i(m); f.smooth = True
    def rod(s, m, a, b, r, r2=None, n=10):
        p, q = V(a), V(b); d = q - p; vs = bmesh.ops.create_cone(s.bm, cap_ends=True, segments=n, radius1=r, radius2=r if r2 is None else r2, depth=d.length, matrix=Matrix.Translation((p + q) / 2) @ d.to_track_quat('Z', 'Y').to_matrix().to_4x4())['verts']
        for f in {f for v in vs for f in v.link_faces}: f.material_index = s.i(m); f.smooth = len(f.verts) == 4
    def ball(s, m, c, d, u=14, v=9):
        X = Matrix.Translation(V(c)) @ Matrix.Diagonal((d[0], d[2], d[1], 1)); vs = bmesh.ops.create_uvsphere(s.bm, u_segments=u, v_segments=v, radius=.5, matrix=X)['verts']
        for f in {f for v in vs for f in v.link_faces}: f.material_index = s.i(m); f.smooth = True
    def tor(s, m, c, R0, r, axis='z', a=48, b=8, wob=0):
        g = []
        for i in range(a):
            t = i / a * 2 * math.pi; row = []
            for j in range(b):
                u = j / b * 2 * math.pi; q = R0 + (r + wob * math.cos(8 * t)) * math.cos(u); w = r * math.sin(u); x, y = q * math.cos(t), q * math.sin(t)
                p = {'z': (x, y, w), 'y': (x, w, y), 'x': (w, x, y)}[axis]; row.append(s.bm.verts.new(V((c[0] + p[0], c[1] + p[1], c[2] + p[2]))))
            g.append(row)
        for i in range(a):
            for j in range(b): s.face((g[i][j], g[(i + 1) % a][j], g[(i + 1) % a][(j + 1) % b], g[i][(j + 1) % b]), m, True)
    def loft(s, pts, seg=20, sub=6, scales=True, m='DragonB', belly='DragonBelly', cap=True):
        """pts: (centre, half width, half height). Smooth tube through them; scaly: every face its own shade."""
        C = [Vector(p[0]) for p in pts]; W = [p[1] for p in pts]; H = [p[2] for p in pts]; rings = []
        def cr(a, b, c, d, t): return .5 * ((2 * b) + (c - a) * t + (2 * a - 5 * b + 4 * c - d) * t * t + (3 * b - a - 3 * c + d) * t ** 3)
        n = len(pts); steps = [(i, k / sub) for i in range(n - 1) for k in range(sub)] + [(n - 2, 1.0)]
        def at(L, i, t): return cr(L[max(0, i - 1)], L[i], L[i + 1], L[min(n - 1, i + 2)], t)
        path = [(at(C, i, t), max(.004, at(W, i, t)), max(.004, at(H, i, t))) for i, t in steps]
        for k, (c, w, h) in enumerate(path):
            d = (path[min(k + 1, len(path) - 1)][0] - path[max(k - 1, 0)][0]).normalized(); side = Vector((1, 0, 0)); up = d.cross(side).normalized()
            if up.y < 0 and abs(d.y) < .95: up = -up
            rings.append([s.bm.verts.new(V(c + side * (w * math.cos(2 * math.pi * (j + (k % 2) * .5 * scales) / seg)) + up * (h * math.sin(2 * math.pi * (j + (k % 2) * .5 * scales) / seg)))) for j in range(seg)])
        for a in range(len(rings) - 1):
            for j in range(seg):
                low = math.sin(2 * math.pi * (j + .5) / seg) < -.72
                k = belly if low and belly else R.choice(('DragonA', 'DragonB', 'DragonB', 'DragonC')) if scales else m
                n1 = (j + 1) % seg
                if not scales: s.face((rings[a][j], rings[a][n1], rings[a + 1][n1], rings[a + 1][j]), k, True); continue
                k2 = k if k == belly else R.choice(('DragonA', 'DragonB', 'DragonC'))
                if a % 2 == 0: s.face((rings[a][j], rings[a][n1], rings[a + 1][j]), k); s.face((rings[a][n1], rings[a + 1][n1], rings[a + 1][j]), k2)
                else: s.face((rings[a][j], rings[a][n1], rings[a + 1][n1]), k); s.face((rings[a][j], rings[a + 1][n1], rings[a + 1][j]), k2)
        if cap: s.face(rings[0], m); s.face(list(reversed(rings[-1])), m)
        return path
    def spike(s, base, d, h, r, m='Horn'): b = Vector(base); s.rod(m, b, b + Vector(d).normalized() * h, r, .004, 6)
    def done(s):
        bmesh.ops.recalc_face_normals(s.bm, faces=[f for f in s.bm.faces if not f.tag]); me = bpy.data.meshes.new(s.n); s.bm.to_mesh(me); s.bm.free()
        for m in s.m: me.materials.append(mat(m))
        o = bpy.data.objects.new(s.n, me); sc.collection.objects.link(o); return o
objs = {}
def add(b): objs[b.n] = b.done()
HEAD = Vector((0, 1.62, 1.30))
def neck_shape(p):
    """lower neck curve, 18 % larger head"""
    t = min(1, max(0, (p.y - .1) / 1.4)); head = 1 if p.z > 1.0 and p.y > 1.45 else min(1, max(0, (p.y - 1.35) / .25))
    q = p + (p - HEAD) * .18 * head; return Vector((q.x * (1 + .16 * (1 - t)), q.y - .42 * t, q.z + .10 * t))

# ------------------------------------------------------------------ dragon (each part around its own joint)
b = B('Dragon_Body')
b.loft([((0, -.05, -1.95), .30, .32), ((0, 0, -1.5), .52, .56), ((0, .02, -.7), .62, .70), ((0, .05, .2), .70, .80), ((0, .12, 1.0), .72, .84), ((0, .26, 1.6), .50, .58), ((0, .38, 1.95), .38, .42)], 24, 7)
for z in (-1.75, -1.45, -1.15, -.85, 1.25, 1.55): b.spike((0, .62 + .1 * math.cos(z) + (.1 if z > 1 else 0) - (.12 if z < -1.5 else 0), z), (0, 1, -.55), .34, .085)
for sx in (-1, 1):
    # hind leg: big thigh, shin, foot; front leg slimmer
    b.loft([((sx * .50, .05, -1.05), .16, .2), ((sx * .72, -.25, -1.0), .27, .42), ((sx * .80, -.72, -.80), .19, .24), ((sx * .80, -.98, -.95), .13, .14), ((sx * .80, -1.35, -1.28), .10, .11), ((sx * .80, -1.60, -1.22), .13, .10)], 12, 4, belly=None)
    b.loft([((sx * .50, .02, 1.15), .15, .2), ((sx * .72, -.28, 1.12), .2, .3), ((sx * .78, -.78, .98), .13, .16), ((sx * .78, -1.2, 1.1), .10, .11), ((sx * .78, -1.60, 1.18), .12, .10)], 12, 4, belly=None)
    for z0, L in ((-1.2, .46), (1.2, .4)):
        x0 = sx * (.80 if z0 < 0 else .78); b.ball('DragonA', (x0, -1.63, z0 + .04), (.34, .24, .42), 10, 6)
        for k in (-1, 0, 1): e = (x0 + k * .17, -1.66, z0 + L - abs(k) * .06); b.rod('DragonA', (x0 + k * .07, -1.62, z0 + .05), e, .085, .065, 8); b.rod('Horn', e, (e[0] + k * .03, -1.74, e[2] + .2), .052, .006, 7)
    for i in range(7): z = -1.2 + i * .36; b.ball('GlowTurq', (sx * (.60 + .09 * math.sin((i + 1) * .5)), .16, z), (.05, .07, .13), 8, 5)
    b.ball('DragonA', (sx * .52, .42, .95), (.6, .6, .8), 12, 8)
b.ball('GlowTurq', (0, -.20, 1.62), (.42, .5, .34), 14, 9)
# saddle
for i in range(11):
    a0, a1 = [math.radians(-62 + 124 * k / 11) for k in (i, i + 1)]
    q = lambda a, z, r=0: (math.sin(a) * (.80 + r), .02 + math.cos(a) * (.92 + r), z)
    b.poly([q(a0, -.42), q(a0, .55), q(a1, .55), q(a1, -.42)], 'Red', .03); b.poly([q(a0, -.5, .02), q(a0, -.38, .02), q(a1, -.38, .02), q(a1, -.5, .02)], 'Brass', .03); b.poly([q(a0, .5, .02), q(a0, .62, .02), q(a1, .62, .02), q(a1, .5, .02)], 'Brass', .03)
b.ball('Leather', (0, .95, .02), (.56, .2, .72), 16, 9); b.ball('Leather', (0, 1.06, -.34), (.5, .34, .16), 14, 9)
for sx in (-1, 1): b.rod('Brass', (sx * .2, .9, .5), (sx * .2, 1.24, .58), .028); b.rod('Leather', (sx * .06, 1.24, .58), (sx * .33, 1.24, .58), .042); b.rod('Leather', (sx * .70, .45, .1), (sx * .78, -.28, .16), .03, n=6); b.tor('Brass', (sx * .78, -.38, .16), .1, .02, 'x', 16, 6)
b.rod('Leather', (-.72, -.05, .1), (-.35, -.76, .1), .03, n=6); b.rod('Leather', (.72, -.05, .1), (.35, -.76, .1), .03, n=6); b.rod('Leather', (-.35, -.76, .1), (.35, -.76, .1), .03, n=6)
add(b)
b = B('Dragon_Neck')
path = b.loft([((0, -.12, -.2), .38, .42), ((0, .16, .28), .34, .40), ((0, .72, .66), .28, .33), ((0, 1.25, .86), .235, .27), ((0, 1.66, 1.12), .21, .23), ((0, 1.80, 1.36), .20, .20)], 20, 6)
for k in range(5, len(path) - 6, 4): c = path[k][0]; b.spike((c.x, c.y + path[k][2] * .62, c.z - path[k][2] * .62), (0, .5, -1), .30 - k * .004, .07)
b.loft([((0, 1.78, 1.18), .17, .16), ((0, 1.86, 1.40), .27, .23), ((0, 1.86, 1.70), .27, .20), ((0, 1.79, 2.02), .19, .14), ((0, 1.76, 2.34), .165, .115), ((0, 1.74, 2.52), .10, .07)], 18, 5, belly=None)      # skull, snout
for sx in (-1, 1):
    b.loft([((sx * .15, 1.98, 1.36), .07, .07), ((sx * .22, 2.18, 1.12), .06, .06), ((sx * .28, 2.30, .78), .042, .042), ((sx * .27, 2.48, .48), .006, .006)], 9, 4, False, 'Horn', None)                                       # horns
    b.rod('Horn', (sx * .22, 1.80, 1.30), (sx * .40, 1.76, .96), .045, .005, 8); b.rod('Horn', (sx * .23, 1.70, 1.34), (sx * .36, 1.58, 1.08), .035, .004, 8)
    b.ball('Black', (sx * .235, 1.925, 1.70), (.09, .13, .19), 12, 8); b.ball('GlowGold', (sx * .262, 1.93, 1.72), (.065, .095, .13), 12, 8); b.ball('Black', (sx * .292, 1.93, 1.735), (.02, .08, .03), 8, 6)
    b.loft([((sx * .10, 2.02, 1.98), .02, .015), ((sx * .19, 2.035, 1.78), .055, .03), ((sx * .27, 2.03, 1.52), .05, .035), ((sx * .33, 2.03, 1.30), .006, .006)], 8, 4, False, 'DragonC', None); b.ball('Black', (sx * .075, 1.82, 2.47), (.05, .04, .06), 8, 6)
    f = [(sx * .24, 1.95, 1.34), (sx * .62, 2.12, 1.02), (sx * .52, 1.88, .98), (sx * .62, 1.72, .92), (sx * .44, 1.66, 1.0), (sx * .24, 1.68, 1.34)]
    b.poly(f, 'DragonWing', .015); [b.rod('DragonB', f[0 if k < 2 else 5], f[k], .02, .006, 6) for k in (1, 3)]
    for k in range(6): z = 1.92 + k * .1; b.rod('White', (sx * (.165 - k * .011), 1.69, z), (sx * (.16 - k * .011), 1.60 - (.05 if k == 4 else 0), z + .01), .022, .003, 6)
for v in b.bm.verts: u = neck_shape(Vector((-v.co.x, v.co.z, -v.co.y))); v.co = V(u)
add(b)
b = B('Dragon_Jaw')
b.loft([((0, -.02, -.12), .20, .06), ((0, -.03, .15), .20, .075), ((0, -.02, .5), .145, .06), ((0, 0, .82), .11, .045), ((0, .01, .96), .05, .03)], 14, 4)
for sx in (-1, 1): [b.rod('White', (sx * (.15 - k * .012), .02, .30 + k * .12), (sx * (.145 - k * .012), .10, .31 + k * .12), .018, .003, 6) for k in range(5)]
b.poly([(-.09, .05, .1), (-.07, .06, .6), (0, .05, .74), (.07, .06, .6), (.09, .05, .1)], 'Red', .02); add(b)
def membrane(b, a, c, n=9, dip=.0, m='DragonWing'):
    """strip between two edge lines a and c (lists of equal length)"""
    for i in range(len(a) - 1): b.poly([a[i], a[i + 1], c[i + 1], c[i]], m, .02, True)
def lerp(p, q, t): return tuple(p[k] + (q[k] - p[k]) * t for k in range(3))
for name, sx in (('R', 1), ('L', -1)):
    S = lambda p: (p[0] * sx, p[1], p[2])
    b = B('Dragon_Wing' + name)
    b.loft([(S((-.1, 0, 0)), .16, .2), (S((.5, .10, -.10)), .13, .16), (S((1.25, .16, -.16)), .10, .11), (S((2.1, .1, .15)), .10, .10)], 10, 5, belly=None) if False else None
    pts = [(-.1, 0, 0), (.45, .1, -.22), (1.05, .16, -.30), (1.6, .14, -.08), (2.1, .1, .15)]; rr = [.2, .16, .12, .1, .11]
    for i in range(4): b.rod(('DragonA', 'DragonB', 'DragonA', 'DragonB')[i], S(pts[i]), S(pts[i + 1]), rr[i], rr[i + 1], 12); b.ball('DragonC', S(pts[i + 1]), (rr[i + 1] * 2.3,) * 3, 10, 7)
    b.rod('Horn', S((2.1, .12, .15)), S((2.16, .3, .5)), .06, .005, 8)
    lead = [pts[0], pts[1], pts[2], pts[3], pts[4]]; trail = [(-.1, -.05, -1.35), (.45, -.06, -1.75), (1.05, -.02, -1.95), (1.6, .04, -2.12), (2.1, .1, -2.35)]
    mid = [lerp(lead[i], trail[i], .5) for i in range(5)]; mid = [(p[0], p[1] - .06, p[2]) for p in mid]
    f = [S(p) for p in lead]; g = [S(p) for p in mid]; h = [S(p) for p in trail]; membrane(b, f, g) if sx > 0 else membrane(b, g, f); membrane(b, g, h) if sx > 0 else membrane(b, h, g)
    b.rod('DragonC', S((2.1, .1, .1)), S((2.1, .1, -2.4)), .05, .012, 7); b.rod('DragonC', S((1.05, .14, -.3)), S((1.05, -.02, -1.98)), .035, .01, 6); add(b)
    b = B('Dragon_Tip' + name)
    tips = [(3.5, .06, -.85), (3.15, .02, -1.95), (2.2, 0, -2.75), (0, 0, -2.5)]; root = (0, 0, -.04)
    def finger(t, k): c = lerp(root, t, .5); c = (c[0] + (.12 if k < 3 else 0), c[1] + .10, c[2] + (.42 if k == 0 else .22 if k == 1 else .1 if k == 2 else 0)); return [tuple((1 - u) ** 2 * root[q] + 2 * u * (1 - u) * c[q] + u * u * t[q] for q in range(3)) for u in [i / 10 for i in range(11)]]
    F = [finger(t, k) for k, t in enumerate(tips)]
    for k, fg in enumerate(F[:3]): [b.rod(('DragonA', 'DragonC', 'DragonC')[k], S(fg[i]), S(fg[i + 1]), .075 - .006 * i - (.012 if k else 0), .069 - .006 * i - (.012 if k else 0), 8) for i in range(10)]; b.spike(S(fg[10]), S((1, 0, -.6)), .16, .02)
    for k in range(3):
        A, Bn = F[k], F[k + 1]; rows = 6; grid = []
        for i in range(11):
            row = []
            for j in range(rows + 1):
                u = j / rows; p = lerp(A[i], Bn[i], u); s0 = math.sin(math.pi * u); pull = s0 * (i / 10) ** 3 * .20; row.append((p[0] * (1 - pull), p[1] - s0 * .10 * i / 10, p[2] * (1 - pull)))
            grid.append(row)
        for i in range(10):
            for j in range(rows):
                q = [grid[i][j], grid[i][j + 1], grid[i + 1][j + 1], grid[i + 1][j]]; q = q if sx < 0 else q[::-1]
                if i == 0: q = [grid[0][0], grid[1][j + 1], grid[1][j]]; q = q if sx < 0 else q[::-1]
                b.poly([S(p) for p in q], 'DragonWing', .02, True)
        b.rod('GlowTurq', S(lerp(A[2], Bn[2], .5)), S(tuple(c * .92 for c in grid[8][3])), .012, .004, 5)
    add(b)
for n, L, r0, r1 in ((1, 1.5, .33, .24), (2, 1.5, .24, .15), (3, 1.7, .15, .02)):
    b = B(f'Dragon_Tail{n}'); b.loft([((0, 0, .12), r0, r0 * 1.05), ((0, 0, -L * .5), (r0 + r1) / 2, (r0 + r1) / 2), ((0, 0, -L - .03), r1, r1)], 16, 6)
    for k in range(4 if n < 3 else 2): z = -.1 - k * L / 4; r = r0 + (r1 - r0) * (-z / L); b.spike((0, r * .8, z), (0, 1, -.7), .26 - .04 * n, .06)
    if n == 3:
        for sx in (-1, 1): b.poly([(0, .02, -.9), (sx * .30, .02, -1.3), (sx * .42, .02, -1.75), (sx * .14, .02, -2.0), (0, .02, -2.3)][::sx], 'DragonWing', .02); b.rod('DragonC', (0, .02, -1.1), (sx * .42, .02, -1.75), .025, .005, 6)
    add(b)

# ------------------------------------------------------------------ nostalgic tram, 10.6 m, front +z
b = B('BTC_Tram'); W, L, fl = 1.16, 4.2, .82
def arc(z0, s, y, r=1.0, n=10): return [(math.cos(math.radians(a)) * W * r, y, z0 + s * math.sin(math.radians(a)) * .95 * r) for a in [180 * k / n for k in range(n + 1)]]
b.box('Black', (0, .62, 0), (1.9, .26, 9.2)); [b.rod('Black', (0, .49, z), (0, .78, z), .93, n=28) for z in (-4.2, 4.2)]; b.box('WoodDark', (0, fl, 0), (2.25, .06, 8.4))
for s in (-1, 1):
    b.box('Red', (s * W, 1.18, 0), (.07, .74, 2 * L)); b.box('Cream', (s * (W + .012), 1.60, 0), (.07, .13, 2 * L)); b.box('Brass', (s * (W + .035), 1.52, 0), (.02, .025, 2 * L)); b.box('Brass', (s * (W + .035), .88, 0), (.02, .03, 2 * L))
    b.box('Red', (s * W, 2.72, 0), (.07, .22, 2 * L)); b.box('Cream', (s * (W + .012), 2.86, 0), (.07, .09, 2 * L)); b.box('Glass', (s * (W - .01), 2.13, 0), (.02, .98, 2 * L - .1))
    for k in range(9): b.box('Red', (s * W, 2.13, -L + k * L / 4), (.09, 1.0, .11)); b.box('Brass', (s * (W + .05), 1.18, -L + k * L / 4), (.015, .6, .03))
    for k in range(8): b.box('Wood', (s * (W - .02), 2.42, -L + (k + .5) * L / 4), (.05, .05, L / 4 - .1))
    b.box('Wood', (s * .80, 1.22, 0), (.46, .06, 7.4)); b.box('Wood', (s * 1.03, 1.52, 0), (.05, .52, 7.4)); [b.box('Metal', (s * .8, 1.0, z), (.4, .36, .05)) for z in (-3.3, -1.1, 1.1, 3.3)]
    for z in (-4.5, 4.5): b.box('Metal', (s * 1.2, .42, z), (.34, .04, .62)); b.box('Metal', (s * 1.12, .66, z), (.05, .5, .5))
    b.rod('Brass', (s * .45, 2.62, -4), (s * .45, 2.62, 4), .018, n=6); [b.rod('Leather', (s * .45, 2.62, z), (s * .45, 2.32, z), .015, n=5) for z in (-3, -2, -1, 0, 1, 2, 3)]
for s in (-1, 1):                                                                                                     # round platforms with windscreens
    for (y0, y1, m, r) in ((.80, 1.54, 'Red', 1), (1.54, 1.67, 'Cream', 1.012), (2.60, 2.82, 'Red', 1), (2.82, 2.91, 'Cream', 1.012)):
        a, c = arc(s * L, s, y0, r), arc(s * L, s, y1, r); [b.poly([a[i], a[i + 1], c[i + 1], c[i]][::s], m, .05) for i in range(10)]
    a, c = arc(s * L, s, 1.66, .985), arc(s * L, s, 2.62, .985)
    for i in range(10): b.poly([a[i], a[i + 1], c[i + 1], c[i]][::s], 'Glass')
    for i in (0, 3, 7, 10): b.rod('Red', a[i], c[i], .05, n=8)
    f = arc(s * L, s, .80); b.poly(f if s < 0 else f[::-1], 'WoodDark', .05)
    b.rod('Black', (0, 1.22, s * (L + .93)), (0, 1.22, s * (L + 1.06)), .19, n=20); b.rod('GlowWhite', (0, 1.22, s * (L + 1.04)), (0, 1.22, s * (L + 1.08)), .155, n=20); b.tor('Brass', (0, 1.22, s * (L + 1.06)), .18, .022, 'z', 24, 6)
    for x in (-.62, .62): b.rod('GlowGold' if s < 0 else 'GlowWhite', (x, 1.0, s * (L + .78)), (x, 1.0, s * (L + .86)), .06, n=12)
    b.box('Black', (0, .5, s * (L + .95)), (1.7, .12, .12)); b.box('Metal', (0, .30, s * (L + .86)), (1.9, .05, .5)); [b.box('Metal', (x * .19, .22, s * (L + .95)), (.03, .22, .3)) for x in range(-4, 5)]
    b.rod('Brass', (.35, .84, s * (L + .5)), (.35, 1.75, s * (L + .5)), .035); b.rod('Brass', (.35, 1.76, s * (L + .5)), (.62, 1.80, s * (L + .42)), .022); b.box('Wood', (0, 2.0, s * (L - .05)), (.9, 1.1, .05))
    b.box('Black', (0, 3.12, s * (L + .62)), (1.5, .27, .08)); b.box('Brass', (0, 3.12, s * (L + .60)), (1.58, .34, .06))
rl = [(-1.24, 2.90), (-1.12, 3.02), (-.75, 3.13), (0, 3.18), (.75, 3.13), (1.12, 3.02), (1.24, 2.90)]                   # roof with rounded ends and clerestory
def roof(z): t = max(0, (abs(z) - L) / 1.02); k = math.sqrt(max(.02, 1 - t * t)); return [(x * k, y - .10 * t, z) for x, y in rl]
zs = [-L + i * 2 * L / 8 for i in range(9)]
for z in (-L, L): b.ball('Cream', (0, 2.915, z), (2.48, .53, 2.26), 32, 12)
for i in range(len(zs) - 1):
    a, c = roof(zs[i]), roof(zs[i + 1]); [b.poly([a[j], c[j], c[j + 1], a[j + 1]], 'Cream', .05, True) for j in range(6)]
b.box('Cream', (0, 3.36, 0), (1.05, .09, 7.4), .03); b.box('Red', (0, 3.24, 0), (.95, .2, 7.2)); [b.box('GlowGold', (s * .48, 3.25, -3 + k), (.02, .11, .6)) for s in (-1, 1) for k in range(7)]
for z in (-2.8, -.95, .95, 2.8): b.ball('GlowGold', (0, 2.82, z), (.24, .16, .24), 12, 8)
for z in (-1.35, 1.35):
    b.box('Black', (0, .5, z), (1.5, .2, .9))
    for s in (-1, 1): b.rod('Metal', (s * .62, .38, z), (s * .74, .38, z), .36, n=24); b.rod('Black', (s * .73, .38, z), (s * .77, .38, z), .24, n=20); b.tor('Metal', (s * .63, .38, z), .37, .03, 'x', 24, 6)
b.box('Black', (0, 3.45, -.2), (.7, .1, .9)); b.rod('Metal', (0, 3.48, -.2), (0, 4.95, -3.0), .035, .022, 8); b.rod('Metal', (-.09, 3.5, .1), (0, 4.1, -1.35), .02, n=6); b.rod('Brass', (-.03, 4.98, -3.02), (.03, 4.98, -3.02), .09, n=14)
b.rod('Brass', (0, 3.02, L + .95), (0, 3.02, L + 1.0), .07, .1, 14)
tram = b
def letters(b, txt, size, c, m, back=False, side=0):
    cu = bpy.data.curves.new('t', 'FONT'); cu.body = txt; cu.size = size; cu.align_x = 'CENTER'; cu.align_y = 'CENTER'; cu.extrude = .008; cu.resolution_u = 2; o = bpy.data.objects.new('t', cu); sc.collection.objects.link(o)
    me = bpy.data.meshes.new_from_object(o.evaluated_get(bpy.context.evaluated_depsgraph_get())); bpy.data.objects.remove(o); vs = []
    for v in me.vertices:
        x, y, z = v.co; p = (c[0] - x, c[1] + y, c[2] + z) if not side else (c[0] + side * z, c[1] + y, c[2] + side * x)       # readable from +z, or from the given x side
        if back: p = (c[0] + x, c[1] + y, c[2] - z)
        vs.append(b.bm.verts.new(V(p)))
    for f in me.polygons: b.face([vs[i] for i in f.vertices], m)
bpy.context.view_layer.update()
letters(b, 'TAKSİM', .21, (0, 3.12, L + .665), 'GlowWhite'); letters(b, 'KARAKÖY', .21, (0, 3.12, -L - .665), 'GlowWhite', True)
for s in (-1, 1): letters(b, 'TAKSİM  ·  KARAKÖY', .26, (s * (W + .045), 1.19, 0), 'Cream', side=s)
add(b)

# ------------------------------------------------------------------ phone box
b = B('BTC_PhoneBooth'); h = .46
b.box('Concrete', (0, .06, 0), (1.12, .12, 1.12), .02); b.box('Black', (0, .13, 0), (.94, .02, .94))
for x in (-h, h): [b.box('Blue', (x, 1.2, z), (.075, 2.16, .075), .012) for z in (-h, h)]
for x, z, dx, dz in ((-h, 0, .04, .86), (h, 0, .04, .86), (0, -h, .86, .04)):
    b.box('Blue', (x, .36, z), (dx, .46, dz)); b.box('Glass', (x, 1.36, z), (dx * .3 if dx < .1 else dx, 1.5, dz * .3 if dz < .1 else dz)); [b.box('Blue', (x, y, z), (dx, .04, dz)) for y in (.6, 1.1, 1.6, 2.12)]
b.box('Blue', (0, 2.33, 0), (1.04, .2, 1.04), .02); b.box('Blue', (0, 2.46, 0), (.9, .1, .9), .03); b.ball('Blue', (0, 2.50, 0), (.8, .28, .8), 20, 10)
for a in range(4): t = a * math.pi / 2; b.box('Black', (math.sin(t) * .522, 2.33, math.cos(t) * .522), (.012 if a % 2 else .86, .15, .86 if a % 2 else .012))
letters(b, 'TELEFON', .15, (0, 2.33, .535), 'GlowGold'); letters(b, 'TELEFON', .15, (0, 2.33, -.535), 'GlowGold', True); [letters(b, 'TELEFON', .15, (s * .535, 2.33, 0), 'GlowGold', side=s) for s in (-1, 1)]
b.box('Metal', (0, 1.42, -.34), (.38, .56, .14), .02); b.rod('Black', (.03, 1.46, -.27), (.03, 1.46, -.255), .105, n=24)
for k in range(10): a = k * .56; b.rod('White', (.03 + .075 * math.cos(a), 1.46 + .075 * math.sin(a), -.256), (.03 + .075 * math.cos(a), 1.46 + .075 * math.sin(a), -.25), .016, n=8)
b.rod('Black', (-.13, 1.33, -.22), (-.13, 1.57, -.22), .024); [b.ball('Black', (-.13, y, -.225), (.075, .07, .08), 10, 7) for y in (1.32, 1.58)]; b.rod('Metal', (-.13, 1.3, -.23), (-.05, 1.02, -.27), .01, n=6); b.rod('Metal', (-.05, 1.02, -.27), (.06, 1.16, -.3), .01, n=6)
b.box('Brass', (.03, 1.24, -.262), (.1, .03, .01)); b.box('Wood', (0, 1.02, -.3), (.6, .035, .26)); b.ball('GlowGold', (0, 2.2, 0), (.2, .08, .2), 12, 7); add(b)

# ------------------------------------------------------------------ generator, battery, valve, ring
b = B('BTC_Generator')
b.box('Black', (0, .1, 0), (2.2, .16, 1.1)); [b.box('Metal', (0, .04, z), (2.4, .08, .12)) for z in (-.45, .45)]
b.box('Orange', (-.42, .68, 0), (1.12, .92, .86), .05); [b.box('Black', (-.42, .42 + k * .1, .435), (.7, .045, .02)) for k in range(6)]; [b.box('Black', (-.42, .42 + k * .1, -.435), (.7, .045, .02)) for k in range(6)]
b.rod('Metal', (.2, .62, 0), (.95, .62, 0), .36, n=28); [b.tor('Brass', (.32 + k * .13, .62, 0), .365, .03, 'x', 28, 6) for k in range(5)]; b.rod('Black', (.95, .62, 0), (1.04, .62, 0), .2, n=18)
b.rod('Metal', (-.7, 1.12, -.2), (-.7, 1.62, -.2), .055); b.rod('Metal', (-.7, 1.6, -.2), (-.86, 1.74, -.2), .055); b.rod('Black', (-.2, 1.12, .1), (-.2, 1.24, .1), .13, n=18)
b.box('Blue', (.62, 1.24, .1), (.5, .46, .22), .02); b.box('Metal', (.62, 1.0, .1), (.08, .3, .1)); [b.rod('White', (.5 + k * .24, 1.34, .21), (.5 + k * .24, 1.34, .225), .075, n=18) for k in (0, 1)]; [b.box('Red', (.5 + k * .24, 1.36, .23), (.01, .06, .006)) for k in (0, 1)]
b.box('Black', (.62, 1.15, .215), (.34, .07, .01)); b.rod('Metal', (.9, 1.2, .1), (1.0, 1.52, .16), .022); b.ball('Red', (1.0, 1.55, .165), (.1, .1, .1), 12, 8)
b.rod('Black', (.8, .3, .4), (1.15, .06, .62), .035, n=8); b.rod('Black', (.7, .3, .4), (1.05, .06, .75), .035, n=8); add(b)
b = B('BTC_Battery'); b.box('Black', (0, .22, 0), (.5, .4, .32), .03); b.box('Lemon', (0, .24, .163), (.42, .22, .01)); [b.box('GlowTurq', (-.14 + k * .095, .24, .172), (.06, .14, .01)) for k in range(4)]
[b.rod('Brass', (x, .42, 0), (x, .5, 0), .035) for x in (-.15, .15)]; b.rod('Leather', (-.2, .52, 0), (.2, .52, 0), .025); add(b)
b = B('BTC_Valve'); b.rod('Metal', (0, 0, 0), (0, .95, 0), .13, n=18); b.rod('Metal', (0, .95, 0), (0, 1.08, 0), .2, n=18); [b.rod('Metal', (0, y, 0), (0, y + .06, 0), .2, n=18) for y in (.0, .5)]
b.rod('Metal', (-.6, .55, 0), (.6, .55, 0), .11, n=16); b.rod('Brass', (0, 1.0, 0), (0, 1.2, .16), .04); b.tor('Red', (0, 1.22, .2), .27, .03, 'z', 28, 8); [b.rod('Red', (-.26 * math.cos(a), 1.22 - .26 * math.sin(a), .2), (.26 * math.cos(a), 1.22 + .26 * math.sin(a), .2), .018, n=6) for a in (0, 1.047, 2.094)]; add(b)
b = B('BTC_LightRing'); b.tor('GlowGold', (0, 0, 0), 6.5, .2, 'z', 72, 8); b.tor('GlowTurq', (0, 0, 0), 5.95, .05, 'z', 72, 6)
for k in range(12): a = k * math.pi / 6; c, s = math.cos(a), math.sin(a); b.poly([(c * 6.6, s * 6.6, 0), (c * 7.0 - s * .16, s * 7.0 + c * .16, 0), (c * (7.7 if k % 3 == 0 else 7.3), s * (7.7 if k % 3 == 0 else 7.3), 0), (c * 7.0 + s * .16, s * 7.0 - c * .16, 0)], 'GlowGold', .03)
add(b)

for n, o in objs.items():
    bpy.ops.object.select_all(action='DESELECT'); o.select_set(True); bpy.context.view_layer.objects.active = o
    bpy.ops.export_scene.fbx(filepath=os.path.join(OUT, n + '.fbx'), use_selection=True, apply_scale_options='FBX_SCALE_ALL', axis_forward='-Z', axis_up='Y', bake_space_transform=True, mesh_smooth_type='FACE', add_leaf_bones=False, bake_anim=False)
    print(n, sum(len(p.vertices) - 2 for p in o.data.polygons), [m.name[5:] for m in o.data.materials])

if PRE:
    import mathutils
    J = {'Dragon_Neck': (0, 2.13, 1.80), 'Dragon_WingR': (.5, 2.3, .95), 'Dragon_WingL': (-.5, 2.3, .95), 'Dragon_Body': (0, 1.75, 0), 'Dragon_Tail1': (0, 1.7, -1.88), 'Dragon_Tail2': (0, 1.7, -3.38), 'Dragon_Tail3': (0, 1.7, -4.88), 'Dragon_Jaw': (0, 3.37, 3.30), 'Dragon_TipR': (2.6, 2.4, 1.1), 'Dragon_TipL': (-2.6, 2.4, 1.1)}
    w = bpy.data.worlds.new('w'); sc.world = w; w.use_nodes = True; w.node_tree.nodes['Background'].inputs[0].default_value = (.35, .42, .55, 1)
    su = bpy.data.objects.new('s', bpy.data.lights.new('s', 'SUN')); su.data.energy = 3.5; su.rotation_euler = (.8, .2, .6); sc.collection.objects.link(su)
    ca = bpy.data.objects.new('c', bpy.data.cameras.new('c')); sc.collection.objects.link(ca); sc.camera = ca; sc.render.engine = 'CYCLES'; sc.cycles.samples = 24; sc.cycles.use_denoising = False; sc.render.resolution_x, sc.render.resolution_y = 960, 600
    def shot(name, show, eye, at, lens=35):
        for n, o in objs.items(): o.hide_render = n not in show; o.location = V(J.get(n, (0, 0, 0)))
        for n, p in (show.items() if isinstance(show, dict) else ()):
            if p: objs[n].location = V(p)
        ca.data.lens = lens; ca.location = V(eye); ca.rotation_euler = (V(at) - V(eye)).to_track_quat('-Z', 'Y').to_euler(); sc.render.filepath = os.path.join(PRE, name + '.png'); bpy.ops.render.render(write_still=True)
    D = [n for n in objs if n.startswith('Dragon')]
    shot('dragon1', D, (7, 4.5, 9), (0, 2.2, 0)); shot('dragon2', D, (2.6, 4.2, 6.2), (0, 3.4, 2.4), 50); shot('tram', ['BTC_Tram'], (6.5, 3, 9), (0, 1.8, 0))
    shot('props', {'BTC_PhoneBooth': (-2.2, 0, 0), 'BTC_Generator': None, 'BTC_Battery': (2, 0, .6), 'BTC_Valve': (3, 0, 0)}, (1.2, 1.9, 5.2), (.3, 1.1, 0))
