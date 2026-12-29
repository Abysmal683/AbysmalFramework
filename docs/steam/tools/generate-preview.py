#!/usr/bin/env python3
"""Generate the Abysmal Framework Steam Workshop artwork (Pillow, deterministic).

Preview (512x512 PNG):
  Motif (S7 owner brief): standardised frames and reusable modules (a 3x3 grid of
  identical rounded cards: one border style, one radius, one spacing) plus a
  minimalist brand owl simplified by hand from the essential silhouette of
  docs/steam/raw/buho_sin_fondo.png (ear tufts, big round eyes, small beak).
  The reference artwork is never embedded or copied pixel data; only its outline
  language and violet/gold palette are reduced to low geometric complexity.
  No text is drawn: a title would be illegible at the ~128 px Steam thumbnail.

Mod icon (32x32 PNG):
  The owl head emblem only (no card grid, which would be too fine at 32 px): a
  dark rounded-square tile with the violet rim, large gold eyes and small gold
  beak, supersampled before the 32 px downscale to stay readable at 16-32 px.

Palette comes from the framework tokens (Source/UI/Layout/UiColors.cs):
Card, BorderDefault/SectionSeparator (blended border), PrimaryState (gold
accent), ExtraDark, plus a light tint of the owner owl's violet for the
emblem rim.

Outputs (byte-identical pairs):
  About/Preview.png + docs/steam/final/Preview.png (512x512)
  About/ModIcon.png + docs/steam/final/ModIcon.png (32x32)

Usage: python docs/steam/tools/generate-preview.py
Requires Pillow (PIL).
"""

from __future__ import annotations

import hashlib
import shutil
from pathlib import Path

from PIL import Image, ImageDraw, ImageFilter
from PIL.PngImagePlugin import PngInfo

SIZE = 512
SS = 4  # supersampling factor for smooth vector shapes

ICON_SIZE = 32
ICON_DESIGN = 64  # design units; 2 design units = 1 px at 32x32
ICON_SS = 16  # supersample factor -> 1024 px master before 32 px downscale

# --- Palette (UiColors tokens, 8-bit) -------------------------------------
# bg gradient: abyssal near-black abyss -> deep slate
BG_TOP = (5, 7, 12)
BG_BOTTOM = (14, 18, 28)
BG_GLOW = (38, 46, 68)

CARD_FILL = (36, 38, 46)          # UiColors.Card (0.14, 0.15, 0.18)
CARD_BORDER = (142, 150, 164)     # between BorderDefault and SectionSeparator
ACCENT_GOLD = (242, 204, 77)      # UiColors.PrimaryState (0.95, 0.80, 0.30)
ACCENT_GOLD_DEEP = (208, 164, 50) # PrimaryState shaded, for the beak
OWL_FILL = (17, 20, 29)           # abyssal body fill
OWL_RIM = (160, 118, 216)         # owner owl violet, lightened for contrast
OWL_PUPIL = (13, 13, 18)          # UiColors.ExtraDark (0.05, 0.05, 0.07)

# --- Geometry in 512 px design space --------------------------------------
GRID_MARGIN = 37
GRID_CELL = 132
GRID_GAP = 21
GRID_RADIUS = 24
GRID_BORDER = 6

OWL_CX = 256
HEAD_BOX = (138, 156, 374, 368)  # 236 x 212 rounded head
HEAD_RADIUS = 74
RIM_WIDTH = 7
EYE_R = 38
EYE_PUPIL_R = 17
EYE_Y = 254
EYE_DX = 54
BEAK = [(234, 280), (278, 280), (256, 330)]
TUFTS = [
    [(150, 206), (108, 78), (214, 156)],
    [(362, 206), (404, 78), (298, 156)],
]

# --- Mod icon geometry in 64-unit design space (2 units = 1 px) -----------
ICON_TILE = (5, 13, 59, 59)  # rounded-square tile, radius 14 below
ICON_TILE_RADIUS = 14
ICON_RIM_WIDTH = 4
ICON_OWL_CX = 32
ICON_EYE_Y = 34
ICON_EYE_R = 10.5
ICON_PUPIL_R = 4.5
ICON_EYE_DX = 12
ICON_BEAK = [(26, 42), (38, 42), (32, 52)]
ICON_TUFTS = [
    [(10, 23), (5, 4), (25, 14)],
    [(54, 23), (59, 4), (39, 14)],
]


