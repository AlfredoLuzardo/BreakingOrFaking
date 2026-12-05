# Breaking or Faking: Art Pack v1

Pixel art in a muted, Papers Please–style palette. Every sprite was drawn at a low native resolution and scaled up ×3 with nearest-neighbour, so each "art pixel" is 3×3 screen pixels at your 1920×1080 reference resolution.

## Import settings (all PNGs)

| Setting | Value |
|---|---|
| Texture Type | Sprite (2D and UI) |
| Filter Mode | **Point (no filter)** |
| Compression | **None** |
| Generate Mip Maps | Off |
| Pixels Per Unit | 100 (default is fine for UI) |

Bilinear filtering or compression will blur the pixels and ruin the look.

## 9-slice sprites

In the Sprite Editor, set the **Border** (L/R/T/B) to the values below. On the `Image` component:

- **Paper sprites** → Image Type **Tiled**. The centre is a noise texture, so tiling keeps it crisp; Sliced would stretch it.
- **Buttons / plate** → Image Type **Sliced** (flat centres stretch cleanly).

| File | Border (all sides) | Use on |
|---|---|---|
| Paper/paper_document_9slice.png | 12 | plain document |
| Paper/paper_article_9slice.png | 24 | `Document` (has newspaper rules top and bottom) |
| Paper/paper_rulebook_9slice.png | 24 | `Rulebook` (red ledger margin on the left) |
| Paper/infobook_page_9slice.png | 24 | `OpenPages` of the Info Book |
| Paper/photo_frame_9slice.png | 12 | evidence photo frame |
| Paper/result_row_9slice_white.png | 12 | `ResultRowView` background (white, so correctColor/wrongColor tint it) |
| Buttons/button_*.png | 15 | Approve, Deny, End Day, Next/Close (`dark`), Previous (`disabled`) |
| UI/hud_plate_9slice.png | 15 | backing plate behind Day/Score/News |
| UI/highlighter_9slice_white.png | 12 | `RuleView` / `SectionView` background (white, so hoverColor/selectedColor tint it) |

To make the pixels in a 9-slice chunkier, lower **Pixels Per Unit Multiplier** on the Image (0.5 = twice as big).

### Buttons with pressed states
Set the Button's **Transition** to **Sprite Swap**, put `button_X.png` on the Image and `button_X_pressed.png` in **Pressed Sprite**. Set the Button's colour tints to white, or the bevel goes muddy.

## Single sprites

| File | Notes |
|---|---|
| Desk/desk_background.png | 1920×1080. Full-screen Image behind everything (replaces the camera's flat brown). |
| Desk/infobook_cover.png | 222×300. Fits `InfoBook` closed size (220×300). Your "Daily Facts" TMP text sits between the two gold ornaments. |
| Stamps/stamp_approved.png, stamp_spiked.png | Coloured ink stamps. |
| Stamps/stamp_*_white.png | White versions to tint with `approvedColor` / `deniedColor` in `DocumentStamp`. |
| Icons/icon_magnifier.png | For the inspection button. Put it on a `button_dark` square. |
| Icons/timer_back.png | Replaces `Border` under the day timer. |
| Icons/timer_fill_white.png | Replaces the `Timer` sprite. Keep Image Type **Filled / Radial 360**; the white disc takes whatever colour you set. |
| Icons/timer_rim_overlay.png | New Image **on top** of `Timer`: brass rim and clock ticks, transparent centre. Turn off Raycast Target. |
| Weather/weather_*.png | sunny, partly_cloudy, cloudy, rain, storm, snow, fog (72×72). Set `PreserveAspect` on. |
| Decals/decal_coffee_ring.png, decal_paperclip.png, decal_pencil.png | Desk clutter. Paperclip looks good clipped to the top edge of the rulebook or photo. |

## Tips for the Papers Please feel
- Add a **Shadow** component (Effect Distance 8, −8; colour black at about 45% alpha) to papers and the book, so they sit on the desk.
- Keep every UI position and size a **multiple of 3**, so art pixels line up on screen pixels.
- A pixel font goes a long way. Try a free one like "VT323", "Silkscreen" or "Press Start 2P" (all on Google Fonts, OFL) as a TMP font asset for headers and stamps, and keep a readable font for article body text.

## Regenerating
`_source/make_art.py` makes every sprite (Python 3 + Pillow + NumPy). Colours and sizes are named constants at the top. `_source/mockup.py` builds the preview image.
