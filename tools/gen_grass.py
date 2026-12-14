"""PART 7: grass terrain texture (tileable 512, CC0, made in-project). Usage: python3 tools/gen_grass.py <out dir>"""
import os, sys
import numpy as np
from PIL import Image
from scipy import ndimage  # noqa: F401  (used by the copied helpers)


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


def normal_from_height(h, strength):
    gx = (np.roll(h, -1, 1) - np.roll(h, 1, 1)) * strength
    gy = (np.roll(h, -1, 0) - np.roll(h, 1, 0)) * strength
    nz = np.ones_like(h)
    l = np.sqrt(gx ** 2 + gy ** 2 + nz ** 2)
    nx, ny, nz = -gx / l, gy / l, nz / l   # Unity: OpenGL-style (+Y up)
    return np.stack([(nx + 1) * 0.5, (ny + 1) * 0.5, (nz + 1) * 0.5], -1)



OUT = sys.argv[1] if len(sys.argv) > 1 else "Assets/_BelowTheCity/Art/Textures"
N = 512
rng = np.random.default_rng(7)
blades = rng.random((N, N)) ** 3
patch = tile_noise(N, 6, 3, 91)
fine = tile_noise(N, 48, 2, 92)
g = 0.55 + 0.25 * patch + 0.2 * blades + 0.08 * fine
dry = np.clip(tile_noise(N, 4, 2, 93) - 0.55, 0, 1) * 1.6
r = (0.16 + 0.22 * dry) * g
gg = (0.34 + 0.08 * dry) * g
b = (0.10 + 0.04 * dry) * g
Image.fromarray((np.clip(np.stack([r, gg, b], -1), 0, 1) * 255).astype(np.uint8), "RGB").save(os.path.join(OUT, "T_Grass_A.png"))
n = normal_from_height(blades * 0.6 + patch * 0.3, 3.0)
Image.fromarray((np.clip(n, 0, 1) * 255).astype(np.uint8), "RGB").save(os.path.join(OUT, "T_Grass_N.png"))
print("ok")
