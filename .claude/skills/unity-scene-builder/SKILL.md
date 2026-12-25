---
name: unity-scene-builder
description: Build or change Silent Radar scenes, rooms, props and the player from code and map data. Use when changing the map, the command building, lights, NavMesh, the player object or the HUD layout. Never edit .unity or .prefab files by hand.
---

# Unity scene builder

| To change | Edit | Then run |
|---|---|---|
| Containers, areas, fence, outside walls | `design/map/base_map.source.json` | `node tools/map-build.js`, then `Map` |
| Rules for generated cover | `tools/map-build.js` | the same |
| Building rooms, stairs, windows, lamps, light, fog | `unity/Assets/_Game/Editor/MapBuilder.cs` | `Map` |
| Player, camera, HUD | `unity/Assets/_Game/Editor/PlayerBuilder.cs` | `Map` |
| Fixed camera pictures | `unity/Assets/_Game/Editor/Screenshots.cs` | `Shots` |

Steps
1. Change the source file, never the generated `base_map.json` or `LastSignal.unity`.
2. If map data changed, `node tools/map-build.js` must show no FAIL.
3. `powershell -ExecutionPolicy Bypass -File tools\unity.ps1 -Action Map`, then `Test`, `PlayTest` and `Shots`.
4. Open every picture and compare it with the plan. Add a test for each layout bug you find.

## Cost of a view

- `SceneryCombiner` joins static shapes by material and area when a scene is built or enters Play Mode. The saved scene keeps separate objects.
- `MeasureBothDirections` writes `Logs/view-cost.csv`; `tools/unity.ps1 -Action Triangles` lists the costly shapes and materials.

## Second scene

`FeelRoomBuilder` runs at the end of `Map`. It gives `Scenery` its own mesh file and calls `Scenery.Light(world, reuse: true)`, because the sky, reflection and film look files are made new for the mission and the old links would break.
`-Action FeelApk` builds an APK that starts in the room and also contains the mission.

## Common mistakes

- Changing `mesh.indexFormat` after the triangles are set. Unity deletes them silently and the shapes vanish. Choose the format first. A sudden huge drop in triangles means something is missing: open the picture.

- Cylinders made with `CreatePrimitive` get a capsule collider. A flat disc then becomes a large invisible ball. `Blockout.Shape` swaps it for a convex mesh collider. Found on 2026-12-25, when the roof pad blocked the room below.
- Keep doors at least 1.6 m wide. The NavMesh keeps 0.5 m from each side.
- Generated cover can block a key view. Add the place to `keepClear` in `tools/map-build.js`.
- `Setup` resets the build scene list to Boot. Always run `Map` after `Setup`.
- `Blockout.Wall` needs its gaps in rising order.
- Existing materials and `Movement.asset` are loaded, not recreated. Changing a default in code does not change the saved asset.

## Final check

Map rules pass, both test sets pass, ten pictures opened and judged.
