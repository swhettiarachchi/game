---
name: realism-check
description: Judge whether a picture of Silent Radar looks like a real photograph, find what gives it away as fake, and fix it. Use after every change to art, light, materials or camera, and before showing any picture as finished.
---

# Realism check

1. `powershell -ExecutionPolicy Bypass -File tools\unity.ps1 -MinFreeGB 0.8 -Action Realism` writes `Logs/realism-audit.csv`: what fills the screen and how it was made. "Unity shape" or "code" in the corner is a failure.
2. Render the place at Low, upright and sideways.
3. Join it with a real photograph of a similar place and with the reference: `bash tools/picture-sheet.sh <out.png> <columns> <height> <pictures>`.
4. Write in `REALISM.md` what gives it away first, second, third. Check in this order:
   outline too simple; texture repeats; everything equally clean; shade without colour; no shadow where things touch; wrong size; edges too sharp; metal, cloth and snow shine alike; colours too strong; too even light.
5. Fix the first one, render again. At least five rounds.

## Common mistakes
- Hiding weak models with fog, darkness or blur.
- Calling it finished because tests pass.
- Judging a broken picture: look for stripes or missing light first.

## Final check
The user says yes. Nobody else can finish this. Phone frame rate is measured, not guessed.

Status: step 1 was run on 2026-12-25. Steps 2 to 5 have not been used on a finished corner yet.
