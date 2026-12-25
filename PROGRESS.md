# Progress

## Now: portrait and landscape, and both squads. Waiting for a phone test

Portrait and landscape (section 13), checked on 2026-12-25
- Turning works in the editor with a pretend phone and real touch events: running goes on, no stuck stick, no view jump, pause menu stays open, "Tap to continue" in a fight, layout back within 0.3 s.
- Two layouts for what exists today: HUD, pause menu with Auto / Portrait only / Landscape only, tap prompt. Pictures at six sizes in `Screenshots/rotation`, all opened.
- Not built yet, on the plan: fire, aim and reload buttons, second fire button, aim assist and their rotation tests (Phase 2); cutscenes and mission end (Phase 4); main menu, full settings, loading, tutorial, button editor (Phase 6).
- `FightState.Active` is only switched on by tests. Enemies will do it in Phase 2.
- The user's own prompt file in Downloads still says portrait. `docs/BRIEF.md` is changed.

Squads
- Allied and enemy squads from Mixamo stand in the map with our rifle, packs and red bands. They breathe and aim. They do not walk, shoot or react until Phase 2.

Cost of a view, counted on the PC (`Logs/view-cost.csv`). Budget: 150 draw calls, 300,000 triangles
- Before joining shapes the worst view had 743 draw calls and 476,000 triangles.
- Now with eight soldiers: portrait 83 to 204 draw calls, 130,000 to 307,000 triangles. Landscape 136 to 324 and 174,000 to 492,000.
- STILL OVER BUDGET, mostly landscape in the forest and at the escape. Next steps: occlusion, one material per soldier, fewer shadow casters.

Tests: Edit Mode 27 of 27, Play Mode 21 of 21.

## Earlier: first film look

Film look, checked on 2026-12-25
- Every texture, mesh and material is made by our own code (`ArtTextures`, `ArtMaterials`, `Props`, `Gear`, `Scenery`). Nothing was downloaded.
- Second step, from references 11 to 16: attack helicopter, truck, forklift, block with lit windows under the dome, ridge view (`11_ridge`, for the opening shot and menu).
- The user named the squads: image 15 is the enemy squad, image 16 is the allied squad. See `ART_GUIDE.md`.
- Fourteen pictures in `Screenshots/look`, opened and compared with `references/`.
- After the change: Edit Mode 17 of 17, Play Mode 10 of 10.
- The whole map has 354,710 triangles. Triangles and draw calls in one view are NOT measured.
- The rifle is only a picture in the hand. It cannot shoot until Phase 2.
- Weaker than the references: hands, sleeve, rifle surface, rocks, plain back wall, empty control room, no soldiers, no tents.
- `unity/Builds/look2.apk` is the newest build, with the vehicles and ridge. `look1.apk` is older. Neither has run on a phone.
- Unity crashed once while closing, after the scene was saved. It did not happen again; the cause is not known.
- File writes failed twice because Windows held the file for a moment. Fixed with `Retry.Write`.
- NOT checked: how it runs or looks on a phone.

## Phase 1

Phase 0
- Unity 6000.3.31f1 with Android support, SDK, NDK and OpenJDK is in E:\Unity. Unity Personal is active.
- Empty APK built: `unity/Builds/phase0-empty.apk`, 46 MB. Never run on a phone.

Phase 1, checked on 2026-12-25
- Map rules (`node tools/map-build.js`): 11 of 11 pass.
- Edit Mode tests: 17 of 17 pass. Enemies can reach every main area, the first view is open, stick maths is right.
- Play Mode tests: 10 of 10 pass. Walk, sprint, stop, crouch, slide, vault, high cover, inside stairs, outside stairs, roof pad. They use fake input.
- Ten portrait screenshots in `Screenshots/phase1`, all opened.
- Development APK: `unity/Builds/phase1.apk`, 66 MB, built in 12 minutes.

Phase 1, NOT checked
- Nothing has run on a phone: touch controls, thumb reach, frame rate, heat, safe area.
- Upstairs windows can see further than 60 m. The brief allows that only from the roof. Plan: enemies never shoot beyond 60 m (Phase 2 and 3).

Bugs fixed in Phase 1
- The roof pad had an invisible ball collider that filled the room below. Fixed in `Blockout.Shape`, with two tests.
- A generated rock blocked the first view. Fixed in `tools/map-build.js`, with a test.


## Next

1. User connects a phone with USB debugging. Install `unity/Builds/rotate2.apk`, do the hand tests in both directions, measure frame rate.
2. Bring the forest and escape views under budget.
3. Phase 2: shooting and the first thinking enemy. Create the skills `weapon-feel` and `enemy-ai` first.
4. Ask again where the reference images came from, before any of them is used in the game or store.
