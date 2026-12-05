"""Compose the generated sprites into a 1920x1080 mockup of the Desk scene."""
import sys
from PIL import Image, ImageDraw, ImageFont
A = "/home/claude/out/BreakingOrFaking_Art/"
SCALE = 3
SANS = "/usr/share/fonts/truetype/dejavu/DejaVuSans.ttf"
BOLD = "/usr/share/fonts/truetype/dejavu/DejaVuSans-Bold.ttf"
INK = (38, 32, 28)
CREAM = (232, 222, 196)

def load(p): return Image.open(A + p).convert("RGBA")

def nine(img, b, w, h):
    """Nine-slice: corners kept, edges and centre tiled (Unity 'Tiled')."""
    out = Image.new("RGBA", (w, h))
    W, H = img.size
    cols = [(0, b, 0, b), (b, W - b, b, w - b), (W - b, W, w - b, w)]
    rows = [(0, b, 0, b), (b, H - b, b, h - b), (H - b, H, h - b, h)]
    for sx0, sx1, dx0, dx1 in cols:
        for sy0, sy1, dy0, dy1 in rows:
            piece = img.crop((sx0, sy0, sx1, sy1))
            for ty in range(dy0, dy1, piece.height):
                for tx in range(dx0, dx1, piece.width):
                    cw, ch = min(piece.width, dx1 - tx), min(piece.height, dy1 - ty)
                    out.paste(piece.crop((0, 0, cw, ch)), (tx, ty))
    return out

def shadow(base, box, off=8, alpha=110):
    x0, y0, x1, y1 = box
    sh = Image.new("RGBA", base.size)
    ImageDraw.Draw(sh).rectangle((x0 + off, y0 + off, x1 + off, y1 + off), fill=(0, 0, 0, alpha))
    base.alpha_composite(sh)

def text(d, xy, s, size, fill, bold=False, anchor="la"):
    d.text(xy, s, font=ImageFont.truetype(BOLD if bold else SANS, size), fill=fill, anchor=anchor)

img = load("Desk/desk_background.png")
d = ImageDraw.Draw(img)

# HUD
plate = nine(load("UI/hud_plate_9slice.png"), 5 * SCALE, 440, 150)
img.alpha_composite(plate, (24, 20))
text(d, (54, 42), "Day 1    Score: 0", 40, CREAM)
text(d, (54, 108), "News: 4", 36, CREAM)

# weather + timer
img.alpha_composite(load("Weather/weather_sunny.png"), (1450, 18))
text(d, (1540, 30), "Sunny", 44, CREAM)
text(d, (1540, 84), "25C", 32, CREAM)
tb, tf, tr = load("Icons/timer_back.png"), load("Icons/timer_fill_white.png"), load("Icons/timer_rim_overlay.png")
tx, ty = 1770, 18
img.alpha_composite(tb, (tx, ty))
fill = Image.new("RGBA", tf.size, (0, 0, 0, 0))
green = Image.new("RGBA", tf.size, (110, 160, 80, 255))
mask = Image.new("L", tf.size, 0)
ImageDraw.Draw(mask).pieslice((0, 0, tf.width, tf.height), -90 + 40, 270, fill=255)
fill.paste(green, (0, 0), Image.composite(tf.split()[3], Image.new("L", tf.size, 0), mask))
img.alpha_composite(fill, (tx, ty))
img.alpha_composite(tr, (tx, ty))

# decals
img.alpha_composite(load("Decals/decal_coffee_ring.png"), (1180, 860))
img.alpha_composite(load("Decals/decal_pencil.png").rotate(-14, expand=True, resample=Image.NEAREST), (120, 860))

