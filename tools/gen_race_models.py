"""PART 17 models for Below The City (own designs): open-wheel race car, its wheel, striped scarf fitted to the teacher avatar.
Usage: python tools/gen_race_models.py <fbx out> [preview folder]      Coordinates below are Unity's (x right, y up, z forward)."""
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
P.update(RaceRed=((.52,.012,.018),.16,.1,0), RaceYellow=((.95,.52,.01),.18,0,0), Carbon=((.018,.019,.022),.32,.3,0), Tyre=((.012,.012,.013),.75,0,0), Knit=((.6,.012,.02),.95,0,0), KnitYellow=((.95,.55,.015),.95,0,0), GlowRed=((1,.02,.02),.4,0,4))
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

RED, YEL, CAR = 'RaceRed', 'RaceYellow', 'Carbon'
AX_F, AX_R, TX = 1.75, -1.65, .85                       # axles, half track
def lof(b, pts, m, seg=24, sub=6): return b.loft(pts, seg, sub, False, m, None)

# ------------------------------------------------------------------ body
b = B('mono')
lof(b, [((0, .30, 2.74), .06, .035), ((0, .33, 2.45), .13, .075), ((0, .42, 1.95), .19, .125), ((0, .49, 1.40), .26, .19), ((0, .51, .85), .34, .245), ((0, .51, .30), .39, .265), ((0, .52, -.35), .39, .28), ((0, .53, -.9), .33, .29), ((0, .49, -1.5), .20, .22), ((0, .44, -2.0), .08, .11)], RED, 36, 8)
b.m.append('Black') if 'Black' not in b.m else None
mono = b.done()
c = B('cut'); n = 28; top = []; bot = []
for i in range(n):                                        # cockpit opening: long rounded hole
    a = i / n * 2 * math.pi; co, si = math.cos(a), math.sin(a); x = .245 * math.copysign(abs(co) ** .75, co); z = .10 + .56 * math.copysign(abs(si) ** .8, si)
    top.append(c.bm.verts.new(V((x, 1.3, z)))); bot.append(c.bm.verts.new(V((x * .92, .19, z))))
c.i(RED)
for i in range(n): c.face((bot[i], bot[(i + 1) % n], top[(i + 1) % n], top[i]), 'Black')
c.face(top, 'Black'); c.face(list(reversed(bot)), 'Black'); cut = c.done()
mo = mono.modifiers.new('b', 'BOOLEAN'); mo.operation = 'DIFFERENCE'; mo.solver = 'EXACT'; mo.object = cut
me = bpy.data.meshes.new_from_object(mono.evaluated_get(bpy.context.evaluated_depsgraph_get()))
b = B('BTC_F1_Body'); b.bm.from_mesh(me); b.m = [m.name[5:] for m in me.materials]
def np_i(z):
    T = [(.3, .39), (.85, .34), (1.40, .26), (1.95, .19), (2.45, .13), (2.74, .06)]
    for (a, u), (c_, v) in zip(T, T[1:]):
        if z <= c_: return u + (v - u) * max(0, z - a) / (c_ - a)
    return .06
for f in b.bm.faces:                                      # yellow stripe over the nose, black inside
    q = f.calc_center_median(); x, y, z = -q.x, q.z, -q.y
    W = np_i(z)
    if b.m[f.material_index] == RED and z > .66 and abs(x) < W * .42 and f.normal.z > .2: f.material_index = b.i(YEL)
for o in (mono, cut): bpy.data.objects.remove(o)
# floor, plank, diffuser
def plate(pts, y0, y1, m):
    b.poly([(x, y1, z) for x, z in pts], m); b.poly([(x, y0, z) for x, z in reversed(pts)], m)
    for i in range(len(pts)): (x0, z0), (x1, z1) = pts[i], pts[(i + 1) % len(pts)]; b.poly([(x0, y0, z0), (x1, y0, z1), (x1, y1, z1), (x0, y1, z0)], m)
