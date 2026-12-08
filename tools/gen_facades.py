"""Procedural building facade textures for BELOW THE CITY (made in-project, CC0).

One tile = 8 bays x 4 floors = 25.6 m x 12.8 m (floor height 3.2 m, same grid the buildings use).
The world-UV box meshes (BoxMeshLibrary) put v = 0 at the bottom of every wall, so floors line up with the street.
For each style:  T_Facade<Style>_A.png  albedo (2048x1024, near-white walls so the material tint colours them)
                 T_Facade<Style>_N.png  normal map (1024x512: recessed glass, raised frames, cornices, balconies)
                 T_Facade<Style>_E.png  emission (1024x512: lit windows - warm, cool, a few neon-pink TVs)
Styles: Historic (Beyoğlu-style tall windows, stone surrounds, shutters, cornices), Apartment (concrete balconies,
wide windows, AC units), Office (curtain wall), Brick (historic windows on brick).
Usage: python3 tools/gen_facades.py <output dir>
"""
import os
import sys

import numpy as np
from PIL import Image
from scipy import ndimage

OUT = sys.argv[1] if len(sys.argv) > 1 else "Assets/_BelowTheCity/Art/Textures"
os.makedirs(OUT, exist_ok=True)

PPM = 80                      # pixels per metre (albedo)
BAYS, FLOORS = 8, 4
FLOOR_H = 3.2
TW, TH = 25.6, FLOOR_H * FLOORS
W, H = int(TW * PPM), int(TH * PPM)    # 2048 x 1024


class Canvas:
    """Arrays in v-up order (row 0 = bottom of the wall)."""

    def __init__(self, seed):
        self.rng = np.random.default_rng(seed)
        self.alb = np.ones((H, W, 3))
        self.hgt = np.zeros((H, W))
        self.emi = np.zeros((H, W, 3))

    @staticmethod
    def px(m):
        return int(round(m * PPM))

    def sl(self, u0, v0, u1, v1):
        return slice(max(0, self.px(v0)), min(H, self.px(v1))), slice(max(0, self.px(u0)), min(W, self.px(u1)))

    def rect(self, u0, v0, u1, v1, color=None, height=None, emit=None, mul=None):
        r, c = self.sl(u0, v0, u1, v1)
        if color is not None:
            self.alb[r, c] = color
        if mul is not None:
            self.alb[r, c] *= mul
        if height is not None:
            self.hgt[r, c] = height
        if emit is not None:
            self.emi[r, c] = emit


def wrap_noise(shape, sigma, seed):
    n = np.random.default_rng(seed).standard_normal(shape)
    n = ndimage.gaussian_filter(n, sigma, mode="wrap")
    return (n - n.mean()) / (n.std() + 1e-9)


def normal_from_height(h, strength):
    gx = (np.roll(h, -1, 1) - np.roll(h, 1, 1)) * strength
    gy = (np.roll(h, -1, 0) - np.roll(h, 1, 0)) * strength      # h is v-up: +row = +v
    nz = np.ones_like(h)
    l = np.sqrt(gx ** 2 + gy ** 2 + nz ** 2)
    return np.stack([(-gx / l + 1) * 0.5, (-gy / l + 1) * 0.5, (nz / l + 1) * 0.5], -1)


def save(name, cv, normal_strength=3.0, emission_scale=1.0):
    def img(a):
        return Image.fromarray((np.clip(np.flipud(a), 0, 1) * 255).astype(np.uint8), "RGB")
    img(cv.alb).save(os.path.join(OUT, f"T_{name}_A.png"), optimize=True)
    h = ndimage.zoom(cv.hgt, 0.5, order=1)
    img(normal_from_height(h, normal_strength)).save(os.path.join(OUT, f"T_{name}_N.png"), optimize=True)
    e = ndimage.zoom(cv.emi * emission_scale, (0.5, 0.5, 1), order=1)
    img(e).save(os.path.join(OUT, f"T_{name}_E.png"), optimize=True)
    print(name, cv.alb.shape, "lit px %.1f%%" % (100 * (cv.emi.max(-1) > 0.05).mean()))


LIGHTS = [((1.0, 0.70, 0.40), 0.55), ((1.0, 0.82, 0.58), 0.2), ((0.62, 0.78, 1.0), 0.15), ((0.85, 0.35, 1.0), 0.1)]


def pick_light(rng):
    r, acc = rng.random(), 0.0
    for col, p in LIGHTS:
        acc += p
        if r < acc:
            return np.array(col)
    return np.array(LIGHTS[0][0])


