# Progress

## Now: Phase 1, grey-box map, movement and portrait controls

Phase 0, done and checked
- Unity 6000.3.31f1, Android Build Support, SDK, NDK and OpenJDK are in E:\Unity. Unity Personal is active.
- `Setup` ran on 2026-12-25: all C# compiled with no errors.
- `Apk` ran on 2026-12-25: empty build, 46 MB, 34 minutes (first build), package com.silentradar.game, arm64 only. Kept as `unity/Builds/phase0-empty.apk`.
- Ten reference images named and measured. `ART_GUIDE.md` written.
- Map data built from section 10. All rules in `design/map/map-check.txt` pass. This is a 2D check of outdoor ground only.

Phase 0, NOT checked
- The APK has never run on a phone. No phone was connected on 2026-12-25.

Phase 1, compiled but not yet proved
- Player movement, touch controls, HUD, map builder, screenshots, Edit Mode tests.

## Next

1. `Map`, `Test`, `Shots`, then `Apk`, all with `tools/unity.ps1`. Look at the ten screenshots and fix what is wrong.
2. Create the skills `unity-scene-builder` and `portrait-shooter-controls`.
3. User connects a phone with USB debugging.
4. Ask again where the ten reference images came from, before any of them is used in the game or store.
