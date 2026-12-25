# Plan

Game: Silent Radar. First mission: Last Signal. Identity rules, logo and story are in `CLAUDE.md`.

## Studio upgrade: order of work now

From 2026-12-25 the steps of `docs/STUDIO_UPGRADE.md` replace the old phases below. What the old phases built stays.

| Step | Build | State |
|---|---|---|
| A | Research, `DESIGN.md`, `REVIEW.md` | Done |
| B | Feel test: one room, one rifle, one guard | Built and tested, the user's phone test decides |
| C | Guard senses, alarms, cameras, tablet, binoculars | - |
| D | Beauty corner, 20 by 20 m | - |
| E | Mission 1 complete | - |
| F | All weapons, workbench, range | - |
| G | Survival, menus, saves, store files. Release 1 | - |
| H | Online version 1 | - |
| I | Missions 2 to 6 | - |
| J | Online version 2 | - |

### Step B, thinking first
- Professional work: a plain room where nothing hides a bad feel. Distances are written on the floor, so a remark can be exact.
- It can go wrong if the room feels different from the mission. So it uses the same player, rifle and guard, made by the same scripts.
- Room: 10, 20 and 30 m targets that fall and stand up again, low and high cover, one patrolling guard who notices slowly and can be lost again, steps and a slide lane.
- Skills: weapon-feel, portrait-shooter-controls, enemy-ai, unity-scene-builder, unity-batch-build, studio-review.

## Old phases

| Phase | Build | Check | State |
|---|---|---|---|
| 0 | Tools, project, empty APK | Empty URP project builds an APK | Built, phone test left |
| 1 | Grey-box map, movement, controls | Move and look on the phone, upright and sideways | Built, phone test left |
| 2 | One rifle with full feel, one enemy | Shooting feels good | Built, phone test left |
| 3 | All weapons, all enemies, cover AI | Ten-minute fight with no errors | - |
| 4 | Mission Last Signal, survival mode | Both can be finished | - |
| 5 | Final art, lighting, effects, cutscenes (section 11) | Screenshots reviewed, compared three times | - |
| 6 | Sound, menus, title screen, settings, tutorial | A new player needs no help | - |
| 7 | Performance and bug fixing | All budgets met | - |
| 8 | Name check again, signed AAB, store files | Ready to upload | - |

## Phase 0

- Professional work here means: one command rebuilds everything, versions are fixed, and nothing depends on clicks.
- What can go wrong: too little RAM, a full C: drive, and package versions that do not match the editor.
- Skills: `unity-batch-build`, `asset-licence-check`.
- Steps left: install Unity and sign in, run `Setup`, `Compile`, `Apk`, install on the phone.

## Phase 1

- Professional work here means: movement answers in the same frame, the stick appears under the thumb, turning feels the same on every screen size, and stairs and corners never catch the player.
- What can go wrong: look speed tied to pixels instead of thumb travel, stairs that break the NavMesh, and sprinting by accident.
- So: look is measured in degrees per centimetre, NavMesh paths to every room are tested, and sprint needs a full push within 35 degrees of straight up.
- Only the crouch button is shown now. Other buttons appear with their features, so there are no fake buttons.
- Interior rooms are our own layout inside the limits of section 10. Automatic lean waits for aiming in Phase 2.

## Phase 2

- Professional work here means: the shot answers in the same frame, every hit is clear to the eye, ear and hand, recoil can be learned, and an enemy is dangerous but never unfair.
- What can go wrong: the gun hides the target, a finger stays on fire after a turn, enemies shoot through walls, aim help feels different sideways, garbage from effects and text.
- So: bullets go to the middle of the screen, every enemy bullet is a real ray, the first bullet of a burst always misses, aim help is measured in degrees, effects are emitted from a few shared particle systems.
- Rifle: aim, recoil pattern, spread, reload with and without a round in the chamber, muzzle flash, shells, tracers, impacts by surface, hit marker, sounds made by our own code.
- Enemy: rifleman with sight, hearing, cover, bursts, flanking, reload, hit reaction and death. Four of them in the yard.
- Interface: fire, aim, reload in both layouts, second fire button at the upper left in landscape, ammunition, damage direction, edge markers, try again.
- Later: ragdoll, grenades, suppression, other enemy types and weapons (Phase 3); auto-fire setting (Phase 6); slow motion on the last enemy (Phase 5).
- Skills: weapon-feel, enemy-ai.

## Portrait and landscape (section 13, added 2026-12-25)