def s(v: float) -> float:
    return v * SS


def ic(v: float) -> float:
    return v * ICON_SS


def background() -> Image.Image:
    """Abyssal gradient plus a soft radial lift behind the emblem (512 px)."""
    base = Image.new("RGB", (SIZE, SIZE), BG_TOP)
    d = ImageDraw.Draw(base)
    for y in range(SIZE):
        t = y / (SIZE - 1)
        row = tuple(round(BG_TOP[i] + (BG_BOTTOM[i] - BG_TOP[i]) * t) for i in range(3))
        d.line([(0, y), (SIZE, y)], fill=row)

    # radial glow built at low resolution (smooth, cheap) then upscaled
    n = 128
    mask = Image.new("L", (n, n), 0)
    mpx = mask.load()
    cx, cy = OWL_CX * n / SIZE, 262 * n / SIZE
    radius = 132 * n / SIZE
    for y in range(n):
        for x in range(n):
            dist = ((x - cx) ** 2 + (y - cy) ** 2) ** 0.5
            if dist < radius:
                f = 1 - dist / radius
                mpx[x, y] = round(255 * f * f * 0.6)
    mask = mask.resize((SIZE, SIZE), Image.BICUBIC)
    glow = Image.new("RGB", (SIZE, SIZE), BG_GLOW)
    return Image.composite(glow, base, mask)


def draw_grid(img: Image.Image) -> None:
    """Identical modular frames: one border style, one radius, one spacing."""
    d = ImageDraw.Draw(img)
    for row in range(3):
        for col in range(3):
            x0 = GRID_MARGIN + col * (GRID_CELL + GRID_GAP)
            y0 = GRID_MARGIN + row * (GRID_CELL + GRID_GAP)
            d.rounded_rectangle(
                (s(x0), s(y0), s(x0 + GRID_CELL), s(y0 + GRID_CELL)),
                radius=s(GRID_RADIUS),
                fill=CARD_FILL,
                outline=CARD_BORDER,
                width=max(1, round(s(GRID_BORDER))),
            )


def draw_outlined_polygon(d: ImageDraw.ImageDraw, points, rim_w: int, scale=s) -> None:
    pts = [(scale(x), scale(y)) for x, y in points]
    d.polygon(pts, fill=OWL_FILL)
    d.line(pts + [pts[0]], fill=OWL_RIM, width=rim_w, joint="curve")
    # round the tips/vertices so the stroke has no hard miter artefacts
    r = rim_w / 2
    for px, py in pts:
        d.ellipse((px - r, py - r, px + r, py + r), fill=OWL_RIM)


def draw_owl(img: Image.Image) -> None:
    # soft shadow separating the emblem from the module grid behind it
    shadow = Image.new("RGBA", img.size, (0, 0, 0, 0))
    sd = ImageDraw.Draw(shadow)
    sd.ellipse((s(92), s(70), s(420), s(410)), fill=(4, 6, 10, 225))
    shadow = shadow.filter(ImageFilter.GaussianBlur(radius=s(22)))
    img.alpha_composite(shadow)

    d = ImageDraw.Draw(img)
    rim_w = max(1, round(s(RIM_WIDTH)))

    # ear tufts behind the head, traced as simple triangles
    for poly in TUFTS:
        draw_outlined_polygon(d, poly, rim_w)

    # head: rounded square sharing the frame radius language
    d.rounded_rectangle(
        (s(HEAD_BOX[0]), s(HEAD_BOX[1]), s(HEAD_BOX[2]), s(HEAD_BOX[3])),
        radius=s(HEAD_RADIUS),
        fill=OWL_FILL,
        outline=OWL_RIM,
        width=rim_w,
    )

    # large eyes carrying the single gold accent
    for sx in (-1, 1):
        ex = OWL_CX + sx * EYE_DX
        d.ellipse(
            (s(ex - EYE_R), s(EYE_Y - EYE_R), s(ex + EYE_R), s(EYE_Y + EYE_R)),
            fill=ACCENT_GOLD,
        )
        d.ellipse(
            (s(ex - EYE_PUPIL_R), s(EYE_Y - EYE_PUPIL_R), s(ex + EYE_PUPIL_R), s(EYE_Y + EYE_PUPIL_R)),
            fill=OWL_PUPIL,
        )

    # small beak
    d.polygon([(s(x), s(y)) for x, y in BEAK], fill=ACCENT_GOLD_DEEP)


