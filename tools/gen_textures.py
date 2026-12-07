"""Procedural, tileable surface textures for Below The City (made in-project, CC0).

Each material gets an albedo detail map (near-white, multiplied by the material's _BaseColor in URP Lit)
and a tangent-space normal map derived from a height field. Some get an emission mask.
Run: python3 tools/gen_textures.py <output dir>
"""
import os, sys
import numpy as np
from PIL import Image
from scipy import ndimage

OUT = sys.argv[1] if len(sys.argv) > 1 else "Assets/_BelowTheCity/Art/Textures"
os.makedirs(OUT, exist_ok=True)
N = 512
rng = np.random.default_rng(1453)


def tile_noise(n, scale, octaves=4, seed=0):
    """Tileable value noise (sum of octaves, periodic by construction)."""
    r = np.random.default_rng(seed)
    out = np.zeros((n, n))
    amp, total = 1.0, 0.0
    for o in range(octaves):
        cells = int(scale * (2 ** o))
        grid = r.random((cells, cells))
        # periodic bicubic-ish upsample
        big = ndimage.zoom(np.tile(grid, (3, 3)), n / cells, order=3, mode='wrap')
        s = big.shape[0] // 3
        out += amp * big[s:s + n, s:s + n][:n, :n]
        total += amp
        amp *= 0.5
    out /= total
    return (out - out.min()) / (np.ptp(out) + 1e-9)


def voronoi(n, count, seed=0, jitter=0.85):
    """Tileable Voronoi: returns (distance to edge proxy F2-F1, cell id)."""
    r = np.random.default_rng(seed)
    k = int(np.sqrt(count))
    pts = []
    for i in range(k):
        for j in range(k):
            pts.append(((i + 0.5 + (r.random() - 0.5) * jitter) / k, (j + 0.5 + (r.random() - 0.5) * jitter) / k))
    pts = np.array(pts)
    allp = np.concatenate([pts + [dx, dy] for dx in (-1, 0, 1) for dy in (-1, 0, 1)])
    ids = np.tile(np.arange(len(pts)), 9)
    yy, xx = np.mgrid[0:n, 0:n] / n
    f1 = np.full((n, n), 9.0); f2 = np.full((n, n), 9.0); cid = np.zeros((n, n), int)
    for p, idx in zip(allp, ids):
        d = np.sqrt((xx - p[0]) ** 2 + (yy - p[1]) ** 2)
        closer = d < f1
        f2 = np.where(closer, f1, np.minimum(f2, d))
        cid = np.where(closer, idx, cid)
        f1 = np.where(closer, d, f1)
    return f2 - f1, cid


def normal_from_height(h, strength):
    gx = (np.roll(h, -1, 1) - np.roll(h, 1, 1)) * strength
    gy = (np.roll(h, -1, 0) - np.roll(h, 1, 0)) * strength
    nz = np.ones_like(h)
    l = np.sqrt(gx ** 2 + gy ** 2 + nz ** 2)
    nx, ny, nz = -gx / l, gy / l, nz / l   # Unity: OpenGL-style (+Y up)
    return np.stack([(nx + 1) * 0.5, (ny + 1) * 0.5, (nz + 1) * 0.5], -1)


def save_rgb(name, rgb):
    Image.fromarray((np.clip(rgb, 0, 1) * 255).astype(np.uint8), 'RGB').save(os.path.join(OUT, name + '.png'), optimize=True)


def save_gray_as_albedo(name, g, tint=(1, 1, 1)):
    save_rgb(name, np.stack([g * tint[0], g * tint[1], g * tint[2]], -1))


def bricks(n, rows, cols, mortar, seed, offset=0.5):
    """Running-bond blocks: returns (mask 1=brick, per-brick random value)."""
    r = np.random.default_rng(seed)
    yy, xx = np.mgrid[0:n, 0:n] / n
    row = np.floor(yy * rows).astype(int)
    x = (xx * cols + (row % 2) * offset) % cols
    col = np.floor(x).astype(int)
    fy = (yy * rows) % 1.0
    fx = x % 1.0
    m = (fy > mortar * rows / cols) & (fy < 1 - mortar * rows / cols) & (fx > mortar) & (fx < 1 - mortar)
    vals = r.random((rows, cols + 1))
    return m.astype(float), vals[row % rows, col % (cols + 1)]


