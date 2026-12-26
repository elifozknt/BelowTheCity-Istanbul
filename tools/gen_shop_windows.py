"""Own artwork: eight lit shop interiors for the street level windows (4 columns x 2 rows, one cell = 3.2 x 2.3 m).
Run: python gen_shop_windows.py <output folder>   -> T_ShopWindows_E.png"""
import math, random, sys, os
import cairocffi as cairo
CW, CH = 512, 512
S = cairo.ImageSurface(cairo.FORMAT_RGB24, CW * 4, CH * 2); c = cairo.Context(S)
R = random.Random(5)

def rect(x, y, w, h, col, a=1.0): c.set_source_rgba(*col, a); c.rectangle(x, y, w, h); c.fill()
def disc(x, y, rx, ry, col, a=1.0):
    c.save(); c.translate(x, y); c.scale(rx, ry); c.arc(0, 0, 1, 0, 7); c.restore(); c.set_source_rgba(*col, a); c.fill()
def poly(p, col):
    c.move_to(*p[0]); [c.line_to(*q) for q in p[1:]]; c.close_path(); c.set_source_rgb(*col); c.fill()
def glow(x, y, r, col, a):
    g = cairo.RadialGradient(x, y, 0, x, y, r); g.add_color_stop_rgba(0, *col, a); g.add_color_stop_rgba(1, *col, 0)
    c.set_source(g); c.arc(x, y, r, 0, 7); c.fill()
def shade(col, k): return tuple(max(0, min(1, v * k)) for v in col)

def room(wall, floor, lamp=(1, .82, .55)):
    """One point perspective room: back wall, ceiling, floor, side walls."""
    x0, y0, x1, y1 = 70, 70, 442, 385
    poly([(0, 0), (512, 0), (x1, y0), (x0, y0)], shade(wall, .45)); poly([(0, 512), (512, 512), (x1, y1), (x0, y1)], floor)
    poly([(0, 0), (x0, y0), (x0, y1), (0, 512)], shade(wall, .6)); poly([(512, 0), (x1, y0), (x1, y1), (512, 512)], shade(wall, .55))
    g = cairo.LinearGradient(0, y0, 0, y1); g.add_color_stop_rgb(0, *shade(wall, 1.1)); g.add_color_stop_rgb(1, *shade(wall, .7))
    c.set_source(g); c.rectangle(x0, y0, x1 - x0, y1 - y0); c.fill()
    for i in range(-6, 14): c.set_source_rgba(0, 0, 0, .18); c.set_line_width(1.5); c.move_to(256 + (i - 4) * 47, y1); c.line_to(256 + (i - 4) * 110, 512); c.stroke()
    for x in (150, 256, 362): glow(x, 78, 120, lamp, .45); disc(x, 72, 13, 4, (1, .96, .85))
def shelf(x, y, w, col=(.3, .19, .11)): rect(x, y, w, 7, col); rect(x, y + 7, w, 5, (0, 0, 0), .35)
def pendant(x, y, col, r=17):
    c.set_source_rgb(.06, .06, .06); c.set_line_width(2); c.move_to(x, 0); c.line_to(x, y - r); c.stroke()
    glow(x, y + 6, 85, (1, .75, .4), .5); c.arc(x, y, r, math.pi, 0); c.set_source_rgb(*col); c.fill(); disc(x, y + 1, r * .8, 4, (1, .93, .75))
def counter(y, col, top): rect(60, y, 392, 512 - y, col); rect(50, y, 412, 10, top); [rect(60 + i * 98, y + 10, 2, 512 - y, (0, 0, 0), .3) for i in range(1, 4)]
def plant(x, y, s, pot=(.6, .34, .2), leaf=(.16, .4, .17)):
    for _ in range(26):
        a = R.uniform(-2.8, -.35); d = R.uniform(.35, 1) * s
        disc(x + math.cos(a) * d * .7, y + math.sin(a) * d, s * .13, s * .2, shade(leaf, R.uniform(.6, 1.4)))
    poly([(x - s * .32, y), (x + s * .32, y), (x + s * .24, y + s * .5), (x - s * .24, y + s * .5)], pot)
def table(x, y, s=1.0):
    disc(x, y, 46 * s, 9 * s, (.42, .26, .15)); rect(x - 3, y, 6, 70 * s, (.1, .09, .08)); disc(x, y + 70 * s, 22 * s, 5 * s, (.1, .09, .08))
    for k in (-1, 1): rect(x + k * 62 * s - 14 * s, y + 14 * s, 28 * s, 7 * s, (.33, .16, .1)); rect(x + k * 76 * s - 3, y - 36 * s, 6, 92 * s, (.16, .09, .06)); rect(x + k * 50 * s - 2, y + 20 * s, 4, 36 * s, (.16, .09, .06))
    disc(x - 12 * s, y - 5, 6 * s, 5, (.9, .88, .8)); disc(x + 13 * s, y - 5, 6 * s, 5, (.9, .88, .8))