plate([(-.22, 1.2), (.22, 1.2), (.62, .75), (.86, .45), (.86, -.95), (.62, -1.15), (.52, -2.0), (-.52, -2.0), (-.62, -1.15), (-.86, -.95), (-.86, .45), (-.62, .75)], .13, .165, CAR)
for sx in (-1, 1):
    b.box('GlowGold', (sx * .868, .15, -.25), (.014, .022, 1.3))
    # side pods with undercut
    lof(b, [((sx * .47, .50, .52), .17, .15), ((sx * .52, .48, .30), .235, .19), ((sx * .53, .45, -.15), .245, .20), ((sx * .47, .41, -.70), .20, .17), ((sx * .33, .37, -1.25), .12, .12), ((sx * .22, .34, -1.75), .05, .06)], YEL, 24, 6)
    b.ball('Black', (sx * .485, .505, .525), (.27, .20, .05), 20, 9)
    lof(b, [((sx * .74, .47, .28), .035, .055), ((sx * .77, .45, -.15), .03, .06), ((sx * .69, .41, -.65), .03, .05)], RED, 12, 5)
    # cockpit rim padding, mirrors
    lof(b, [((sx * .22, .775, .62), .02, .02), ((sx * .275, .79, .3), .03, .032), ((sx * .285, .81, -.1), .04, .045), ((sx * .24, .85, -.42), .06, .07)], 'Black', 12, 5)
    b.rod(CAR, (sx * .32, .70, .50), (sx * .56, .86, .54), .011); b.box(RED, (sx * .60, .87, .55), (.17, .085, .06), .018); b.box('Glass', (sx * .60, .87, .517), (.14, .06, .004))
    # suspension: two wishbones and a push rod to every wheel
    for ax, y0, w in ((AX_F, .46, .19), (AX_R, .46, .16)):
        for dy, h in ((-.12, .27), (.10, .52)):
            for dz in (-.24, .2): b.rod(CAR, (sx * w, y0 + dy, ax + dz), (sx * (TX - .14), h, ax), .014, .012, 8)
        b.rod(CAR, (sx * w, y0 + .16, ax + .05), (sx * (TX - .16), .29, ax), .013, n=8); b.rod('Metal', (sx * (TX - .2), .40, ax), (sx * (TX - .08), .40, ax), .10, n=16)
    # front wing end plates, lamps
    b.box(RED, (sx * .945, .25, 2.52), (.018, .27, .52), .006); b.box('GlowWhite', (sx * .80, .235, 2.765), (.22, .018, .014)); b.box(CAR, (sx * .955, .14, 2.45), (.07, .015, .5))
    # rear wing end plates and pillar
    b.box(RED, (sx * .52, .80, -2.06), (.018, .56, .50), .006); b.box(YEL, (sx * .531, .98, -2.06), (.004, .10, .44))
    b.box('GlowRed', (sx * .531, .60, -2.27), (.012, .16, .02))
    for k in range(4): b.poly([(sx * (.08 + k * .13), .14, -1.75), (sx * (.08 + k * .13), .14, -2.22), (sx * (.08 + k * .13), .36, -2.22)], CAR, .012)
b.poly([(-.5, .165, -1.7), (.5, .165, -1.7), (.5, .36, -2.22), (-.5, .36, -2.22)], CAR, .012)
def wing(y, z, w, chord, ang, m, t=.022, sweep=0, seg=12):
    """curved plane across the car; sweep: the ends lie that far back and higher"""
    R0 = []
    for i in range(seg + 1):
        x = -w / 2 + w * i / seg; u = abs(2 * x / w); yy = y + .05 * sweep * u * u; zz = z - sweep * .16 * u * u; row = []
        for q, h in ((.5, .2), (.18, .75), (-.18, .7), (-.5, .12), (-.18, -.35), (.18, -.45)):
            dz, dy = q * chord, h * t; row.append(b.bm.verts.new(V((x, yy + dy * math.cos(ang) - dz * math.sin(ang), zz + dz * math.cos(ang) + dy * math.sin(ang)))))
        R0.append(row)
    for i in range(seg):
        for j in range(6): b.face((R0[i][j], R0[i][(j + 1) % 6], R0[i + 1][(j + 1) % 6], R0[i + 1][j]), m, True)
    b.face(R0[0], m); b.face(list(reversed(R0[-1])), m)
