"""Procedural pixel-art generator for Breaking or Faking.

Everything is drawn at a low "native" resolution and then upscaled with
nearest-neighbour by SCALE, which gives the chunky Papers Please look.
"""
import os
import numpy as np
from PIL import Image, ImageDraw, ImageFont, ImageFilter

SCALE = 3
SEED = 7
OUT = "/home/claude/out/BreakingOrFaking_Art"
FONT_BOLD = "/usr/share/fonts/truetype/dejavu/DejaVuSans-Bold.ttf"
TRANSPARENT = (0, 0, 0, 0)
OPAQUE = 255

rng = np.random.default_rng(SEED)

# ---------------------------------------------------------------- palette
INK = (38, 32, 28)
OUTLINE = (24, 18, 16)

WOOD = [(22, 15, 12), (33, 23, 18), (45, 32, 24), (58, 41, 30),
        (71, 51, 37), (86, 62, 44)]
WOOD_SEAM = (16, 11, 9)

PAPER = (231, 221, 194)
PAPER_DARK = (214, 202, 171)
PAPER_LIGHT = (240, 232, 209)
PAPER_EDGE = (168, 152, 120)

LEDGER = (224, 216, 188)
LEDGER_DARK = (207, 198, 168)
LEDGER_MARGIN = (176, 84, 70)

AGED = (229, 211, 166)
AGED_DARK = (210, 189, 140)

LEATHER = (104, 42, 37)
LEATHER_DARK = (74, 28, 26)
LEATHER_LIGHT = (126, 56, 46)
GOLD = (198, 162, 88)
GOLD_DARK = (140, 108, 52)

PHOTO_WHITE = (238, 236, 228)
PHOTO_SHADE = (222, 219, 208)

BRASS = (176, 140, 70)
BRASS_DARK = (112, 84, 40)
BRASS_LIGHT = (222, 190, 112)
STEEL = (150, 156, 156)
STEEL_DARK = (88, 94, 96)
STEEL_LIGHT = (200, 206, 204)

GREEN_APPROVE = (72, 126, 70)
RED_DENY = (164, 58, 48)


# ---------------------------------------------------------------- helpers
def canvas(w, h, color=TRANSPARENT):
    return Image.new("RGBA", (w, h), color)


def save(img, rel, scale=SCALE):
    path = os.path.join(OUT, rel)
    os.makedirs(os.path.dirname(path), exist_ok=True)
    big = img.resize((img.width * scale, img.height * scale), Image.NEAREST)
    big.save(path)
    return big


def shade(c, amt):
    return tuple(max(0, min(255, v + amt)) for v in c[:3])


def speckle(img, box, base, dark, light, p_dark=0.07, p_light=0.04):
    """Fill box with base colour and sparse single-pixel dark/light flecks."""
    x0, y0, x1, y1 = box
    a = np.array(img)
    h, w = y1 - y0, x1 - x0
    n = rng.random((h, w))
    region = np.empty((h, w, 4), np.uint8)
    region[:] = (*base, OPAQUE)
    region[n < p_dark] = (*dark, OPAQUE)
    region[n > 1 - p_light] = (*light, OPAQUE)
    a[y0:y1, x0:x1] = region
    return Image.fromarray(a)


def add_outline(img, color):
    """1px outline around every opaque pixel."""
    a = np.array(img)
    alpha = a[..., 3] > 0
    grown = alpha.copy()
    for dy, dx in ((1, 0), (-1, 0), (0, 1), (0, -1)):
        grown |= np.roll(np.roll(alpha, dy, 0), dx, 1)
    ring = grown & ~alpha
    a[ring] = (*color, OPAQUE)
    return Image.fromarray(a)


BAYER4 = np.array([[0, 8, 2, 10], [12, 4, 14, 6],
                   [3, 11, 1, 9], [15, 7, 13, 5]]) / 16.0 - 0.5


