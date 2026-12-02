# 2026-12-02: import draft art into Unity

**Lane:** Unity
**Stories / tasks:** A-04
**PRs:** pending

## What was done
- Imported 11 creature concept images to `Assets/_Project/Art/Creatures/` using the art-bible names (`crt_<element>_<name>.jpg`). They are **draft concept art, not final**.
- Imported the 28-sprite UI kit to `Assets/_Project/Art/UI/Sprites/` with the settings from the kit README (PPU 200, Full Rect, ASTC 6x6 on Android/iOS, 9-slice borders) and packed them into `atlas_ui.spriteatlas`.
- Kept the SVG sources outside `Assets/` in `art-source/ui-kit/svg/`.
- Added `*.psb` to Git LFS in `.gitattributes`.

## Why
Art is imported before the UI work so scenes can use real sprites. The `@2x` suffix was dropped so sprite names match the SVG sources. SVGs live outside `Assets/` so Unity does not import them.

## What I learned
- Sprite Editor borders are stored as `spriteBorder` (left, bottom, right, top) in the `.meta`; the README table is L/R/T/B, so the order differs.
- Import settings were applied with a throwaway editor script run through `unity run`, then deleted, so they live only in the `.meta` files.

## Not done / deferred
- Creature art is not final and is not yet wired to the catalog.
- Atlas packing was not checked on a device.

## Next step
Use the sprites in the collection UI (K-02 follow-up).