def main():
    # --- Asphalt (2 m): aggregate speckle + soft patches + hairline cracks
    base = 0.72 + 0.18 * tile_noise(N, 3, 5, 1)
    speck = (rng.random((N, N)) > 0.93) * rng.random((N, N)) * 0.35
    cr, _ = voronoi(N, 16, 7, 1.0)
    cracks = np.clip(1 - cr / 0.006, 0, 1) * (tile_noise(N, 4, 3, 9) > 0.55)
    alb = np.clip(base + speck - cracks * 0.18, 0, 1)
    save_gray_as_albedo('T_Asphalt_A', alb)
    save_rgb('T_Asphalt_N', normal_from_height(alb * 0.6 - cracks * 0.35 + rng.random((N, N)) * 0.15, 3.0))

    # --- Cobblestone (1.5 m): rounded Voronoi stones with grout
    edge, cid = voronoi(N, 64, 11, 0.7)
    stone = np.clip(edge / 0.03, 0, 1) ** 0.6
    shade = 0.75 + 0.25 * np.random.default_rng(3).random(cid.max() + 1)[cid]
    alb = np.clip(0.45 + 0.55 * stone * shade * (0.85 + 0.15 * tile_noise(N, 8, 3, 4)), 0, 1)
    save_gray_as_albedo('T_Cobble_A', alb)
    save_rgb('T_Cobble_N', normal_from_height(stone * 1.0 + tile_noise(N, 16, 2, 5) * 0.1, 6.0))

    # --- Paving tiles (1 m, 2x2 slabs)
    m, v = bricks(N, 2, 2, 0.012, 21, offset=0.0)
    alb = np.clip((0.78 + 0.12 * v) * (0.88 + 0.12 * tile_noise(N, 6, 4, 22)) * (0.55 + 0.45 * m), 0, 1)
    save_gray_as_albedo('T_Paving_A', alb)
    save_rgb('T_Paving_N', normal_from_height(m * 0.8 + tile_noise(N, 12, 2, 23) * 0.15, 4.0))

    # --- Plaster facade (3 m): stains, floor course line, subtle vertical streaks
    stains = tile_noise(N, 2, 5, 31)
    streak = ndimage.gaussian_filter1d(rng.random((1, N)).repeat(N, 0), 3, axis=1, mode='wrap')
    yy = np.mgrid[0:N, 0:N][0] / N
    course = ((yy % 1.0) > 0.955).astype(float)
    alb = np.clip(0.80 + 0.14 * stains - 0.10 * (streak - 0.5) - 0.12 * course, 0, 1)
    save_gray_as_albedo('T_Plaster_A', alb)
    save_rgb('T_Plaster_N', normal_from_height(tile_noise(N, 24, 3, 32) * 0.3 - course * 0.4, 2.5))

    # --- Brick (1 m: 12 rows x 4 cols)
    m, v = bricks(N, 12, 4, 0.03, 41)
    alb = np.clip((0.70 + 0.3 * v) * (0.9 + 0.1 * tile_noise(N, 16, 3, 42)) * (0.62 + 0.38 * m), 0, 1)
    save_rgb('T_Brick_A', np.stack([alb, alb * 0.93, alb * 0.88], -1))
    save_rgb('T_Brick_N', normal_from_height(ndimage.gaussian_filter(m, 1.2, mode='wrap') + tile_noise(N, 24, 2, 43) * 0.15, 5.0))

    # --- Ashlar stone (2 m: 5 rows x 3 cols) for Galata, quay and cistern
    m, v = bricks(N, 5, 3, 0.012, 51)
    alb = np.clip((0.78 + 0.22 * v) * (0.8 + 0.2 * tile_noise(N, 10, 5, 52)) * (0.6 + 0.4 * m), 0, 1)
    save_gray_as_albedo('T_Stone_A', alb)
    save_rgb('T_Stone_N', normal_from_height(ndimage.gaussian_filter(m, 2.0, mode='wrap') + tile_noise(N, 20, 3, 53) * 0.25, 5.0))

    # --- Concrete (2 m): mottled + form-panel seams + tie holes
    m, _ = bricks(N, 2, 1, 0.004, 61, offset=0.0)
    yy, xx = np.mgrid[0:N, 0:N] / N
    holes = (((xx * 4) % 1 - 0.5) ** 2 + ((yy * 4) % 1 - 0.5) ** 2) < 0.0012
    alb = np.clip((0.78 + 0.2 * tile_noise(N, 6, 5, 62)) * (0.8 + 0.2 * m) - holes * 0.35, 0, 1)
    save_gray_as_albedo('T_Concrete_A', alb)
    save_rgb('T_Concrete_N', normal_from_height(m * 0.5 - holes * 0.8 + tile_noise(N, 32, 2, 63) * 0.1, 3.0))

    # --- Metal panels (2 m: 2x2 plates, rivets, wear)
    m, v = bricks(N, 2, 2, 0.006, 71, offset=0.0)
    fy = (yy * 2) % 1; fx = (xx * 2) % 1
    rivet = np.zeros((N, N))
    for cx in (0.06, 0.94):
        for cy in (0.06, 0.94):
            rivet = np.maximum(rivet, np.clip(1 - np.sqrt((fx - cx) ** 2 + (fy - cy) ** 2) / 0.018, 0, 1))
    wear = tile_noise(N, 8, 5, 72)
    alb = np.clip((0.70 + 0.15 * v + 0.15 * wear) * (0.55 + 0.45 * m) + rivet * 0.25, 0, 1)
    save_gray_as_albedo('T_Metal_A', alb)
    save_rgb('T_Metal_N', normal_from_height(m * 0.6 + rivet * 0.8 + wear * 0.1, 4.0))

    # --- District Zero floor (2 m): dark tiles with glowing teal seams (emission mask)
    m, v = bricks(N, 4, 4, 0.01, 81, offset=0.0)
    seams = 1 - m
    alb = np.clip((0.55 + 0.2 * v) * (0.85 + 0.15 * tile_noise(N, 8, 4, 82)) * (0.4 + 0.6 * m), 0, 1)
    save_gray_as_albedo('T_DZFloor_A', alb)
    save_rgb('T_DZFloor_N', normal_from_height(m * 0.6 + tile_noise(N, 24, 2, 83) * 0.1, 4.0))
    glow = ndimage.gaussian_filter(seams, 1.5, mode='wrap')
    glow = glow / glow.max()
    save_rgb('T_DZFloor_E', np.stack([glow * 0.1, glow * 0.9, glow], -1))

    # --- Water ripples normal (8 m)
    h = tile_noise(N, 4, 6, 91) * 0.6 + tile_noise(N, 12, 3, 92) * 0.4
    save_rgb('T_Water_N', normal_from_height(h, 5.0))

    # --- Rock (4 m) for District Zero cavern
    h = tile_noise(N, 3, 7, 101)
    alb = np.clip(0.55 + 0.45 * h, 0, 1)
    save_gray_as_albedo('T_Rock_A', alb)
    save_rgb('T_Rock_N', normal_from_height(h, 9.0))

    print("textures ->", OUT, sorted(os.listdir(OUT)))


main()
