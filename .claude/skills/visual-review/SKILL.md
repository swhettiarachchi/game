---
name: visual-review
description: Render the ten fixed portrait pictures, compare them with references/ and list and fix the differences. Use after any visual change and before showing pictures to the user.
---

# Visual review

1. `powershell -ExecutionPolicy Bypass -File tools\unity.ps1 -Action Shots -MinFreeGB 0.8`
2. `powershell -ExecutionPolicy Bypass -File tools\contact-sheet.ps1 -Folder Screenshots\look`
3. Open `overview.png`, then the weakest picture at full size next to its reference (`02_yard` with `references/09`).
4. For each picture ask: would this work as a store picture? Name the weakest thing, fix it, render again.
5. Report what is still weaker than the reference. Never call it equal when it is not.

The cameras are in `Screenshots.cs`. A camera inside a prop shows a wall of colour: move the camera, not the prop.