wing(.14, 2.62, 1.88, .26, .06, CAR, .024, .5); wing(.185, 2.44, 1.88, .17, .28, YEL, .02, .55); wing(.25, 2.30, 1.88, .15, .50, RED, .018, .6)
for sx in (-1, 1): b.box(CAR, (sx * .07, .22, 2.58), (.012, .17, .22))
wing(.965, -2.02, 1.03, .30, .18, RED, .03); wing(1.055, -2.22, 1.03, .17, .75, YEL, .02); wing(.52, -2.08, 1.03, .16, .3, CAR, .018)
b.box(CAR, (0, .72, -2.0), (.028, .5, .13), .008); b.box('GlowRed', (0, .43, -2.24), (.09, .13, .03), .008); b.rod('Metal', (0, .53, -1.9), (0, .55, -2.18), .055, n=14); b.rod('Black', (0, .55, -2.15), (0, .551, -2.185), .045, n=14)
# air box, engine cover, fin
lof(b, [((0, 1.00, -.44), .115, .12), ((0, .99, -.60), .125, .14), ((0, .90, -.95), .10, .19), ((0, .76, -1.4), .06, .17), ((0, .62, -1.85), .025, .10)], RED, 24, 7)
b.ball('Black', (0, 1.005, -.44), (.18, .185, .05), 18, 9); lof(b, [((0, .74, -.40), .20, .12), ((0, .74, -.62), .26, .16), ((0, .70, -1.0), .18, .14)], RED, 24, 5)
b.poly([(0, 1.08, -.95), (0, 1.06, -1.72), (0, .70, -1.80), (0, .84, -1.05)], YEL, .012); b.box('Black', (0, .93, -.385), (.30, .22, .07), .03)      # fin, head rest
for sx in (-1, 1): b.rod('GlowGold', (sx * .06, 1.145, -.50), (sx * .06, 1.145, -.56), .012, n=8)
# halo
H = [((0, .76, .78), .022), ((0, .92, .66), .024), ((0, 1.085, .50), .026)]; lof(b, [(p, r, r * 1.6) for p, r in H], CAR, 12, 6)
for sx in (-1, 1): lof(b, [((0, 1.10, .50), .03, .024), ((sx * .15, 1.105, .43), .03, .024), ((sx * .265, 1.10, .20), .03, .024), ((sx * .30, 1.07, -.10), .03, .024), ((sx * .28, .99, -.33), .03, .024), ((sx * .23, .84, -.48), .035, .03)], CAR, 12, 6)
b.poly([(-.2, .75, .72), (.2, .75, .72), (.15, .84, .64), (-.15, .84, .64)], 'Glass', .004)                                                    # wind screen
# steering wheel where SeatedPose puts the hands (seat point 0, .43, .05)
b.box('Black', (0, .88, .385), (.19, .10, .025), .01); b.box('GlowTurq', (0, .895, .370), (.07, .035, .004)); b.rod('Black', (0, .86, .39), (0, .70, .60), .02)
for sx in (-1, 1): b.box('Leather', (sx * .125, .88, .38), (.045, .13, .035), .014); [b.rod(g, (sx * .055, .87 + k * .03, .372), (sx * .055, .87 + k * .03, .364), .008, n=8) for k, g in enumerate(('GlowRed', 'GlowGold'))]
# race number 35 (own, no team)
def text(s, m, place, size):
    cu = bpy.data.curves.new('t', 'FONT'); cu.body = s; cu.size = size; cu.align_x = 'CENTER'; cu.align_y = 'CENTER'; cu.resolution_u = 3; cu.offset = size * .018; o = bpy.data.objects.new('t', cu); sc.collection.objects.link(o); bpy.context.view_layer.update()
    t = bpy.data.meshes.new_from_object(o.evaluated_get(bpy.context.evaluated_depsgraph_get())); vs = [b.bm.verts.new(V(place(v.co.x, v.co.y))) for v in t.vertices]
    for p in t.polygons: b.face([vs[i] for i in p.vertices], m)
    bpy.data.objects.remove(o)
b.keep = True
for sx in (-1, 1): text('35', 'White', lambda u, v, sx=sx: (sx * .542, .77 + v, -2.06 + sx * u), .20)
o = b.done(); objs['BTC_F1_Body'] = o

