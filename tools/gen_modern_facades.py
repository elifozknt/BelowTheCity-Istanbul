"""PART 14: contemporary facades for Below The City (own work, numpy only).
One tile = 8 bays x 4 floors = 25.6 m x 12.8 m, like tools/gen_facades.py.
  T_FacadeModern_*   floor-to-ceiling glazing, timber / anthracite cladding, glass balconies
  T_FacadeCurtain_*  unitised curtain wall with spandrels and vertical fins
Outputs per facade: _A (albedo), _N (normal), _E (lit rooms), _M (R metallic, A smoothness: glass reflects, wall does not).
Usage: python tools/gen_modern_facades.py <out dir>
"""
import sys
import numpy as np
from PIL import Image
W, H, BAYS, FLOORS = 2048, 1024, 8, 4
BW, FH = W // BAYS, H // FLOORS
rng = np.random.default_rng(34)


def blank():
    return dict(a=np.zeros((H, W, 3), np.float32), h=np.zeros((H, W), np.float32), e=np.zeros((H, W, 3), np.float32),
                m=np.zeros((H, W), np.float32), s=np.full((H, W), 0.18, np.float32))


def fill(t, x0, y0, x1, y1, col=None, h=None, m=None, s=None):
    sl = (slice(max(0, int(y0)), int(y1)), slice(max(0, int(x0)), int(x1)))
    if col is not None: t['a'][sl] = col
    if h is not None: t['h'][sl] = h
    if m is not None: t['m'][sl] = m
    if s is not None: t['s'][sl] = s