def window(cv, u0, v0, w, h, lit_p, frame=0.06, transom=True, curtains=True, glass=(0.06, 0.075, 0.09)):
    """Glass pane with a light frame and a mullion cross; maybe lit from inside (with curtains)."""
    rng = cv.rng
    cv.rect(u0, v0, u0 + w, v0 + h, color=(0.85, 0.85, 0.83), height=0.15)                 # frame
    gu0, gv0, gu1, gv1 = u0 + frame, v0 + frame, u0 + w - frame, v0 + h - frame
    lit = rng.random() < lit_p
    if lit:
        col = pick_light(rng) * rng.uniform(0.55, 1.0)
        r, c = cv.sl(gu0, gv0, gu1, gv1)
        hh, ww = cv.alb[r, c].shape[:2]
        if hh == 0 or ww == 0:
            return
        yy = np.linspace(0, 1, hh)[:, None]
        xx = np.linspace(0, 1, ww)[None, :]
        glow = 0.55 + 0.45 * yy ** 1.5                                                # ceiling lamp: brighter at the top
        if curtains and rng.random() < 0.7:
            cw = rng.uniform(0.12, 0.3)
            glow = glow * np.where((xx < cw) | (xx > 1 - cw), 0.35, 1.0)                # drawn curtains at the sides
        if rng.random() < 0.25:                                                         # a silhouette / furniture
            cx, sw = rng.uniform(0.3, 0.7), rng.uniform(0.08, 0.18)
            glow = glow * np.where((np.abs(xx - cx) < sw) & (yy < rng.uniform(0.4, 0.75)), 0.25, 1.0)
        cv.emi[r, c] = glow[..., None] * col
        cv.alb[r, c] = 0.12 + 0.35 * glow[..., None] * col
    else:
        r, c = cv.sl(gu0, gv0, gu1, gv1)
        hh = cv.alb[r, c].shape[0]
        refl = np.linspace(0.0, 1.0, max(1, hh))[:, None, None]
        cv.alb[r, c] = np.array(glass) * (0.8 + 0.6 * refl)                            # sky reflection gradient
    cv.hgt[cv.sl(gu0, gv0, gu1, gv1)] = -0.35                                           # recessed glass
    # mullion + transom (do not glow)
    mid = u0 + w / 2
    cv.rect(mid - 0.025, gv0, mid + 0.025, gv1, color=(0.8, 0.8, 0.78), height=-0.2, emit=(0, 0, 0))
    if transom:
        tv = v0 + h * 0.7
        cv.rect(gu0, tv - 0.025, gu1, tv + 0.025, color=(0.8, 0.8, 0.78), height=-0.2, emit=(0, 0, 0))
    return lit