# ------------------------------------------------------------------ wheel, outside = +x
b = B('BTC_F1_Wheel'); prof = [(-.165, .24), (-.175, .30), (-.17, .365), (-.145, .392), (-.07, .40), (.07, .40), (.145, .392), (.17, .365), (.175, .30), (.165, .24)]; N = 40
g = [[b.bm.verts.new(V((x, r * math.cos(2 * math.pi * i / N), r * math.sin(2 * math.pi * i / N)))) for x, r in prof] for i in range(N)]
for i in range(N):
    for j in range(len(prof) - 1): b.face((g[i][j], g[i][j + 1], g[(i + 1) % N][j + 1], g[(i + 1) % N][j]), 'Tyre', True)
for x in (.1765, -.1765):                                 # yellow ring with gaps on the side wall
    for i in range(N):
        if i % 20 in (0, 1): continue
        q = lambda r, k: (x, r * math.cos(2 * math.pi * k / N), r * math.sin(2 * math.pi * k / N)); b.poly([q(.300, i), q(.322, i), q(.322, i + 1), q(.300, i + 1)], YEL, .002)
b.rod('Carbon', (-.15, 0, 0), (.13, 0, 0), .243, n=N); b.tor('Metal', (.150, 0, 0), .232, .012, 'x', N, 6)
for i in range(10):
    a = 2 * math.pi * i / 10; p = lambda r, t, x: (x, r * math.cos(a + t), r * math.sin(a + t)); b.poly([p(.05, -.25, .15), p(.225, -.06, .142), p(.225, .10, .142), p(.05, .3, .15)], 'Metal', .012)
b.rod('Metal', (.12, 0, 0), (.165, 0, 0), .06, n=20); b.rod(RED, (.16, 0, 0), (.185, 0, 0), .032, n=6); add(b)

# ------------------------------------------------------------------ scarf, measured on the teacher avatar (chest front y=-.12 in Blender)
b = B('BTC_Scarf')
half = [((.078, 1.115, .134), (1, 0, 0), .062, .009), ((.078, 1.20, .131), (1, 0, 0), .062, .009), ((.078, 1.29, .134), (1, 0, 0), .060, .010), ((.077, 1.37, .131), (1, -.05, .04), .056, .011), ((.077, 1.435, .096), (.95, -.2, .22), .050, .013), ((.084, 1.493, .056), (.85, -.5, .12), .043, .016), ((.092, 1.535, .012), (.70, -.72, 0), .040, .018), ((.082, 1.555, -.040), (.52, -.72, -.45), .040, .018), ((.045, 1.562, -.077), (.25, -.75, -.62), .040, .018)]
mir = [((-p[0], p[1], p[2]), (w[0], -w[1], -w[2]), a, t) for p, w, a, t in reversed(half)]
mid = [((0, 1.564, -.088), (0, -.77, -.64), .040, .018)]
# width vector turns smoothly: on the left side it points outward, so flip it for the mirrored half
seq = half + mid + [(p, (-w[0], -w[1], -w[2]) if False else (w[0], w[1], w[2]), a, t) for p, w, a, t in mir]
seq = [(Vector(p), Vector(w).normalized(), a, t) for p, w, a, t in seq]
for k in range(len(half) + 1, len(seq)): p, w, a, t = seq[k]; seq[k] = (p, -w, a, t)      # keep one side of the cloth inside all the way
def cr(a, b_, c, d, t): return .5 * ((2 * b_) + (c - a) * t + (2 * a - 5 * b_ + 4 * c - d) * t * t + (3 * b_ - a - 3 * c + d) * t ** 3)
path = []; n = len(seq); SUB = 8
for i in range(n - 1):
    A = [seq[max(0, i - 1)], seq[i], seq[i + 1], seq[min(n - 1, i + 2)]]
    for k in range(SUB + (i == n - 2)): t = k / SUB; path.append(tuple(cr(*[q[c] for q in A], t) for c in range(4)))
rings = []; L = 0; dist = [0]
for i in range(1, len(path)): L += (path[i][0] - path[i - 1][0]).length; dist.append(L)
M = 14
for i, (p, w, a, t) in enumerate(path):
    d = (path[min(i + 1, len(path) - 1)][0] - path[max(i - 1, 0)][0]).normalized(); w = (w - d * w.dot(d)).normalized(); nn = d.cross(w).normalized(); row = []
    for j in range(M):
        u = 2 * math.pi * j / M; cu, su = math.cos(u), math.sin(u); x = math.copysign(abs(cu) ** .45, cu); y = math.copysign(abs(su) ** .7, su); rib = 1 + .10 * math.sin(dist[i] / .012 * math.pi)
        row.append(b.bm.verts.new(V(p + w * a * x + nn * t * y * rib)))
    rings.append(row)
