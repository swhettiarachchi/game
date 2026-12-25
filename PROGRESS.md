# Progress

## Now: first film look built, waiting for a phone test

Film look, checked on 2026-12-25
- Every texture, mesh and material is made by our own code (`ArtTextures`, `ArtMaterials`, `Props`, `Gear`, `Scenery`). Nothing was downloaded.
- Ten pictures in `Screenshots/look`, opened and compared with `references/`.
- After the change: Edit Mode 17 of 17, Play Mode 10 of 10.
- The whole map has 323,452 triangles. Triangles and draw calls in one view are NOT measured.
- The rifle is only a picture in the hand. It cannot shoot until Phase 2.
- Weaker than the references: hands, sleeve, rifle surface, rocks, plain back wall, empty control room, no soldiers, truck, forklift or tents.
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

1. User connects a phone with USB debugging. Install `phase1.apk`, do the five hand tests, measure frame rate.
2. Phase 2: one rifle and one enemy. Create the skills `weapon-feel` and `enemy-ai` first.
3. Ask again where the ten reference images came from, before any of them is used in the game or store.
