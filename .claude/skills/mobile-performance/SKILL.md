---
name: mobile-performance
description: Frame rate, graphics levels, draw calls, triangles, memory and heat of Silent Radar on a real Android phone. Use when the game is slow, before and after adding anything that is drawn, and before a release build.
---

# Mobile performance

Rules
- Measure on a phone first, change one thing, measure again. Numbers from the PC only count draw calls and triangles.
- Three levels in `ProjectSetup.ApplyRenderPipeline` (Low, Medium, High), chosen by `GraphicsLevel`. `GraphicsKeeper` changes the sharpness while playing. Low runs at 30 FPS, the others at 60.
- Low uses the keyword `SR_SIMPLE` in `Surface.shader`. Every new surface effect needs a cheap version there.
- Tell the user before measuring: the game starts again and moves by itself. Never tap the screen while they may be playing.

Steps
1. Build: `tools/unity.ps1 -Action Apk` (development build, contains `PhoneProbe`).
2. `bash tools/phone-probe.sh parts portrait <apk>`: which graphics part costs what.
3. `bash tools/phone-probe.sh things portrait`: which objects cost what in the heaviest view.
4. `bash tools/phone-probe.sh places portrait` and `... landscape`: the real settings at seven places.
5. Look at Low on the PC: `-Action ShotsLow`, pictures in `Screenshots/low`.
6. Write the numbers in `PROGRESS.md`, with the phone's name.

## Common mistakes

- If a smaller picture does not help, the limit is shapes and draw calls, not pixels.
- The screen shows a frame every 16.7 ms, so results jump between 60, 30 and 20. Small gains can be invisible until a step is reached.
- `gpu` time includes waiting. Use it to compare, not as an exact cost.
- `renderScale` changes the pipeline file when used in the editor. Only change it on the phone.
- The game follows the phone's rotation lock in Auto. `-e turn landscape` turns it by code.
- DirectX 12 loses the small graphics chip of this PC in Play Mode tests with many soldiers. The tests use DirectX 11.

## Final check

Never under 30 FPS on Low on the weakest phone we have, in both directions, and the pictures still look like the game.
