---
name: unity-batch-build
description: Compile, test, set up and build this Unity Android project from the command line, and read the log. Use after every C# change, before every commit, and whenever an APK is needed or a Unity build fails.
---

# Unity batch build

Run from the repository root. Close the Unity editor window first: one project cannot be open twice.

1. `powershell -ExecutionPolicy Bypass -File tools\unity.ps1 -Action Check` shows the editor path and free memory.
2. `-Action Setup` applies all project settings, creates the URP assets and the Boot scene. Safe to repeat.
3. `-Action Compile` after each C# change. Fix every error and every warning we caused.
4. `-Action Test` runs Edit Mode tests (`Logs/tests.xml`). `-Action PlayTest` runs Play Mode tests (`Logs/playtests.xml`). Exit code 2 means a test failed; read the XML.
5. `-Action Apk` writes `unity/Builds/game-dev.apk`.

Run steps 2 to 5 as background commands. The first import and first IL2CPP build are slow on this PC.

`-Action Base` builds My Base after `Map`. `-Action Furniture` photographs scanned furniture in 30 seconds.

## Tested status

All actions ran successfully on 2026-12-25. `Setup`, `Map`, `Test`, `PlayTest` and `Shots` take 15 to 30 seconds each after the first import. The first APK took 34 minutes, the second 12.

Play Mode tests run with DirectX 11 (`tools/unity.ps1` sets it): DirectX 12 lost the graphics chip of this PC. Code inside `#if !UNITY_EDITOR` is only compiled by `Apk`.

While fixing one thing, run only its tests: `tools/unity.ps1 -Action PlayTest -Filter Game.Tests.CombatTests`. Run all tests before a commit.

## Common mistakes

- Unity stops for lack of memory: this PC unpacks the phone textures. `bash tools/playtests.sh CombatTests 6` loads them small (2.9 GB became 1.9 GB) and runs a few tests at a time. The half size setting must follow every graphics level change, and `QualitySettings.asset` must be unchanged before a commit or a build.
- A stopped run leaves the old `playtests.xml`. Delete it before the run, or an old pass looks like a new one.
- An `Apk` run stopped by the memory guard starts its C++ part again every time. Run `bash tools/compile-native.sh` once with Unity closed (15 minutes), then `-Action Apk` again (2 minutes).
- `-Action Textures` lists what the textures cost on the phone.

- Low memory: this PC has 8 GB. The script stops under 3 GB free. If the user is away, `-MinFreeGB 0.8` worked for Setup and Apk; it is slower, and the script kills only its own Unity run if total memory gets below 1 GB. Never close the user's apps.
- If `unity install-modules` says a module "can't be checked against the current Unity release data", run it again with `--retries 5`. That worked.
- C: is nearly full. Keep `Library` (junction) and Gradle files on E:.
- `WaitForEndOfFrame` never comes in batch mode tests. Wait two frames instead.
- When the player falls in a test, time stops and a loop over `Time.deltaTime` never ends. Check `Time.timeScale` inside the loop.
- `-runTests` must not be combined with `-quit`, or tests may not finish.
- Never edit `.unity`, `.prefab` or `.meta` files as text. Change the editor script and run it again.

- When the memory guard stops a run, the old pictures and the old XML stay. Check their times, or use `tools/look.sh`, which stops when the map fails. `LOOK_ONLY=11,16` takes only those pictures.
- Run Play Mode tests one class at a time (`-Filter Game.Tests.CombatTests`). The full run can be stopped by low memory.
- This PC cannot read ASTC pictures, so the editor unpacks them: one 2K picture takes about 22 MB. Props use 1K, ground and walls 2K.
- Release scan pictures with `Resources.UnloadAsset` between steps. `UnloadUnusedAssetsImmediate` also destroys the mesh library in use.

- `tools/playtests.sh` wants the full class name (`RotationTests`). With a wrong name it ran nothing; now it fails.

## Final check

Exit code 0, no `error CS` in the log, and for an APK, the file exists with a new timestamp.

## Lessons from the test corner (2026-12-25)
- `Corner` builds the scene, `CornerShots` takes the pictures. In one run they need too much memory.
- `CornerShots` can still be stopped by the memory guard. Compare the picture times with the run before trusting them.
- A 4K HDR sky is imported as RGB9E5. Compressing it (ASTC HDR) was running when the PC first ran out of memory.
