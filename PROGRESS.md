# Progress

## Now: Phase 0, installing Unity

Done and checked
- Ten reference images named and measured. `ART_GUIDE.md` written.
- Map data built from section 10. All rules in `design/map/map-check.txt` pass. This is a 2D check of outdoor ground only.
- `tools/unity.ps1 -Action Check` runs.

Written but NOT run (Unity was still installing)
- `unity/Assets/_Game/Editor/ProjectSetup.cs` and `AndroidBuild.cs`
- `Setup`, `Compile`, `Test` and `Apk` in `tools/unity.ps1`
- The package list in `unity/Packages/manifest.json`

- Phase 1 code: player movement, touch controls, HUD, map builder, screenshots, Edit Mode tests. Never compiled.

Not covered by the map check: NavMesh, building interior, stairs, roof, sight lines from windows, enemy spawn rules.

## Next

1. Unity 6000.3.31f1 and Android support are being installed to E:\Unity with the Unity CLI (`unity install`). The user is signed in, Unity Personal is active, and the user accepted Google's Android SDK and NDK terms on 2026-12-24.
2. Run `Setup`, then `Apk` for the empty Phase 0 build. After that `Map`, `Test`, `Shots`, `Apk` for Phase 1, all with `tools/unity.ps1`. The PC needs 3 GB of free memory first.
3. User connects a phone with USB debugging. None was connected on 2026-12-24.