def dither_to_palette(v, palette):
    """Map a 0..1 field onto a palette using ordered (Bayer) dithering."""
    h, w = v.shape
    bayer = np.tile(BAYER4, (h // 4 + 1, w // 4 + 1))[:h, :w]
    levels = len(palette) - 1
    idx = np.clip(np.round(v * levels + bayer * 0.9), 0, levels).astype(int)
    pal = np.array(palette, np.uint8)
    out = np.empty((h, w, 4), np.uint8)
    out[..., :3] = pal[idx]
    out[..., 3] = OPAQUE
    return out


def blotch_field(w, h, cell):
    """Low-frequency noise in 0..1 (bilinear-upscaled random grid)."""
    small = Image.fromarray(
        (rng.random((h // cell + 2, w // cell + 2)) * 255).astype(np.uint8))
    big = small.resize(((w // cell + 2) * cell, (h // cell + 2) * cell),
                       Image.BILINEAR)
    return np.array(big)[:h, :w] / 255.0


# ---------------------------------------------------------------- desk
def make_desk():
    w, h = 640, 360
    plank_h = 45
    y, x = np.mgrid[0:h, 0:w].astype(float)
    v = np.zeros((h, w))
    for p in range(h // plank_h + 1):
        top = p * plank_h
        sl = slice(top, min(h, top + plank_h))
        ph1, ph2 = rng.random(2) * 10
        yl = y[sl] - top
        freq = rng.uniform(0.35, 0.6)
        warp = (blotch_field(w, plank_h, 30)[: yl.shape[0]] - 0.5) * 14
        grain = np.sin((yl + 5 * np.sin(x[sl] / rng.uniform(70, 140) + ph1)
                        + 2 * np.sin(x[sl] / 23 + ph2) + warp) * freq)
        grain = np.sign(grain) * np.abs(grain) ** 3
        streak = blotch_field(w, plank_h, 18)[: yl.shape[0]]
        tone = 0.66 + rng.uniform(-0.07, 0.07)
        v[sl] = tone + grain * 0.10 + (streak - 0.5) * 0.22
        # knots
        for _ in range(rng.integers(0, 2)):
            cx, cy = rng.uniform(20, w - 20), top + rng.uniform(10, plank_h - 10)
            d = np.sqrt(((x[sl] - cx) / 2.6) ** 2 + (y[sl] - cy) ** 2)
            knot = d < 7
            v[sl][knot] = tone - 0.07 + 0.07 * np.sin(d[knot] * 1.7)
    # lamp pool + vignette
    cx, cy = w * 0.5, h * 0.42
    r = np.sqrt(((x - cx) / w) ** 2 + ((y - cy) / h) ** 2)
    v = v * (1.12 - r * 0.85)
    out = dither_to_palette(np.clip(v, 0, 1), WOOD)
    # plank seams and butt joints
    for p in range(1, h // plank_h + 1):
        sy = p * plank_h
        if sy < h:
            out[sy, :, :3] = WOOD_SEAM
            if sy + 1 < h:
                out[sy + 1, :, :3] = np.clip(
                    out[sy + 1, :, :3].astype(int) + 8, 0, 255)
    for p in range(h // plank_h + 1):
        top = p * plank_h
        jx = int(rng.uniform(80, w - 80))
        out[top + 1: min(h, top + plank_h), jx, :3] = WOOD_SEAM
    img = Image.fromarray(out)
    save(img, "Desk/desk_background.png")
    return img


# ---------------------------------------------------------------- paper
def make_paper(rel, size, border, base, dark, light, edge,
               margin_line=None, rules=False):
    w, h = size
    img = speckle(canvas(w, h), (0, 0, w, h), base, dark, light)
    d = ImageDraw.Draw(img)
    # soft edge: one row of darker tone inside the outline
    d.rectangle((1, 1, w - 2, h - 2), outline=dark)
    d.rectangle((0, 0, w - 1, h - 1), outline=edge)
    # bottom/right a touch heavier, like a page lying on a desk
    d.line((1, h - 2, w - 2, h - 2), fill=shade(dark, -14))
    d.line((w - 2, 1, w - 2, h - 2), fill=shade(dark, -8))
    if margin_line is not None:
        mx = border - 2
        d.line((mx, 1, mx, h - 2), fill=margin_line)
    if rules:
        for ry in (3, 5):
            d.line((3, ry, w - 4, ry), fill=INK)
        d.line((3, h - 5, w - 4, h - 5), fill=INK)
    save(img, rel)
    return img


def make_book_page():
    w, h, b = 40, 40, 8
    img = canvas(w, h)
    d = ImageDraw.Draw(img)
    d.rectangle((0, 0, w - 1, h - 1), fill=LEATHER_DARK)
    d.rectangle((1, 1, w - 2, h - 2), fill=LEATHER)
    img = speckle(img, (3, 3, w - 3, h - 3), AGED, AGED_DARK,
                  shade(AGED, 8), p_dark=0.1)
    d = ImageDraw.Draw(img)
    d.rectangle((3, 3, w - 4, h - 4), outline=AGED_DARK)
    d.rectangle((2, 2, w - 3, h - 3), outline=OUTLINE)
    save(img, "Paper/infobook_page_9slice.png")
    return img


# ---------------------------------------------------------------- info book
def make_book_cover():
    w, h = 74, 100
    img = speckle(canvas(w, h), (0, 0, w, h), LEATHER, LEATHER_DARK,
                  LEATHER_LIGHT, p_dark=0.14, p_light=0.05)
    d = ImageDraw.Draw(img)
    spine = 8
    a = np.array(img)
    a[:, :spine, :3] = (a[:, :spine, :3] * 0.72).astype(np.uint8)
    img = Image.fromarray(a)
    d = ImageDraw.Draw(img)
    d.line((spine, 1, spine, h - 2), fill=OUTLINE)
    for sy in range(4, h - 3, 4):
        d.point((spine + 2, sy), fill=GOLD_DARK)
    for by in (14, h - 15):
        d.line((1, by, spine - 1, by), fill=GOLD_DARK)
        d.line((1, by + 2, spine - 1, by + 2), fill=GOLD_DARK)
    bx0, by0, bx1, by1 = spine + 5, 5, w - 6, h - 6
    d.rectangle((bx0, by0, bx1, by1), outline=GOLD)
    d.rectangle((bx0 + 2, by0 + 2, bx1 - 2, by1 - 2), outline=GOLD_DARK)
    for cx, cy in ((bx0, by0), (bx1, by0), (bx0, by1), (bx1, by1)):
        d.polygon([(cx, cy - 2), (cx + 2, cy), (cx, cy + 2), (cx - 2, cy)],
                  fill=GOLD)
    mid = (bx0 + bx1) // 2
    for oy in (17, 73):
        d.line((mid - 14, oy, mid + 14, oy), fill=GOLD_DARK)
        d.polygon([(mid, oy - 3), (mid + 3, oy), (mid, oy + 3), (mid - 3, oy)],
                  fill=GOLD)
    d.rectangle((0, 0, w - 1, h - 1), outline=OUTLINE)
    # page edges peeking out on the right
    d.line((w - 2, 3, w - 2, h - 4), fill=AGED_DARK)
    save(img, "Desk/infobook_cover.png")
    return img


# ---------------------------------------------------------------- buttons
def make_button(rel, face, pressed=False):
    w, h = 24, 16
    depth = 1 if pressed else 3
    top = 2 if pressed else 0
    img = canvas(w, h)
    d = ImageDraw.Draw(img)
    light, dark = shade(face, 28), shade(face, -46)
    d.rounded_rectangle((0, top, w - 1, h - 1), radius=2, fill=OUTLINE)
    d.rectangle((1, top + 1, w - 2, h - 2), fill=dark)
    d.rectangle((1, top + 1, w - 2, h - 2 - depth), fill=face)
    d.line((2, top + 1, w - 3, top + 1), fill=light)
    d.line((1, top + 2, 1, h - 2 - depth), fill=shade(face, 14))
    d.line((w - 2, top + 2, w - 2, h - 2 - depth), fill=shade(face, -16))
    save(img, rel)
    return img


def make_plate():
    w, h = 24, 16
    img = canvas(w, h)
    d = ImageDraw.Draw(img)
    d.rounded_rectangle((0, 0, w - 1, h - 1), radius=1, fill=OUTLINE)
    d.rectangle((1, 1, w - 2, h - 2), fill=(52, 46, 40))
    d.line((1, 1, w - 2, 1), fill=(78, 70, 60))
    d.line((1, h - 2, w - 2, h - 2), fill=(34, 30, 26))
    for rx, ry in ((2, 2), (w - 4, 2), (2, h - 4), (w - 4, h - 4)):
        d.rectangle((rx, ry, rx + 1, ry + 1), fill=BRASS)
        d.point((rx, ry), fill=BRASS_LIGHT)
        d.point((rx + 1, ry + 1), fill=BRASS_DARK)
    save(img, "UI/hud_plate_9slice.png")
    return img


# ---------------------------------------------------------------- stamps
def make_stamp(rel, text, color):
    font = ImageFont.truetype(FONT_BOLD, 13)
    bx0, by0, bx1, by1 = font.getbbox(text)
    tw, th = bx1 - bx0 + 2, by1 - by0 + 2
    txt = Image.new("1", (tw, th), 0)
    tdraw = ImageDraw.Draw(txt)
    tdraw.fontmode = "1"
    tdraw.text((1 - bx0, 1 - by0), text, font=font, fill=1)
    pad_x, pad_y = 7, 5
    w, h = tw + pad_x * 2, th + pad_y * 2
    mask = Image.new("1", (w, h), 0)
    md = ImageDraw.Draw(mask)
    md.rectangle((0, 0, w - 1, h - 1), outline=1, width=2)
    md.rectangle((3, 3, w - 4, h - 4), outline=1)
    mask.paste(txt, (pad_x, pad_y))
    m = np.array(mask, bool)
    # uneven ink: blotchy gaps plus single-pixel misses
    gaps = (blotch_field(w, h, 4) > 0.86) | (rng.random((h, w)) < 0.04)
    m &= ~gaps
    a = np.zeros((h, w, 4), np.uint8)
    a[m] = (*color, 235)
    img = Image.fromarray(a)
    save(img, rel)
    return img


# ---------------------------------------------------------------- icons
def make_magnifier():
    s = 24
    img = canvas(s, s)
    d = ImageDraw.Draw(img)
    d.line((13, 13, 21, 21), fill=(92, 58, 34), width=4)
    d.line((14, 13, 21, 20), fill=(128, 84, 48))
    d.ellipse((1, 1, 17, 17), fill=BRASS_DARK)
    d.ellipse((3, 3, 15, 15), fill=(150, 184, 186, 200))
    d.arc((1, 1, 17, 17), 180, 270, fill=BRASS_LIGHT)
    d.arc((1, 1, 17, 17), 0, 90, fill=BRASS)
    d.point([(6, 6), (7, 5), (5, 7)], fill=(230, 240, 236))
    img = add_outline(img, OUTLINE)
    save(img, "Icons/icon_magnifier.png")
    return img


def cloud_shape(d, ox, oy, fill):
    d.ellipse((ox + 0, oy + 5, ox + 8, oy + 12), fill=fill)
    d.ellipse((ox + 4, oy + 1, ox + 13, oy + 11), fill=fill)
    d.ellipse((ox + 10, oy + 4, ox + 18, oy + 12), fill=fill)
    d.rectangle((ox + 3, oy + 8, ox + 15, oy + 12), fill=fill)


def sun_shape(d, cx, cy, r):
    sun, sun_dark = (246, 188, 62), (214, 126, 40)
    for ang in range(0, 360, 45):
        t = np.radians(ang)
        d.line((cx + np.cos(t) * (r + 2), cy + np.sin(t) * (r + 2),
                cx + np.cos(t) * (r + 4), cy + np.sin(t) * (r + 4)),
               fill=sun_dark)
    d.ellipse((cx - r, cy - r, cx + r, cy + r), fill=sun_dark)
    d.ellipse((cx - r + 1, cy - r + 1, cx + r - 1, cy + r - 1), fill=sun)
    d.point((cx - 2, cy - 2), fill=(255, 232, 150))


def make_weather():
    s = 24
    cloud_light, cloud_dark = (214, 212, 204), (120, 122, 126)
    icons = {}

    img = canvas(s, s)
    sun_shape(ImageDraw.Draw(img), 12, 12, 5)
    icons["sunny"] = add_outline(img, OUTLINE)

    img = canvas(s, s)
    d = ImageDraw.Draw(img)
    sun_shape(d, 9, 8, 4)
    cloud_shape(d, 5, 9, cloud_light)
    icons["partly_cloudy"] = add_outline(img, OUTLINE)

    img = canvas(s, s)
    d = ImageDraw.Draw(img)
    cloud_shape(d, 6, 3, shade(cloud_light, -40))
    cloud_shape(d, 2, 8, cloud_light)
    icons["cloudy"] = add_outline(img, OUTLINE)

    img = canvas(s, s)
    d = ImageDraw.Draw(img)
    cloud_shape(d, 3, 2, shade(cloud_light, -30))
    for rx in (6, 11, 16):
        d.line((rx, 17, rx - 2, 21), fill=(92, 140, 196))
    icons["rain"] = add_outline(img, OUTLINE)

    img = canvas(s, s)
    d = ImageDraw.Draw(img)
    cloud_shape(d, 3, 2, cloud_dark)
    d.polygon([(12, 13), (8, 19), (11, 19), (9, 23), (15, 16), (12, 16),
               (14, 13)], fill=(250, 214, 70))
    icons["storm"] = add_outline(img, OUTLINE)

    img = canvas(s, s)
    d = ImageDraw.Draw(img)
    cloud_shape(d, 3, 2, cloud_light)
    for fx, fy in ((6, 18), (12, 20), (17, 17)):
        d.point([(fx, fy), (fx - 1, fy), (fx + 1, fy), (fx, fy - 1),
                 (fx, fy + 1)], fill=(244, 248, 250))
    icons["snow"] = add_outline(img, OUTLINE)

    img = canvas(s, s)
    d = ImageDraw.Draw(img)
    for i, fy in enumerate((6, 10, 14, 18)):
        off = 2 if i % 2 else 0
        d.rectangle((3 + off, fy, 20 - (2 - off), fy + 1), fill=cloud_light)
    icons["fog"] = add_outline(img, OUTLINE)

    for name, im in icons.items():
        save(im, f"Weather/weather_{name}.png")
    return icons


def make_timer():
    s, c = 40, 19.5
    r_out, r_in = 19, 16
    back = canvas(s, s)
    d = ImageDraw.Draw(back)
    d.ellipse((0, 0, s - 1, s - 1), fill=OUTLINE)
    d.ellipse((2, 2, s - 3, s - 3), fill=(46, 40, 34))
    save(back, "Icons/timer_back.png")

    fill = canvas(s, s)
    ImageDraw.Draw(fill).ellipse((c - r_in, c - r_in, c + r_in, c + r_in),
                                 fill=(255, 255, 255))
    save(fill, "Icons/timer_fill_white.png")

    rim = canvas(s, s)
    d = ImageDraw.Draw(rim)
    d.ellipse((0, 0, s - 1, s - 1), fill=OUTLINE)
    d.ellipse((1, 1, s - 2, s - 2), fill=BRASS)
    d.arc((1, 1, s - 2, s - 2), 180, 290, fill=BRASS_LIGHT)
    d.arc((1, 1, s - 2, s - 2), 0, 110, fill=BRASS_DARK)
    d.ellipse((c - r_in, c - r_in, c + r_in, c + r_in), fill=OUTLINE)
    d.ellipse((c - r_in + 1, c - r_in + 1, c + r_in - 1, c + r_in - 1),
              fill=TRANSPARENT)
    for hour in range(12):
        t = np.radians(hour * 30)
        tick_len = 3 if hour % 3 == 0 else 1
        d.line((c + np.sin(t) * (r_in - 1), c - np.cos(t) * (r_in - 1),
                c + np.sin(t) * (r_in - 1 - tick_len),
                c - np.cos(t) * (r_in - 1 - tick_len)), fill=OUTLINE)
    d.rectangle((c - 1, c - 1, c + 1, c + 1), fill=OUTLINE)
    d.point((c, c), fill=BRASS)
    save(rim, "Icons/timer_rim_overlay.png")
    return back, fill, rim


# ---------------------------------------------------------------- decals
def make_highlighter():
    w, h = 32, 10
    a = np.zeros((h, w, 4), np.uint8)
    a[1:h - 1, 1:w - 1] = (255, 255, 255, OPAQUE)
    edge_rows = (1, h - 2)
    for ry in edge_rows:
        drop = rng.random(w) < 0.35
        a[ry, drop, 3] = 0
    for ry in range(1, h - 1):
        a[ry, : rng.integers(1, 4), 3] = 0
        a[ry, w - rng.integers(1, 4):, 3] = 0
    img = Image.fromarray(a)
    save(img, "UI/highlighter_9slice_white.png")
    return img


def make_coffee_ring():
    s = 40
    y, x = np.mgrid[0:s, 0:s]
    r = np.sqrt((x - 19.5) ** 2 + (y - 19.5) ** 2)
    a = np.zeros((s, s, 4), np.uint8)
    blot = blotch_field(s, s, 5)
    ring = (r > 14) & (r < 18) & (blot > 0.25)
    rim = (r >= 16.5) & (r < 18) & (blot > 0.25)
    a[ring] = (96, 58, 30, 90)
    a[rim] = (78, 44, 22, 150)
    for _ in range(4):
        dx, dy = rng.integers(2, s - 2, 2)
        if abs(np.hypot(dx - 19.5, dy - 19.5) - 20) < 6:
            a[dy:dy + 2, dx:dx + 2] = (78, 44, 22, 140)
    img = Image.fromarray(a)
    save(img, "Decals/decal_coffee_ring.png")
    return img


def make_paperclip():
    w, h = 11, 28
    img = canvas(w, h)
    d = ImageDraw.Draw(img)
    d.rounded_rectangle((0, 0, w - 1, h - 1), radius=5, outline=STEEL_DARK)
    d.rounded_rectangle((1, 1, w - 2, h - 2), radius=4, outline=STEEL)
    d.rounded_rectangle((3, 5, w - 4, h - 4), radius=3, outline=STEEL)
    d.rectangle((3, 5, w - 4, 10), fill=TRANSPARENT)
    d.line((3, 5, 3, h - 6), fill=STEEL)
    d.point([(2, 3), (2, 4)], fill=STEEL_LIGHT)
    save(img, "Decals/decal_paperclip.png")
    return img


def make_pencil():
    w, h = 60, 7
    img = canvas(w, h)
    d = ImageDraw.Draw(img)
    body0, body1 = 8, 50
    d.rectangle((0, 1, 5, 5), fill=(214, 128, 128))
    d.rectangle((5, 1, body0, 5), fill=STEEL)
    d.line((6, 1, 6, 5), fill=STEEL_DARK)
    d.rectangle((body0, 1, body1, 5), fill=(222, 172, 52))
    d.line((body0, 2, body1, 2), fill=(240, 202, 92))
    d.line((body0, 4, body1, 4), fill=(186, 134, 36))
    d.polygon([(body1, 1), (w - 4, 3), (body1, 5)], fill=(214, 174, 128))
    d.polygon([(w - 6, 2), (w - 2, 3), (w - 6, 4)], fill=(52, 50, 50))
    img = add_outline(img, OUTLINE)
    save(img, "Decals/decal_pencil.png")
    return img


# ---------------------------------------------------------------- main
def main():
    art = {}
    art["desk"] = make_desk()
    art["paper"] = make_paper("Paper/paper_document_9slice.png", (32, 32), 4,
                              PAPER, PAPER_DARK, PAPER_LIGHT, PAPER_EDGE)
    art["article"] = make_paper("Paper/paper_article_9slice.png", (32, 32), 8,
                                PAPER, PAPER_DARK, PAPER_LIGHT, PAPER_EDGE,
                                rules=True)
    art["ledger"] = make_paper("Paper/paper_rulebook_9slice.png", (32, 32), 8,
                               LEDGER, LEDGER_DARK, shade(LEDGER, 8),
                               PAPER_EDGE, margin_line=LEDGER_MARGIN)
    art["photo"] = make_paper("Paper/photo_frame_9slice.png", (24, 24), 4,
                              PHOTO_WHITE, PHOTO_SHADE, (246, 245, 240),
                              (150, 148, 140))
    art["row"] = make_paper("Paper/result_row_9slice_white.png", (24, 12), 4,
                            (255, 255, 255), (238, 238, 238),
                            (255, 255, 255), (170, 170, 170))
    art["page"] = make_book_page()
    art["cover"] = make_book_cover()
    btn = {
        "approve": GREEN_APPROVE, "deny": RED_DENY,
        "endday": (66, 104, 150), "dark": (44, 64, 68),
        "disabled": (128, 124, 116),
    }
    for name, col in btn.items():
        art[f"btn_{name}"] = make_button(f"Buttons/button_{name}.png", col)
        make_button(f"Buttons/button_{name}_pressed.png", col, pressed=True)
    art["plate"] = make_plate()
    art["stamp_ok"] = make_stamp("Stamps/stamp_approved.png", "APPROVED",
                                 (40, 116, 56))
    art["stamp_no"] = make_stamp("Stamps/stamp_spiked.png", "SPIKED",
                                 (178, 36, 30))
    make_stamp("Stamps/stamp_approved_white.png", "APPROVED", (255, 255, 255))
    make_stamp("Stamps/stamp_spiked_white.png", "SPIKED", (255, 255, 255))
    art["magnifier"] = make_magnifier()
    art["weather"] = make_weather()
    art["timer"] = make_timer()
    art["highlight"] = make_highlighter()
    art["coffee"] = make_coffee_ring()
    art["clip"] = make_paperclip()
    art["pencil"] = make_pencil()
    return art


if __name__ == "__main__":
    main()
    print("done")