S = .0725
for i in range(len(rings) - 1):
    m = 'Knit' if int(((dist[i] + dist[i + 1]) / 2 - L / 2) / S + 100.5) % 2 else 'KnitYellow'
    for j in range(M): b.face((rings[i][j], rings[i][(j + 1) % M], rings[i + 1][(j + 1) % M], rings[i + 1][j]), m, True)
b.face(rings[0], 'Knit'); b.face(list(reversed(rings[-1])), 'Knit')
for i in (0, len(path) - 1):                               # fringe
    p, w, a, t = path[i]
    for k in range(9): x = (-1 + 2 * k / 8) * .92; q = p + w.normalized() * a * x; b.rod('Knit' if k % 2 else 'KnitYellow', q, q + Vector((R.uniform(-.003, .003), -.045, R.uniform(-.002, .004))), .0052, .003, 6)
add(b)

for n, o in objs.items():
    bpy.ops.object.select_all(action='DESELECT'); o.select_set(True); bpy.context.view_layer.objects.active = o
    bpy.ops.export_scene.fbx(filepath=os.path.join(OUT, n + '.fbx'), use_selection=True, apply_scale_options='FBX_SCALE_ALL', axis_forward='-Z', axis_up='Y', bake_space_transform=True, mesh_smooth_type='FACE', add_leaf_bones=False, bake_anim=False)
    print(n, sum(len(p.vertices) - 2 for p in o.data.polygons), 'tris', [round(x, 2) for x in o.dimensions])
if PRE:
    T = '/home/claude/belowthecity-istanbul/Assets/_BelowTheCity/Art/Characters/Teacher/AhmetHoca.fbx'
    w = bpy.data.worlds.new('w'); sc.world = w; w.use_nodes = True; w.node_tree.nodes['Background'].inputs[0].default_value = (.5, .55, .65, 1)
    su = bpy.data.objects.new('s', bpy.data.lights.new('s', 'SUN')); su.data.energy = 3; su.rotation_euler = (.8, .25, .5); sc.collection.objects.link(su)
    ca = bpy.data.objects.new('c', bpy.data.cameras.new('c')); sc.collection.objects.link(ca); sc.camera = ca; sc.render.engine = 'CYCLES'; sc.cycles.samples = 20; sc.cycles.use_denoising = False; sc.render.resolution_x, sc.render.resolution_y = 960, 600
    def shot(name, eye, at, lens): ca.data.lens = lens; ca.location = V(eye); ca.rotation_euler = (V(at) - V(eye)).to_track_quat('-Z', 'Y').to_euler(); sc.render.filepath = os.path.join(PRE, name + '.png'); bpy.ops.render.render(write_still=True)
    wh = objs['BTC_F1_Wheel']; W = []
    for sx in (-1, 1):
        for z in (AX_F, AX_R): q = bpy.data.objects.new('w', wh.data); q.location = V((sx * TX, .4, z)); q.rotation_euler = (0, 0, math.pi if sx < 0 else 0); q.scale = (1.15 if z < 0 else 1, 1, 1); sc.collection.objects.link(q); W.append(q)
    wh.hide_render = True; objs['BTC_Scarf'].hide_render = True
    shot('f1_front', (3.2, 1.9, 5.0), (0, .45, .3), 38); shot('f1_back', (-3.4, 2.0, -4.6), (0, .5, -.3), 38); shot('f1_top', (1.6, 2.4, 1.8), (0, .7, 0), 38)
    for q in W + [objs['BTC_F1_Body']]: q.hide_render = True
    objs['BTC_Scarf'].hide_render = False; bpy.ops.import_scene.fbx(filepath=T)
    shot('scarf_front', (.25, 1.5, 1.3), (0, 1.38, 0), 50); shot('scarf_side', (1.2, 1.7, .5), (0, 1.42, 0), 55); shot('scarf_back', (-.5, 1.75, -1.1), (0, 1.45, 0), 55)
