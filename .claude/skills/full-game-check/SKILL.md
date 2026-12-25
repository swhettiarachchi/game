---
name: full-game-check
description: Visit the whole game of Silent Radar by itself, take thousands of pictures, list faults in BROKEN.md and prove fixes with new pictures. Use before and after every area is rebuilt, before a release, or when the user says something looks broken.
---

# Full game check

1. Commit and tag first.
2. `bash tools/full-tour.sh things feel 1 0 2` in the background. Numbers are graphics levels (0 Low, 1 Medium, 2 High). A full walk takes about 7 minutes per level.
3. Sheets are in `Screenshots/tour/<Scene>_<walk|things>_<level>/`, with an index of the place of each row. `result.txt` counts pink, black, white and empty pictures.
4. Open the sheets. The counter only finds missing materials; ugly things are found by eyes only.
5. One line per fault in `BROKEN.md`: number, place, picture, what, cause, A/B/C, status.
6. Fix causes, not pictures. Cannot reach the standard: remove it.
7. Tour again. A fault is fixed only with the name of a new picture beside it.

## Mistakes already made
- One Unity run for all places runs out of memory. The script works in parts of 120 places.
- The walk must start where the player can really go, or it photographs the outside of the map.
- Do not wait in the foreground: run it in the background and work on files outside `unity/Assets`.

## Final check
Report numbers: found, fixed, removed, remaining, not checked. Never "everything is perfect".