# info book
cover = load("Desk/infobook_cover.png")
shadow(img, (199, 431, 199 + cover.width, 431 + cover.height))
img.alpha_composite(cover, (199, 431))
text(d, (199 + cover.width // 2 + 10, 560), "Daily", 34, (226, 196, 132), True, "mm")
text(d, (199 + cover.width // 2 + 10, 604), "Facts", 34, (226, 196, 132), True, "mm")
text(d, (199 + cover.width // 2 + 10, 700), "Click to open", 20, (226, 196, 132), anchor="mm")

# document
dx, dy, dw, dh = 563, 138, 700, 700
shadow(img, (dx, dy, dx + dw, dy + dh))
img.alpha_composite(nine(load("Paper/paper_article_9slice.png"), 8 * SCALE, dw, dh), (dx, dy))
d = ImageDraw.Draw(img)
text(d, (dx + 40, dy + 50), "Harbor Shuttle Adds", 40, INK, True)
text(d, (dx + 40, dy + 98), "Evening Departures", 40, INK, True)
text(d, (dx + 40, dy + 160), "10/31/2026", 26, INK)
text(d, (dx + 40, dy + 215), "New timetable", 32, INK, True)
for i, line in enumerate(["From November 2, the Harbor shuttle will run 18",
                          "evening departures instead of 12, a 50 percent",
                          "increase."]):
    text(d, (dx + 40, dy + 270 + i * 32), line, 24, INK)
# highlighter over a sentence (tinted yellow)
hl = nine(load("UI/highlighter_9slice_white.png"), 4 * SCALE, 560, 34)
r, g, b, a = hl.split()
hl = Image.merge("RGBA", (r.point(lambda v: 250), g.point(lambda v: 214), b.point(lambda v: 70), a.point(lambda v: v * 0.45)))
img.alpha_composite(hl, (dx + 34, dy + 300))
d = ImageDraw.Draw(img)
bw, bh = 190, 54
img.alpha_composite(nine(load("Buttons/button_disabled.png"), 5 * SCALE, bw, bh), (dx + 40, dy + dh - 90))
img.alpha_composite(nine(load("Buttons/button_dark.png"), 5 * SCALE, bw, bh), (dx + dw - 40 - bw, dy + dh - 90))
d = ImageDraw.Draw(img)
text(d, (dx + 40 + bw // 2, dy + dh - 68), "Previous", 22, (230, 228, 220), anchor="mm")
text(d, (dx + dw // 2, dy + dh - 68), "Page 1 / 2", 22, INK, anchor="mm")
text(d, (dx + dw - 40 - bw // 2, dy + dh - 68), "Next", 22, (230, 228, 220), anchor="mm")
stamp = load("Stamps/stamp_approved.png").rotate(-9, expand=True, resample=Image.NEAREST)
img.alpha_composite(stamp, (dx + 330, dy + 430))

# evidence photo
ex, ey, ew, eh = 231, 560, 360, 430
photo = nine(load("Paper/photo_frame_9slice.png"), 4 * SCALE, ew, eh)
pd = ImageDraw.Draw(photo)
for i in range(190):  # placeholder sunset gradient
    t = i / 190
    pd.line((24, 24 + i, ew - 24, 24 + i), fill=(int(120 + 110 * t), int(110 + 60 * t), int(150 - 40 * t)))
pd.rectangle((24, 214, ew - 24, 260), fill=(54, 76, 110))
text(pd, (26, 290), "Commuters board the", 22, INK)
text(pd, (26, 318), "evening shuttle at Pier 4.", 22, INK)
text(pd, (26, 356), "Photo: J. Alvarez", 22, INK)
text(pd, (26, 390), "10.31.26", 22, INK)
photo = photo.rotate(1.5, expand=True, resample=Image.NEAREST)
shadow(img, (ex, ey, ex + ew, ey + eh))
img.alpha_composite(photo, (ex, ey))
img.alpha_composite(load("Decals/decal_paperclip.png"), (ex + 280, ey - 30))

# rulebook
rx, ry, rw, rh = 1368, 221, 480, 700
shadow(img, (rx, ry, rx + rw, ry + rh))
img.alpha_composite(nine(load("Paper/paper_rulebook_9slice.png"), 8 * SCALE, rw, rh), (rx, ry))
img.alpha_composite(load("Decals/decal_paperclip.png"), (rx + 40, ry - 30))
d = ImageDraw.Draw(img)
text(d, (rx + rw // 2, ry + 60), "RULEBOOK", 40, INK, True, "mm")
rules = ["Ensure all dates are correct.", "Ensure numbers and statistics",
         "are realistic.", "Ensure quotes come from", "named people."]
ys = [130, 180, 212, 262, 294]
for s, yy in zip(rules, ys):
    text(d, (rx + 44, ry + yy), s, 24, INK)
text(d, (rx + rw // 2, ry + rh + 50), "Free wrong checks left: 3", 28, CREAM, anchor="mm")

# action buttons
for name, label, cx in (("approve", "Approve", 752), ("deny", "Deny", 1072)):
    btn = nine(load(f"Buttons/button_{name}.png"), 5 * SCALE, 260, 90)
    img.alpha_composite(btn, (cx - 130, 911))
    d = ImageDraw.Draw(img)
    text(d, (cx, 950), label, 36, (245, 240, 228), True, "mm")

# magnifier
img.alpha_composite(nine(load("Buttons/button_dark.png"), 5 * SCALE, 100, 100), (30, 960))
img.alpha_composite(load("Icons/icon_magnifier.png"), (44, 968))

img.convert("RGB").save(sys.argv[1])
