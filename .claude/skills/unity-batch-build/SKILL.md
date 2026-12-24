---
name: unity-batch-build
description: Compile, test, set up and build this Unity Android project from the command line, and read the log. Use after every C# change, before every commit, and whenever an APK is needed or a Unity build fails.
---

# Unity batch build

Run from the repository root. Close the Unity editor window first: one project cannot be open twice.

1. `powershell -ExecutionPolicy Bypass -File tools\unity.ps1 -Action Check` shows the editor path and free memory.
2. `-Action Setup` applies all project settings, creates the URP assets and the Boot scene. Safe to repeat.
3. `-Action Compile` after each C# change. Fix every error and every warning we caused.
4. `-Action Test` runs Edit Mode tests. Results: `Logs/tests.xml`.
5. `-Action Apk` writes `unity/Builds/game-dev.apk`.

Run steps 2 to 5 as background commands. The first import and first IL2CPP build are slow on this PC.

## Tested status

`Check` is tested. `Setup`, `Compile`, `Test` and `Apk` have NOT run yet, because Unity was not installed when this was written. Update this section after the first real run.

## Common mistakes

- Low memory: this PC has 8 GB. The script stops under 3 GB free. Ask the user to close Chrome; do not close it for them.
- C: is nearly full. Keep `Library` (junction) and Gradle files on E:.
- `-runTests` must not be combined with `-quit`, or tests may not finish.
- Never edit `.unity`, `.prefab` or `.meta` files as text. Change the editor script and run it again.

## Final check

Exit code 0, no `error CS` in the log, and for an APK, the file exists with a new timestamp.