def mannequin(x, y, s, cloth, skirt):
    skin = (.72, .66, .58)
    disc(x, y - 150 * s, 13 * s, 17 * s, skin); rect(x - 4 * s, y - 136 * s, 8 * s, 14 * s, skin)
    for k in (-1, 1): poly([(x + k * 24 * s, y - 120 * s), (x + k * 32 * s, y - 116 * s), (x + k * 38 * s, y - 52 * s), (x + k * 29 * s, y - 52 * s)], shade(cloth, .8)); rect(x + k * 10 * s - 4 * s, y - 25 * s, 8 * s, 27 * s, skin)
    poly([(x - 26 * s, y - 122 * s), (x + 26 * s, y - 122 * s), (x + 17 * s, y - 72 * s), (x - 17 * s, y - 72 * s)], cloth)
    w = 32 if skirt else 20
    poly([(x - 17 * s, y - 72 * s), (x + 17 * s, y - 72 * s), (x + w * s, y - 14 * s), (x - w * s, y - 14 * s)], shade(cloth, 1.2 if skirt else .4)); disc(x, y + 3 * s, 32 * s, 6 * s, (.12, .11, .1))

def bakery():
    room((.62, .42, .24), (.25, .17, .12))
    for r in range(4):
        y = 145 + r * 56; shelf(95, y, 322)
        for i in range(11):
            x = 112 + i * 29; col = shade((.8, .5, .2), R.uniform(.7, 1.15))
            if r % 2: disc(x, y - 9, 13, 9, col); disc(x, y - 12, 7, 3, shade(col, 1.25))
            else: c.set_source_rgb(*col); c.set_line_width(7); c.arc(x, y - 12, 8.5, 0, 7); c.stroke()
    counter(405, (.42, .1, .08), (.86, .8, .7)); [disc(100 + i * 39, 398, 17, 8, shade((.86, .58, .25), R.uniform(.8, 1.1))) for i in range(9)]; pendant(130, 100, (.7, .13, .1)); pendant(382, 100, (.7, .13, .1))
def boutique():
    room((.75, .71, .66), (.42, .38, .34), (1, .92, .8))
    rect(110, 170, 292, 5, (.1, .1, .1)); [rect(122 + i * 21, 175, 15, R.randint(80, 115), R.choice([(.1, .13, .22), (.55, .12, .14), (.8, .75, .65), (.2, .3, .24), (.3, .28, .27), (.7, .55, .3)])) for i in range(13)]
    mannequin(125, 470, 1.45, (.62, .1, .16), True); mannequin(262, 470, 1.5, (.1, .16, .3), False); mannequin(395, 470, 1.45, (.75, .6, .3), True)
def books():
    room((.3, .22, .16), (.2, .13, .09))
    for r in range(6):
        y = 130 + r * 50; x = 80; shelf(74, y, 364)
        while x < 428:
            w = R.randint(6, 14); h = R.randint(25, 38); rect(x, y - h, w - 1, h, shade(R.choice([(.6, .15, .12), (.12, .25, .42), (.75, .62, .35), (.18, .36, .26), (.7, .68, .62), (.45, .22, .4)]), R.uniform(.6, 1.1))); x += w
    for i in range(5): rect(95 + i * 70, 445 - 12 * (i % 3), 56, 67 + 12 * (i % 3), shade(R.choice([(.65, .2, .15), (.15, .35, .5), (.8, .65, .3)]), .8)); rect(103 + i * 70, 458 - 12 * (i % 3), 40, 4, (.9, .87, .8))
    pendant(170, 105, (.1, .3, .22)); pendant(342, 105, (.1, .3, .22))
def diner():
    room((.5, .3, .22), (.28, .2, .15)); rect(70, 240, 372, 145, (.2, .32, .34)); [rect(70 + (i * 26 + j * 13) % 372, 243 + j * 24, 11, 20, (.75, .72, .62), .45) for i in range(15) for j in range(6)]
    rect(190, 120, 132, 84, (.08, .07, .06)); [rect(204, 136 + i * 15, R.randint(60, 104), 3, (.85, .83, .75), .8) for i in range(4)]
    for x in (120, 256, 392): pendant(x, 125 if x != 256 else 95, (.75, .5, .18), 20)
    table(130, 405, 1.05); table(372, 405, 1.05)
def florist():
    room((.42, .5, .42), (.3, .28, .25), (1, .95, .8))
    for r in range(3):
        y = 215 + r * 82; shelf(80 - r * 20, y, 352 + r * 40, (.5, .42, .32))
        for i in range(7 + r):
            x = 105 - r * 20 + i * 51; col = R.choice([(.85, .2, .28), (.95, .72, .2), (.8, .45, .75), (.92, .88, .85), (.95, .45, .2)])
            poly([(x - 13, y - 26), (x + 13, y - 26), (x + 9, y), (x - 9, y)], (.6, .62, .62))
            for _ in range(13): disc(x + R.uniform(-19, 19), y - 26 - R.uniform(2, 34), 5, 5, (.15, .38, .17) if R.random() < .4 else shade(col, R.uniform(.75, 1.1)))
    plant(60, 455, 100); plant(455, 455, 100)
