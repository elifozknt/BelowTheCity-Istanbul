"""Recolour the Rocketbox Male_Adult_04 body texture to the courier concept:
white tee, charcoal-black jeans, white sneakers with a dark-brown stripe (jacket stays black).
Also converts the 2K TGA maps to compressed PNG/JPG for the project.
Usage: python3 tools/recolor_courier.py <rocketbox Textures dir> <output dir>
The source textures are from Microsoft Rocketbox (MIT licence)."""
import sys, os
import numpy as np
from PIL import Image

src, out = sys.argv[1], sys.argv[2]
os.makedirs(out, exist_ok=True)

def hsv(rgb):
    r, g, b = rgb[..., 0], rgb[..., 1], rgb[..., 2]
    mx, mn = rgb.max(-1), rgb.min(-1); d = mx - mn + 1e-6
    h = np.where(mx == r, ((g - b) / d) % 6, np.where(mx == g, (b - r) / d + 2, (r - g) / d + 4)) * 60
    s = np.where(mx > 0, (mx - mn) / (mx + 1e-6), 0)
    return h, s, mx

body = np.asarray(Image.open(f"{src}/m006_body_color.tga").convert("RGB")).astype(np.float32) / 255
H, W, _ = body.shape
yy, xx = np.mgrid[0:H, 0:W] / H
h, s, v = hsv(body)
lum = body @ np.array([0.299, 0.587, 0.114])

# regions in UV space (measured on the texture)
pants = ((xx < 0.30) | (xx > 0.70)) & (yy < 0.43)
hem = (yy > 0.79) & (yy < 0.85) & (xx > 0.30) & (xx < 0.70)          # tee hem band between the shoes
shoes = (yy > 0.68) & (((xx > 0.22) & (xx < 0.36)) | ((xx > 0.61) & (xx < 0.75))) & ~hem
tee = ((h > 170) & (h < 215) | (h > 280) & (h < 335)) & (s > 0.30) & ~shoes   # cyan + magenta print

res = body.copy()
# tee -> warm white keeping the cloth shading
shade = np.clip((lum - lum[tee].mean()) * 1.6 + 0.90, 0.55, 0.98) if tee.any() else lum
white = np.stack([shade * 0.97, shade * 0.96, shade * 0.94], -1)
res[tee] = white[tee]

# pants -> charcoal black denim (keep folds, slight cool tint)
g = np.clip(lum * 0.62, 0, 1)
denim = np.stack([g * 0.92, g * 0.95, g * 1.05], -1)
res[pants] = denim[pants]

# jacket (everything else that is dark cloth) -> neutral charcoal, a touch darker (concept: black jacket)
skin = (h > 5) & (h < 45) & (s > 0.25) & (lum > 0.25)
hood = (lum > 0.40) & (s < 0.12)
jacket = ~(pants | tee | shoes | skin | hood) & (lum < 0.40)
gj = lum * 0.78
res[jacket] = np.stack([gj * 0.98, gj * 0.99, gj * 1.02], -1)[jacket]

# shoes: coloured accents -> dark brown stripe, rest whiter
accent = shoes & (s > 0.30)
brown = np.stack([0.22 + lum * 0.2, 0.15 + lum * 0.15, 0.11 + lum * 0.1], -1)
res[accent] = brown[accent]
bright = shoes & ~accent & (lum > 0.45)
res[bright] = np.clip(body[bright] * 1.08 + 0.04, 0, 1)

Image.fromarray((res * 255).astype(np.uint8)).save(f"{out}/Courier_Body_Albedo.jpg", quality=92)
print("tee px", int(tee.sum()), "pants px", int(pants.sum()), "shoe accent px", int(accent.sum()))

# other maps: straight conversion (PNG keeps normals exact; colour maps as PNG too)
for name, dst in [("m006_head_color", "Courier_Head_Albedo.jpg"), ("m006_body_specular", "Courier_Body_Spec.jpg"),
                  ("m006_head_specular", "Courier_Head_Spec.jpg")]:
    Image.open(f"{src}/{name}.tga").convert("RGB").save(f"{out}/{dst}", quality=92)
for name, dst in [("m006_body_normal", "Courier_Body_Normal.png"), ("m006_head_normal", "Courier_Head_Normal.png")]:
    Image.open(f"{src}/{name}.tga").convert("RGB").save(f"{out}/{dst}", optimize=True)   # normals stay lossless
Image.open(f"{src}/m006_opacity_color.tga").convert("RGBA").save(f"{out}/Courier_Hair_Opacity.png", optimize=True)