def noise(scale, amp):
    n = rng.normal(0, 1, (H // scale + 1, W // scale + 1)).astype(np.float32)
    im = Image.fromarray(n).resize((W, H), Image.BICUBIC)
    return np.asarray(im) * amp


def glass(t, x0, y0, x1, y1, lit):
    x0, y0, x1, y1 = map(int, (x0, y0, x1, y1))
    h, w = y1 - y0, x1 - x0
    v = np.linspace(0, 1, h)[:, None, None]
    top, bot = np.array([.40, .50, .58]), np.array([.10, .13, .16])
    g = top * (1 - v) ** 1.3 + bot * (1 - (1 - v) ** 1.3)
    g = np.repeat(g, w, 1)
    xs, ys = np.meshgrid(np.arange(w), np.arange(h))          # soft diagonal sky reflection
    streak = np.clip(1 - np.abs(((xs + ys * .55) % (w * 1.7)) - w * .5) / (w * .22), 0, 1)[..., None]
    g = g + streak * .07
    t['a'][y0:y1, x0:x1] = g; t['h'][y0:y1, x0:x1] = -5; t['m'][y0:y1, x0:x1] = .25; t['s'][y0:y1, x0:x1] = .93
    if lit is not None:
        room = np.ones((h, w, 3), np.float32) * lit
        room *= (0.45 + 0.55 * np.exp(-((ys / h - .18) / .35) ** 2))[..., None]      # brighter under the ceiling
        cx = rng.uniform(.2, .8) * w
        room *= (0.6 + .4 * np.exp(-((xs - cx) / (w * .45)) ** 2))[..., None]
        cur = rng.uniform(.0, .28) * w                                                # curtain at one side
        if cur > 6:
            side = xs < cur if rng.random() < .5 else xs > w - cur
            fold = (.55 + .25 * np.sin(xs * .55))[..., None]
            room = np.where(side[..., None], room * fold, room)
        by = int(h * rng.uniform(.62, .78)); bw_ = int(w * rng.uniform(.2, .4)); bx = int(rng.uniform(0, w - bw_))
        room[by:, bx:bx + bw_] *= .35                                                 # furniture silhouette
        t['e'][y0:y1, x0:x1] = room
        t['a'][y0:y1, x0:x1] = t['a'][y0:y1, x0:x1] * .6 + room * .35


WARM, WHITE = np.array([1., .70, .40]), np.array([.95, .92, .84])


def modern():
    t = blank()
    plaster = .86 + noise(8, .012) + noise(64, .015)
    t['a'][:] = np.array([1., .985, .96]) * plaster[..., None]
    frame = (.055, .06, .068)
    for f in range(FLOORS):
        y0 = f * FH
        fill(t, 0, y0, W, y0 + 26, h=9); t['a'][y0:y0 + 26] *= .93                    # slab edge, casts a shadow line
        fill(t, 0, y0 + 26, W, y0 + 31, col=(.30, .30, .31), h=0)
        for b in range(BAYS):
            x0 = b * BW
            kind = 'timber' if (b + f // 2 * 3) % 4 == 1 else 'plain'
            if kind == 'timber':                                                      # vertical timber battens
                for k in range(0, 60, 10):
                    c = np.array([.43, .285, .18]) * rng.uniform(.85, 1.12)
                    fill(t, x0 + k, y0 + 31, x0 + k + 8, y0 + FH, col=c, h=4, s=.3)
                    fill(t, x0 + k + 8, y0 + 31, x0 + k + 10, y0 + FH, col=(.08, .05, .03), h=-2)
            gx0, gx1 = x0 + 66, x0 + BW - 12
            gy0, gy1 = y0 + 40, y0 + FH - 8
            fill(t, gx0 - 7, gy0 - 7, gx1 + 7, gy1 + 5, col=frame, h=2, m=.6, s=.5)
            r = rng.random()
            lit = None if r > .34 else (WARM if r < .25 else WHITE) * rng.uniform(.55, 1.)
            glass(t, gx0, gy0, gx1, gy1, lit)
            mid = (gx0 + gx1) // 2 + (14 if (b + f) % 2 else -14)
            for mx in (mid,): fill(t, mx - 3, gy0, mx + 3, gy1, col=frame, h=1, m=.6, s=.5); t['e'][gy0:gy1, mx - 3:mx + 3] = 0
            if (b * 5 + f * 3) % 8 < 3:                                               # frameless glass balustrade
                ry0, ry1 = y0 + FH - 92, y0 + FH - 2
                sl = (slice(ry0, ry1), slice(gx0 - 14, gx1 + 10))
                t['a'][sl] = t['a'][sl] * .55 + np.array([.42, .52, .53]) * .45; t['s'][sl] = .9; t['h'][sl] = 7; t['e'][sl] *= .6
                fill(t, gx0 - 16, ry0 - 5, gx1 + 12, ry0, col=(.12, .125, .13), h=10, m=.8, s=.6)
    return t


def curtain():
    t = blank()
    alu = (.17, .18, .20)
    n = 16; pw = W // n
    for f in range(FLOORS):
        y0 = f * FH
        lit_run = rng.random(n) < (.5 if f % 2 else .22)
        for k in range(n):
            x0 = k * pw
            lit = WHITE * np.array([.82, .92, 1.]) * rng.uniform(.4, .75) if lit_run[k] else None
            glass(t, x0, y0 + 46, x0 + pw, y0 + FH, lit)
            t['a'][y0 + 46:y0 + FH, x0:x0 + pw] *= np.array([.80, .95, 1.08]) * rng.uniform(.86, 1.08)
            fill(t, x0, y0 + 6, x0 + pw, y0 + 46, col=np.array([.075, .095, .115]) * rng.uniform(.9, 1.15), h=-3, m=.35, s=.86)
        fill(t, 0, y0, W, y0 + 6, col=alu, h=2, m=.8, s=.55); fill(t, 0, y0 + 44, W, y0 + 48, col=alu, h=1, m=.8, s=.55)
        t['e'][y0 + 44:y0 + 48] = 0
    for k in range(n + 1):
        x = k * pw; big = k % 2 == 0; w = 6 if big else 2
        fill(t, x - w, 0, x + w, H, col=(.62, .63, .65) if big else alu, h=10 if big else 2, m=.85, s=.6); t['e'][:, max(0, x - w):x + w] = 0
    return t


def save(t, name, out):
    Image.fromarray((np.clip(t['a'], 0, 1) * 255).astype(np.uint8)).save(f'{out}/T_{name}_A.png')
    h = sum(np.roll(np.roll(t['h'], i, 0), j, 1) for i in (-1, 0, 1) for j in (-1, 0, 1)) / 9
    dx = (np.roll(h, -1, 1) - np.roll(h, 1, 1)) * .16; dy = (np.roll(h, -1, 0) - np.roll(h, 1, 0)) * .16
    n = np.dstack([-dx, dy, np.ones_like(h)]); n /= np.linalg.norm(n, axis=2, keepdims=True)
    Image.fromarray(((n * .5 + .5) * 255).astype(np.uint8)).save(f'{out}/T_{name}_N.png')
    e = Image.fromarray((np.clip(t['e'], 0, 1) * 255).astype(np.uint8)); e.resize((W // 2, H // 2), Image.LANCZOS).save(f'{out}/T_{name}_E.png')
    m = (np.clip(t['m'], 0, 1) * 255).astype(np.uint8)
    ms = Image.fromarray(np.dstack([m, m, m, (np.clip(t['s'], 0, 1) * 255).astype(np.uint8)]), 'RGBA'); ms.resize((W // 2, H // 2), Image.BOX).save(f'{out}/T_{name}_M.png')


if __name__ == '__main__':
    out = sys.argv[1]
    save(modern(), 'FacadeModern', out); save(curtain(), 'FacadeCurtain', out)
