# Morse Code Trainer store assets

## App icons

- `morse-trainer-icon-master.svg` is the editable, full-color source artwork.
- `morse-trainer-app-store-icon-1024.png` is the 1024 by 1024 PNG for App Store Connect. It has no alpha channel.
- `morse-trainer-play-store-icon-512.png` is the 512 × 512 PNG for Google Play. It keeps transparency for Play's adaptive icon treatment.
- The MAUI app uses `src/MorseCodeTrainer.Maui/Resources/AppIcon/appicon.svg` and `appiconfg.svg` to generate platform launcher icons.

## App Store creative assets

- `morse-trainer-header-3840x1646-opaque.png` is an opaque RGB PNG at Apple's 21:9 product page header size (3840 by 1646).
- `morse-trainer-search-1920x1280-opaque.png` is an opaque RGB PNG at Apple's 3:2 search results size (1920 by 1280).
- The original `morse-trainer-header-3840x1646.png` and `morse-trainer-search-1920x1280.png` files are preserved as supplied. Use the `-opaque` exports for App Store Connect; Apple's creative image uploads reject PNGs with alpha channels, even when the transparent pixels are not visible.
- These two files are placement-specific. A Universal creative asset requires a separate 5244 by 2950 (16:9) composition; don't upload the header artwork in the Universal slot.

## iOS screenshots

No simulator screenshots are included yet. Capture the app from an iOS Simulator after launching the current build, then save the original PNG screenshots in this folder. Keep simulator status bars visible and capture distinct app screens without adding mock UI or promotional overlays.
