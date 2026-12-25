---
name: beauty-corner
description: Bring one small area, the hands and weapon, and the play screen of Silent Radar to final quality before the rest of the map. Use when graphics look flat, old or cheap, when starting a new area, or when the user asks for a more professional look.
---

# Beauty corner

One small area first. Everything learned there goes into shared code (`ArtTextures`, `Surface.shader`, `Props`, `Gear`), so the rest of the map gets it too.

Steps
1. Save the old pictures from fixed places (`Screenshots/modern/before`).
2. Write in `UI_REVIEW.md` what is weak, most visible first. Fix in this order: hands and weapon, surfaces, light, shapes, people, effects.
3. The area is the test room (`FeelRoomBuilder`). Rebuild with `Map`, take pictures with `PlayTest -Filter Game.Tests.FeelRoomTests.TakePictures`.
4. Look at **Low** first. That is what a weak phone shows. Medium and High come after.
5. Join old and new with `tools/before-after.ps1`. Name the five weakest things, fix them, repeat three times.
6. Measure on the phone (`mobile-performance`) before calling it finished.

Final check
- No large surface without joints, stains, dirt at the foot, or an object in front of it.
- The sun direction can be read from one picture.
- The skyline is broken by pipes, cables, roofs or towers.
- Pictures say what is still weaker than the reference.
