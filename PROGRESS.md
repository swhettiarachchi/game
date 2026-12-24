# Progress

## Now: Phase 0, waiting for Unity

Done and checked
- Ten reference images named and measured. `ART_GUIDE.md` written.
- Map data built from section 10. All rules in `design/map/map-check.txt` pass. This is a 2D check of outdoor ground only.
- `tools/unity.ps1 -Action Check` runs.

Written but NOT run (Unity is not installed)
- `unity/Assets/_Game/Editor/ProjectSetup.cs` and `AndroidBuild.cs`
- `Setup`, `Compile`, `Test` and `Apk` in `tools/unity.ps1`
- The package list in `unity/Packages/manifest.json`

Not covered by the map check: NavMesh, building interior, stairs, roof, sight lines from windows, enemy spawn rules.

## Next

1. User installs Unity Hub, signs in, then installs editor 6000.3.31f1 with Android support to E:\Unity.
2. Run `Setup`, `Compile`, `Apk`.
3. User connects a phone with USB debugging. None was connected on 2026-12-24.