def plaster(cv, seed, base=0.93, grime=0.06):
    n1 = wrap_noise((H, W), 22, seed)
    n2 = wrap_noise((H, W), 3, seed + 1)
    g = base + 0.025 * n1 + 0.012 * n2
    # rain streaks under every window line
    streak = wrap_noise((H, W // 8), (30, 0.6), seed + 2)
    streak = np.repeat(streak, 8, axis=1)
    g -= grime * np.clip(streak, 0, None) * 0.4
    cv.alb[:] = np.clip(g, 0, 1)[..., None]
    cv.hgt[:] = 0.04 * n2


def historic(seed=11, brick=False):
    cv = Canvas(seed)
    if brick:
        rows, cols = int(TH / 0.08), int(TW / 0.256)
        yy, xx = np.mgrid[0:H, 0:W]
        row = (yy / PPM / 0.08).astype(int)
        x = xx / PPM / 0.256 + (row % 2) * 0.5
        fx, fy = x % 1.0, (yy / PPM / 0.08) % 1.0
        mortar = (fy < 0.14) | (fx < 0.045)
        brick_val = np.random.default_rng(seed).random((rows + 1, cols + 2))[row % (rows + 1), x.astype(int) % (cols + 2)]
        g = np.where(mortar, 1.0, 0.78 + 0.22 * brick_val)
        cv.alb[:] = (g * (0.9 + 0.05 * wrap_noise((H, W), 15, seed)))[..., None]
        cv.hgt[:] = np.where(mortar, -0.25, 0.0)
    else:
        plaster(cv, seed)
    for f in range(FLOORS):
        fv = f * FLOOR_H
        # string course / cornice at each floor line (raised, lighter)
        cv.rect(0, fv, TW, fv + 0.22, color=(0.97, 0.96, 0.94), height=0.5)
        cv.rect(0, fv + 0.22, TW, fv + 0.3, mul=0.82, height=0.25)                       # its shadow line
        for b in range(BAYS):
            bu = b * 3.2
            w, h = 1.1, 2.05
            u0, v0 = bu + (3.2 - w) / 2, fv + 0.75
            # stone surround + lintel + sill
            cv.rect(u0 - 0.16, v0 - 0.1, u0 + w + 0.16, v0 + h + 0.12, color=(0.96, 0.95, 0.92), height=0.3)
            cv.rect(u0 - 0.26, v0 + h + 0.12, u0 + w + 0.26, v0 + h + 0.34, color=(0.98, 0.97, 0.95), height=0.55)
            cv.rect(u0 - 0.22, v0 - 0.18, u0 + w + 0.22, v0 - 0.08, color=(0.97, 0.96, 0.93), height=0.6)
            cv.rect(u0 - 0.22, v0 - 0.26, u0 + w + 0.22, v0 - 0.18, mul=0.7)                # sill shadow
            window(cv, u0, v0, w, h, lit_p=0.42)
            r = cv.rng.random()
            if r < 0.35:   # open shutters on both sides
                for su in (u0 - 0.16 - 0.5, u0 + w + 0.16):
                    cv.rect(su, v0, su + 0.5, v0 + h, color=(0.42, 0.44, 0.4), height=0.2)
                    for k in range(12):   # louvres
                        lv = v0 + 0.08 + k * (h - 0.16) / 12
                        cv.rect(su + 0.04, lv, su + 0.46, lv + 0.05, mul=0.75, height=0.1)
            elif r < 0.6 and f > 0:   # French balcony railing
                cv.rect(u0 - 0.1, v0, u0 + w + 0.1, v0 + 0.05, color=(0.12, 0.12, 0.13), height=0.7)
                cv.rect(u0 - 0.1, v0 + 0.85, u0 + w + 0.1, v0 + 0.9, color=(0.12, 0.12, 0.13), height=0.7)
                for k in range(12):
                    bu2 = u0 - 0.1 + k * (w + 0.2) / 11
                    cv.rect(bu2, v0, bu2 + 0.025, v0 + 0.88, color=(0.12, 0.12, 0.13), height=0.7)
    # quoins (corner stones) every 4 bays
    for qu in (0.0, 12.8):
        for k in range(int(TH / 0.4)):
            if k % 2 == 0:
                cv.rect(qu, k * 0.4, qu + 0.35, k * 0.4 + 0.36, color=(0.98, 0.97, 0.95), height=0.35)
    return cv


def apartment(seed=23):
    cv = Canvas(seed)
    plaster(cv, seed, base=0.9, grime=0.1)
    for f in range(FLOORS):
        fv = f * FLOOR_H
        # balcony slab (raised concrete band) + its shadow
        cv.rect(0, fv + 0.0, TW, fv + 0.2, color=(0.9, 0.9, 0.9), height=0.8)
        cv.rect(0, fv - 0.18, TW, fv, mul=0.65, height=0.2)
        for b in range(BAYS):
            bu = b * 3.2
            u0, v0, w, h = bu + 0.7, fv + 0.95, 1.8, 1.45
            window(cv, u0, v0, w, h, lit_p=0.4, frame=0.05, transom=False, glass=(0.07, 0.085, 0.1))
            r = cv.rng.random()
            if r < 0.5:   # balcony railing (metal + frosted panel)
                cv.rect(bu + 0.15, fv + 0.2, bu + 3.05, fv + 1.15, color=(0.55, 0.58, 0.6), height=0.6, emit=(0, 0, 0))
                cv.rect(bu + 0.15, fv + 1.1, bu + 3.05, fv + 1.16, color=(0.2, 0.2, 0.22), height=0.7)
            if cv.rng.random() < 0.3:   # AC unit
                au = bu + (0.1 if cv.rng.random() < 0.5 else 2.55)
                cv.rect(au, fv + 1.4, au + 0.55, fv + 1.85, color=(0.86, 0.86, 0.84), height=0.9)
                cv.rect(au + 0.05, fv + 1.45, au + 0.5, fv + 1.55, mul=0.6)
    return cv


def office(seed=37):
    cv = Canvas(seed)
    cv.alb[:] = (0.1, 0.13, 0.17)
    panel = 1.6
    n_pan = int(TW / panel)
    for f in range(FLOORS):
        fv = f * FLOOR_H
        floor_lit = cv.rng.random() < 0.65
        tint = np.array((0.78, 0.88, 1.0)) if cv.rng.random() < 0.75 else np.array((1.0, 0.86, 0.66))
        for p in range(n_pan):
            pu = p * panel
            # spandrel (opaque band at the slab)
            cv.rect(pu, fv, pu + panel, fv + 0.85, color=(0.13, 0.15, 0.18), height=0.0)
            r, c = cv.sl(pu, fv + 0.85, pu + panel, fv + FLOOR_H)
            hh = cv.alb[r, c].shape[0]
            refl = np.linspace(0.0, 1.0, max(1, hh))[:, None, None]
            cv.alb[r, c] = np.array((0.16, 0.22, 0.3)) * (0.7 + 0.7 * refl)
            if floor_lit and cv.rng.random() < 0.8:
                # office ceiling: bright strip near the top, desks below
                k = cv.rng.uniform(0.6, 1.0)
                yy = np.linspace(0, 1, max(1, hh))[:, None]
                glow = (0.35 + 0.65 * (yy > 0.82)) * k
                cv.emi[r, c] = glow[..., None] * tint
                cv.alb[r, c] = cv.alb[r, c] * 0.6 + 0.3 * glow[..., None] * tint
            # mullions
            cv.rect(pu, fv, pu + 0.06, fv + FLOOR_H, color=(0.55, 0.58, 0.62), height=0.5, emit=(0, 0, 0))
        cv.rect(0, fv + 0.85, TW, fv + 0.9, color=(0.5, 0.53, 0.57), height=0.5, emit=(0, 0, 0))
    return cv


def main():
    save("FacadeHistoric", historic(11))
    save("FacadeBrick", historic(17, brick=True))
    save("FacadeApartment", apartment(23))
    save("FacadeOffice", office(37), normal_strength=2.0)


main()
