# Progress


## State 2026-12-25 night. Branch `connect-life-and-flight`

My Base and My Log, first version (scene `MyBase`, skill `my-base`). It is the first scene of the game.
- One barrack room with four places, furnished with scans. Daylight and lamps follow the phone's clock.
- "What should I do now?" gives one step. Add update: 7 types, 5 feelings, words, up to 4 photos. An answer comes at once. My Log: by day, filter, change, delete, delete all. Photos hang on the wall. Last Signal and Training start from here; the pause menu leads back.
- Not built yet: 3D Claire and Noor, free walking, lock, export and backup, sharing, week in review, monthly view, search, camera, outfit change, conversations.

Whole game check
- BROKEN.md: 66 found, 31 fixed, 10 removed, 25 open (0 A, 22 B, 3 C). Mountains and big rooms went from A to B, not to fixed.
- Next: **make the views lighter (see below)**, then interface faults, a new picture tour and the phone.
- Phone textures: LastSignal 131 MB, MyBase 82 MB, FeelRoom 85 MB (budget 350), counted from the import settings.
- Whole mission map 543,574 triangles. OVER BUDGET on screen (PC count, with shadows; budget 300,000 and 150 draw calls): yard landscape 983,533 and 286 draws (was 868,921 and 248), forest landscape 811,642 and 341, best view 343,266 and 119. Numbers in `Logs/view-cost.csv`, written by `RotationTests.MeasureBothDirections`.

Tests: Play Mode 82 of 82, Edit Mode 115 of 115. This PC runs out of memory, so use `bash tools/playtests.sh <Class> <tests per run>`.
APK: `unity/Builds/game-dev.apk`, 190 MB, starts in My Base. Built, never started on a phone.
Not tested: the phone, the photo picker, Low pictures, soldiers on slopes.
Not started in the life and flight plan: flying, Norrhavn, plane, jet, parachute. The door gunner is parked and not compiled.

## Now: studio upgrade, step B. Branch `studio-upgrade`

Step A is done: `DESIGN.md` (research with links), `REVIEW.md`, `PLAN.md`.

Step B, the feel test room (`FeelRoom` scene, `FeelRoomBuilder.cs`)
- Boards at 10, 20 and 30 m that fall and stand up, cover, one patrolling guard, a new guard 8 s after the last fell. The far door leads to the mission.
- New: an arc round the crosshair shows a guard beginning to notice the player. Guards walk back to their post after a search.
- New: crouching is 1.05 m high, was 1.15 m. Before, a near guard could see the head over 1.1 m cover.
- Red arrows for enemies outside the view no longer lie on top of each other. The crosshair has a dark rim.
- Tests: Edit Mode 101 of 101, Play Mode 62 of 62. Pictures in `Screenshots/feel`.
- Phone (Galaxy M04): installs and starts, no errors, a steady 29.8 FPS in both directions. The app starts in the room now (`unity/Builds/feel-dev.apk`).

Speed, enemies, sound
- Graphics levels Low, Medium, High and automatic choice. The Galaxy M04 takes Low.
- Mission on the Galaxy M04: was 17 FPS, now 28 to 30 (goal 30) in seven places and in a one-minute fight, both directions. Battery 29.5 to 32.4 degrees. A few views are just under 30.
- 30 enemies in 7 groups come from different sides, two shoot at once. New shots, steps, wind and three layers of music. The bell was removed as the user asked.
- Auto shoot and auto reload as in `docs/AUTO_SHOOT.md`, for the rifle.

Not tested: 30 minutes of heat, any sound by ear, feel and fun by a person, auto shoot with other weapons, glass, smoke and co-op (they do not exist yet).
Comes later: auto shoot question in the tutorial (step E), moving and hiding its button (step G).

Over the budget, counted on the PC: draw calls forest 203 / 331, escape 220 / 287, yard landscape 201 (goal 150). Triangles landscape forest 469,000, escape 342,000 (goal 300,000).

## Earlier: Phase 2, one rifle and a thinking enemy. 

Checked in the editor with a pretend phone and real touch events
- Rifle: fire, aim, reload (31 rounds with one in the chamber), recoil pattern, spread, same rate at 30 and 60 FPS, flash, shells, tracers, impacts, hit marker.
- Buttons in both layouts, second fire button at the upper left in landscape (can be switched off in the pause menu), aim help off / low / full.
- Firing and reloading go on through a turn; a lost finger stops the fire; a real fight shows "Tap to continue".
- Four riflemen in the yard: see, hear, call each other, use low cover and corners, shoot in bursts, two at once at most, never through walls, first bullet always misses, fall when killed.
- Health comes back after 4 s. "You are down, tap to try again" loads the mission again.
- No garbage from the fight scripts while fighting.

Not checked by anybody: how it feels in the hand, the sounds (made by code; Claude cannot hear them, the user heard them from the PC during a test and has not judged them yet), vibration, difficulty for a real player, frame rate on a phone.

Later: ragdoll, grenades, suppression, other weapons and enemy types (Phase 3). The allies only stand and aim until the mission (Phase 4).

## Earlier: portrait and landscape, and both squads

Portrait and landscape (section 13), checked on 2026-12-25
- Turning works in the editor with a pretend phone and real touch events: running goes on, no stuck stick, no view jump, pause menu stays open, "Tap to continue" in a fight, layout back within 0.3 s.
- Two layouts for what exists today: HUD, pause menu with Auto / Portrait only / Landscape only, tap prompt. Pictures at six sizes in `Screenshots/rotation`, all opened.
- Not built yet, on the plan: cutscenes and mission end (Phase 4); main menu, full settings, loading, tutorial, button editor (Phase 6).
- The user's own prompt file in Downloads still says portrait. `docs/BRIEF.md` is changed.

Squads
- Allied and enemy squads from Mixamo stand in the map with our rifle, packs and red bands. They breathe and aim.

Cost of a view, counted on the PC (`Logs/view-cost.csv`). Budget: 150 draw calls, 300,000 triangles
- Before joining shapes the worst view had 743 draw calls and 476,000 triangles.
- After Phase 2 (simple box shadows, one shadow body for each soldier, joined halos): forest 187 / 274k portrait and 293 / 419k landscape, yard 150 / 164k and 203 / 258k, escape 204 / 268k and 238 / 312k, roof 124 / 121k and 150 / 146k. Triangles are inside the budget except landscape forest and escape. Draw calls are still over it in the forest, at the escape and in the landscape yard.

Tests: Edit Mode 38 of 38, Play Mode 37 of 37 (after Phase 2). Tests run without sound.
Build: `unity/Builds/phase2.apk`, 65 MB. First run on a phone below.

First phone run, 2026-12-25: Samsung Galaxy M04 (4 GB RAM, PowerVR GE8320, 720x1600, Android 14). This is weaker than the 6 GB target phone.
- Installs, starts in 1.8 s, no errors in the log, looks like the editor pictures (`Screenshots/phone/start.png`). Memory 456 MB.
- **17 FPS standing at the start in portrait** (104 frames, typical frame 50 ms). Too slow. The goal is never under 30 on low.
- There is only one quality level (`URP_Medium`: full resolution, 4x MSAA, HDR, soft 2048 shadows). Low, High, dynamic resolution and first-launch detection are not built.
- Not measured: landscape, a fight, heat over time, whether the processor or the graphics chip is the limit.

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

1. The user plays the feel test on the phone. Tune step B from the answers.
2. Step C: guard senses, alarm network, cameras, tablet, binoculars.
3. Bring forest and escape under the draw call budget.
4. Ask again where the reference images came from, before any of them is used in the game or store.