def pharmacy():
    room((.72, .8, .8), (.55, .6, .6), (.85, .95, 1))
    for r in range(5):
        y = 135 + r * 50; shelf(85, y, 342, (.8, .84, .84)); x = 90
        while x < 412:
            w = R.randint(12, 24); h = R.randint(16, 34); col = R.choice([(.88, .9, .9), (.2, .5, .7), (.25, .62, .45), (.85, .35, .3), (.9, .9, .85)]); rect(x, y - h, w - 2, h, col); rect(x, y - h * .6, w - 2, 4, (.95, .95, .95)); x += w
    counter(410, (.75, .8, .8), (.93, .95, .95)); rect(238, 440, 36, 12, (.75, .1, .12)); rect(250, 428, 12, 36, (.75, .1, .12))
def cafe():
    room((.36, .42, .38), (.22, .17, .13)); [shelf(110, y, 170) for y in (160, 215)]
    for y in (160, 215): [rect(118 + i * 16, y - 22, 10, 22, shade((.6, .38, .18), R.uniform(.6, 1.4))) for i in range(10)]
    counter(330, (.16, .2, .19), (.5, .33, .2)); rect(120, 282, 92, 48, (.6, .61, .62)); rect(130, 292, 72, 9, (.12, .12, .12)); [rect(136 + i * 24, 312, 10, 12, (.08, .08, .08)) for i in range(3)]
    disc(330, 215, 18, 24, (.5, .36, .27)); rect(303, 238, 54, 92, (.1, .12, .13)); disc(330, 198, 20, 13, (.1, .07, .05))
    for x in (105, 205, 305, 405): pendant(x, 100, (.08, .08, .08), 16)
    table(256, 440, .95); plant(455, 440, 80)
def antiques():
    room((.45, .2, .16), (.24, .13, .09))
    for x, y, r, col in [(130, 150, 24, (.2, .6, .65)), (205, 125, 18, (.8, .3, .15)), (270, 160, 26, (.85, .6, .15)), (340, 130, 19, (.25, .4, .7)), (400, 165, 24, (.65, .2, .4))]:
        c.set_source_rgb(.1, .08, .05); c.set_line_width(2); c.move_to(x, 0); c.line_to(x, y); c.stroke(); glow(x, y, r * 3.2, col, .55); disc(x, y, r, r * 1.1, col)
        for k in range(7): disc(x + math.sin(k * .9 + 3) * r * .6, y + math.cos(k * .9) * r * .7, 3.2, 3.2, (1, .92, .65))
        rect(x - 7, y - r * 1.25, 14, 6, (.7, .5, .2))
    rect(95, 235, 135, 175, (.5, .1, .1)); [rect(95 + i * 9, 235 + i * 11, 135 - i * 18, 175 - i * 22, col) for i, col in enumerate([(.75, .55, .25), (.15, .18, .32), (.7, .22, .15), (.8, .65, .4)])]
    counter(420, (.28, .15, .08), (.5, .3, .15))
    for i in range(7):
        x = 95 + i * 54; col = R.choice([(.75, .5, .2), (.2, .45, .5), (.7, .7, .68)]); disc(x, 400, 14, 18, col); rect(x - 4, 372, 8, 16, col); disc(x, 372, 7, 3, shade(col, 1.2)); disc(x - 5, 394, 3, 6, (1, 1, .9), .6)
    rect(300, 240, 100, 130, (.6, .42, .15)); rect(310, 250, 80, 110, (.35, .42, .45)); poly([(320, 350), (380, 260), (388, 260), (388, 300), (345, 356)], (.5, .57, .6))

for i, shop in enumerate([bakery, boutique, books, diner, florist, pharmacy, cafe, antiques]):
    c.save(); c.translate(i % 4 * CW, i // 4 * CH); c.rectangle(0, 0, CW, CH); c.clip(); shop()
    g = cairo.LinearGradient(0, 0, 512, 512)                                   # sky mirrored in the glass
    for t, a in ((0, .0), (.28, .0), (.3, .07), (.42, .07), (.44, 0), (.5, 0), (.52, .05), (.57, .05), (.59, 0), (1, 0)): g.add_color_stop_rgba(t, .8, .9, 1, a)
    c.set_source(g); c.paint()
    m = (.025, .027, .03); rect(0, 0, 9, 512, m); rect(503, 0, 9, 512, m); rect(0, 0, 512, 12, m); rect(0, 486, 512, 26, m)
    d = 330 if i % 2 else 20                                                   # glass door with a handle
    rect(d, 0, 7, 512, m); rect(d + 155, 0, 7, 512, m); rect(d + 136, 250, 5, 110, (.75, .72, .65))
    c.restore()
S.write_to_png(os.path.join(sys.argv[1] if len(sys.argv) > 1 else ".", "T_ShopWindows_E.png"))