def render() -> Image.Image:
    base = background()
    big = base.resize((SIZE * SS, SIZE * SS), Image.BICUBIC).convert("RGBA")
    draw_grid(big)
    draw_owl(big)
    return big.resize((SIZE, SIZE), Image.LANCZOS).convert("RGB")


def render_icon() -> Image.Image:
    """32x32 mod list icon: the owl emblem only, bold for 16-32 px."""
    big = Image.new("RGBA", (ICON_DESIGN * ICON_SS, ICON_DESIGN * ICON_SS), BG_TOP + (255,))
    d = ImageDraw.Draw(big)
    rim_w = round(ICON_RIM_WIDTH * ICON_SS)

    # ear tufts behind the rounded tile, same swept silhouette as the preview
    for poly in ICON_TUFTS:
        draw_outlined_polygon(d, poly, rim_w, scale=ic)

    # dark rounded-square tile with the violet brand rim
    d.rounded_rectangle(
        (ic(ICON_TILE[0]), ic(ICON_TILE[1]), ic(ICON_TILE[2]), ic(ICON_TILE[3])),
        radius=ic(ICON_TILE_RADIUS),
        fill=OWL_FILL,
        outline=OWL_RIM,
        width=rim_w,
    )

    # large gold eyes carrying the accent
    for sx in (-1, 1):
        ex = ICON_OWL_CX + sx * ICON_EYE_DX
        d.ellipse(
            (ic(ex - ICON_EYE_R), ic(ICON_EYE_Y - ICON_EYE_R),
             ic(ex + ICON_EYE_R), ic(ICON_EYE_Y + ICON_EYE_R)),
            fill=ACCENT_GOLD,
        )
        d.ellipse(
            (ic(ex - ICON_PUPIL_R), ic(ICON_EYE_Y - ICON_PUPIL_R),
             ic(ex + ICON_PUPIL_R), ic(ICON_EYE_Y + ICON_PUPIL_R)),
            fill=OWL_PUPIL,
        )

    # small gold beak
    d.polygon([(ic(x), ic(y)) for x, y in ICON_BEAK], fill=ACCENT_GOLD_DEEP)

    return big.resize((ICON_SIZE, ICON_SIZE), Image.LANCZOS).convert("RGB")


def save_png(img: Image.Image, path: Path) -> None:
    # Explicit sRGB chunk (intent 0 = perceptual) so the PNG is tagged sRGB.
    # A generated ICC profile embeds a creation timestamp and would make the
    # output bytes differ on every run; the sRGB chunk is deterministic.
    pnginfo = PngInfo()
    pnginfo.add(b"sRGB", bytes([0]))
    img.save(path, format="PNG", optimize=True, pnginfo=pnginfo)


def emit_pair(img: Image.Image, about: Path, final: Path) -> None:
    save_png(img, about)
    shutil.copyfile(about, final)
    digest = hashlib.sha256(about.read_bytes()).hexdigest()
    other = hashlib.sha256(final.read_bytes()).hexdigest()
    print(f"wrote {about} ({about.stat().st_size} bytes, sha256 {digest})")
    print(f"wrote {final} ({final.stat().st_size} bytes, sha256 {other})")
    assert digest == other, "copies differ"
    with Image.open(about) as check:
        srgb = "srgb" in check.info
    print(f"size={img.size} mode={img.mode} sRGB_chunk={'yes' if srgb else 'no'}")


def main() -> None:
    root = Path(__file__).resolve().parents[3]
    about_dir = root / "About"
    final_dir = root / "docs" / "steam" / "final"

    preview = render()
    assert preview.size == (SIZE, SIZE) and preview.mode == "RGB"
    emit_pair(preview, about_dir / "Preview.png", final_dir / "Preview.png")

    icon = render_icon()
    assert icon.size == (ICON_SIZE, ICON_SIZE) and icon.mode == "RGB"
    emit_pair(icon, about_dir / "ModIcon.png", final_dir / "ModIcon.png")


if __name__ == "__main__":
    main()
