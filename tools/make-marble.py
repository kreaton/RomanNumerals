"""Makes the two stone textures of the app from noise: the veined marble of the slab and the weathered
block wall behind it. Both repeat without a seam. Needs numpy and Pillow.

Run:  python tools/make-marble.py
"""
from pathlib import Path

import numpy as np
from PIL import Image

N = 1024
OUT = Path(__file__).resolve().parent.parent / "src/RomanNumerals/wwwroot/img"
rng = np.random.default_rng(1)


def noise(power, stretch=(1.0, 1.0), low=1.0):
    """Seamless noise with a 1/f^power spectrum, roughly -1..1. A stretch above 1 smears along that axis (y, x)."""
    fy = np.fft.fftfreq(N)[:, None] * N * stretch[0]
    fx = np.fft.fftfreq(N)[None, :] * N * stretch[1]
    f = np.hypot(fy, fx)
    spectrum = np.where(f >= low, 1 / np.maximum(f, 1e-9) ** power, 0)
    field = np.fft.ifft2(np.fft.fft2(rng.standard_normal((N, N))) * spectrum).real
    return field / field.std() / 2.2


def warp(field, dy, dx):
    """Reads the field at displaced positions, wrapping round the edges."""
    y, x = np.mgrid[0:N, 0:N]
    y, x = y + dy, x + dx
    y0, x0 = np.floor(y).astype(int), np.floor(x).astype(int)
    ty, tx = y - y0, x - x0
    at = lambda a, b: field[a % N, b % N]
    return ((at(y0, x0) * (1 - tx) + at(y0, x0 + 1) * tx) * (1 - ty)
            + (at(y0 + 1, x0) * (1 - tx) + at(y0 + 1, x0 + 1) * tx) * ty)


def mix(colour, target, amount):
    return colour + (np.array(target, float) - colour) * np.clip(amount, 0, 1)[..., None]


def save(colour, name, quality):
    OUT.mkdir(parents=True, exist_ok=True)
    Image.fromarray(np.clip(colour, 0, 255).astype(np.uint8)).save(OUT / name, quality=quality, optimize=True, progressive=True)
    print(f"  {name}  {(OUT / name).stat().st_size // 1024} KB")


def marble():
    colour = np.full((N, N, 3), (226, 223, 217), float)
    colour = mix(colour, (186, 184, 182), 0.55 * np.clip(noise(1.9) + 0.25, 0, 1))      # grey clouds
    colour = mix(colour, (214, 196, 168), 0.45 * np.clip(noise(2.0), 0, 1))             # iron stain
    bend = [noise(1.9) * 60 for _ in range(2)]
    strength = np.clip(noise(1.7) + 0.45, 0, 1)
    for low, width, depth, tint in ((2, 0.030, 0.75, (112, 112, 116)), (4, 0.022, 0.45, (128, 118, 106))):
        ridge = np.abs(warp(noise(2.3, (1.5, 0.8), low), *bend))                        # veins run where noise crosses zero
        colour = mix(colour, tint, depth * strength * np.exp(-(ridge / width) ** 1.2))
        colour = mix(colour, tint, 0.22 * strength * np.exp(-ridge / (width * 6)))      # soft halo
    colour += (noise(0.35) * 5)[..., None]                                              # crystal grain
    colour = mix(colour, (120, 112, 102), 0.6 * (noise(0.9, low=20) > 1.55))            # pits
    save(colour, "marble.jpg", 80)


def wall():
    colour = np.full((N, N, 3), (150, 141, 128), float)
    colour = mix(colour, (112, 103, 92), 0.6 * np.clip(noise(1.5, (1, 3)) + 0.1, 0, 1))  # travertine beds
    colour = mix(colour, (176, 166, 150), 0.5 * np.clip(noise(1.4, (1, 2)), 0, 1))
    pits = np.clip((noise(1.1, (1, 2.6), 12) - 1.0) * 3, 0, 1)
    colour = mix(colour, (74, 66, 57), 0.7 * pits)
    colour += (np.roll(pits, 2, 0) - pits)[..., None] * 16                               # light on the lower lip
    colour += (noise(0.4) * 6)[..., None]

    # Two courses of blocks, the second shifted by half a block, with worn joints.
    y, x = np.mgrid[0:N, 0:N]
    wobble = noise(1.6) * 2.4
    course = (y // 256) % 2
    along = (x + course * 256 + wobble) % 512
    up = (y + wobble) % 256
    tone = rng.uniform(-9, 9, (4, 2))[(y // 256) % 4, ((x + course * 256) // 512) % 2]
    colour += tone[..., None]
    for d, span in ((up, 256), (along, 512)):
        joint = np.minimum(d, span - d)
        colour = mix(colour, (58, 51, 44), 0.85 * np.exp(-(joint / 2.6) ** 2))
        colour += (20 * np.exp(-((d - 6) / 3.0) ** 2) - 14 * np.exp(-((span - d - 7) / 4.0) ** 2))[..., None]
    save(colour, "wall.jpg", 74)


print(f"Writing textures to {OUT}")
marble()
wall()