SCREEN_ORIENTATION = portrait and landscape. This replaces the portrait-only rule.

- Professional work here means: two designed layouts, no jump of the view when the phone turns, and a thumb that keeps running through the turn.
- What can go wrong: the look drag jumps because touch positions change, a held finger is lost, the gun looks huge in landscape because the vertical view is smaller, and wide views cost more.
- Now: rotation, setting, pause screen, "Tap to continue", stick, look, crouch, camera, gun position, tests, six screenshot sizes, cost of both views.
- Phase 2: fire (with the optional second button at the upper left), aim and reload in the landscape curve; `FightState` switched on by enemies; rotation tests while shooting and reloading; equal aim assist.
- Phase 4: cutscene shots framed for both directions, rotation test in a cutscene, mission end screen.
- Phase 6: main menu, full settings, loading, tutorial, and the button editor that saves one layout for each direction.

## Speed, more enemies and sound (asked by the user after the first phone run, 2026-12-25)

Thinking first: the phone showed 17 FPS, so measure before changing. The risk is a cheap picture on weak phones and unfair fights with many enemies.
- `PhoneProbe` measures on the phone without touching it. Result: pixels were the limit on Medium; after the Low level it is shapes and draw calls.
- Low, Medium, High with automatic choice, sharpness that follows the frame rate, and a button in the pause menu.
- 30 enemies in 7 groups. Far groups sleep. All groups share two shooters, and each enemy looks for a side of the player where no friend is.
- Fallen enemies leave rounds, because more enemies need more ammunition.
- Own music in three layers that follow the fight, wind, machines, steps, bullets passing, and a different ring of the shot inside and outside.
- The user asked to remove the bell notes from the calm music. Do not bring them back.
- The user asked for online play. `docs/STUDIO_UPGRADE.md` section 8 decides the kind; it comes in step H.

## Film look, pulled forward from Phase 5

- The user asked on 2026-12-25 for the look of the reference pictures now, not at Phase 5.
- Professional work here means: one low sun, cold shade, a clear skyline, wet ground that catches light, and one shared material system.
- What can go wrong: too many triangles and lamps for a phone, and shapes that hide the player's path. So colliders stay with the map, and both test sets run after every art change.
- Done: sky, haze, mountains, snow, base materials, props, dome, lamps, smoke, radar room, helicopter, rifle and arms (view only).
- Left: soldiers with real body models and animation, real photo-based textures, vehicles and tents, baked light, cutscenes, phone frame rate.
- Skills: cinematic-lighting, visual-review.

## Decisions

- Unity 6000.3.31f1 (6.3 LTS), not 6.7 LTS, which was first released on 2026-12-09.
- Unity, its `Library` cache and Gradle files go on E:, because C: has under 15 GB free.
- Package versions were read from Unity's registry on 2026-12-24. They are not tested together yet.
- Perimeter walls and an alley to the east door were added to the map, because section 10 does not say what is beside the building.

## Section 11 by phase

- Phase 4: Timeline triggers and skip button, with placeholder shots.
- Phase 5: opening (20 to 30 s), engineer, helicopter forced off the roof, escape, ending with the title over the mountains. Big moments: container falls, window wall breaks, dome collapses, snow slides. Short slow motion on the last enemy of each area.
- Characters: Mixamo needs the user's login. Give the exact list in Phase 2, before enemy work begins.

## Section 12 skills by phase

0: unity-batch-build, asset-licence-check. 1: unity-scene-builder, portrait-shooter-controls. 2: weapon-feel. 3: enemy-ai. 4: cutscene-director. 5: cinematic-lighting, visual-review. 7: mobile-performance.

Requested skills: `ui-ux-pro-max` for the HUD in Phase 1 and menus in Phase 6 (its search tool needs Python); `team-audio` in Phase 6; `propagate-design-change` once there are design decisions to update. The Three.js and taste skills target web pages, so only their general layout and game-feel advice applies.

## Modern look (user request, 2026-12-25, before step C)

What professional work looks like: a dense first metre (hands and gun), readable materials, one sun, quiet dark buttons. What can go wrong: too heavy for the Galaxy M04, or a copy of the other game. So: one small area first (the test room), Low first, measure on the phone, our own shapes and icons.
Order: gloves and rifle, surfaces, light, shapes, play screen, layout editor, three review rounds. Then the user looks at it. After that: the mission map, loadout, briefing, team intro, mission end and main menu.
Skills: beauty-corner (new), visual-review, portrait-shooter-controls, weapon-feel, cinematic-lighting, mobile-performance.
