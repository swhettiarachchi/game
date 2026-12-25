You are the lead game developer on this project. Build a complete, original, modern military first-person shooter for Android phones, played upright (portrait, 9:16 to 9:20) and sideways (landscape, 16:9 to 20:9). It should feel as fast and solid as the best mobile shooters. I am a solo developer on Windows 10. I will do the few steps that need a mouse or a login. You do everything else.

I have already uploaded my reference images. Section 9 says how to use them. Section 10 has the exact map. Read this whole prompt before you start.

SCREEN_ORIENTATION = portrait and landscape
GAME_NAME = Silent Radar (chosen by the user; do not suggest other names)

## 1. Legal limits

- Everything is original: name, characters, maps, factions, logos, story and sounds. Use nothing from Call of Duty or any other game: no names, maps, characters, logos, music or ripped assets.
- Do not use real gun brand names. Invent names for the weapons.
- Use only assets with a CC0 licence or a licence that allows commercial use. Record each one in `ASSETS.md` with its source link, author and licence. If the licence is unclear, do not use it.

## 2. Tools

- Unity 6 LTS, Universal Render Pipeline (URP), C#, IL2CPP, ARM64, Vulkan with an OpenGL ES 3 fallback.
- Input System, Cinemachine, AI Navigation (NavMesh), Animation Rigging, TextMeshPro, Addressables.
- Check the current stable version of each before installing. Do not rely on memory for version numbers.
- Git with Git LFS from the first commit.
- Work through Unity's command line (`-batchmode`, `-executeMethod`) and editor scripts, so that scenes, prefabs, lighting and builds are all created by code that can be run again. If a Unity MCP server is available, offer to set it up. Do not make the project depend on it.
- Never hand-edit `.unity`, `.prefab` or `.meta` files as text when an editor script can do it.

## 3. The game

**Story mode, first release: one mission of 8 to 10 minutes.** A four-person team enters a snow-covered mountain radar base at dawn, finds a missing engineer and escapes before the base is destroyed.

1. Quiet approach through trees and a damaged fence
2. First firefight in a container yard
3. Close combat inside the command building
4. Hold the roof while a helicopter approaches. Heavy fire stops it from landing on the roof pad, so it moves to the open ground north of the building.
5. Go down the outside stairs and run to the helicopter as the base explodes behind the player

**Survival mode:** endless waves in the container yard, with a best score.

**Player**
- Walk, sprint, slide, crouch, vault low cover, lean automatically at cover edges
- Health that returns after a few seconds out of danger, with clear damage direction
- Camera movement with weight: landing dip, sprint sway, small recoil shake

**Weapons: assault rifle, submachine gun, shotgun, sniper rifle, pistol, frag grenade**
- Aim down sights, a recoil pattern for each gun, spread, reload with and without a round in the chamber, weapon swap, inspect
- Procedural sway, bob and recoil on top of the animation
- Muzzle flash, shell ejection, tracers, smoke and different bullet impacts for metal, concrete, wood and snow
- Hit marker, headshot sound, kill confirmation and light phone vibration
- All values in ScriptableObjects, so I can balance the game without touching code

**Enemies: rifleman, rusher, sniper, heavy**
- NavMesh movement, cover selection, flanking, suppression, grenade use and calling out to each other
- They see and hear the player. They must never shoot through walls or hit on the first bullet.
- Blend from hit reaction to ragdoll. No gore.

## 4. Controls

Section 13 adds landscape. The rules here describe portrait.

Portrait is unusual for a shooter, so design for it and do not squeeze in a landscape layout.

- The action stays in the top 65% of the screen. Thumbs work in the bottom 35%.
- Left thumb: floating stick. Push fully up to sprint.
- Right thumb: drag to look. The fire button also turns the camera while it is held.
- Buttons within thumb reach: fire, aim, reload, crouch and slide, grenade, weapon swap. At least 48dp each, with safe-area support.
- Vertical field of view around 75 to 80 degrees, so the player can still see to the sides. Show off-screen enemies with edge markers.
- Aim assist: slow the camera near targets and add gentle pull. Strength can be changed or turned off.
- Optional auto-fire when the crosshair is on an enemy.
- Settings: look speed, aim speed, inverted look, button size and position editor, left-handed layout, graphics quality, 30/60 FPS, sound.

## 5. Graphics

Target a realistic, cinematic look that runs well on a phone.

- PBR materials with albedo, normal and packed mask maps. Textures from Poly Haven and ambientCG (both CC0). Environment models from CC0 sources such as Poly Haven and Quaternius.
- Characters and animations: tell me exactly which files to download from Mixamo or the Unity Asset Store, because those need my login. Check the current licence first. Until I add them, use clean placeholders with the same names and skeleton, so replacing them needs no code changes.
- Baked lightmaps with light probes, one real-time sun, reflection probes, and Adaptive Probe Volumes only if they fit the budget.
- Low dawn sun, long shadows, cold blue shade against warm light, fog in layers, falling snow, breath in the cold air, footprints.
- Post-processing: tonemapping, colour grading, light bloom, vignette. Add motion blur and depth of field only on the high setting.
- Weapon models: find free 3D models for the five guns on Quaternius, Kenney and Sketchfab, filtered by a licence that allows commercial use. Pick a matching set, remove real brand names and markings, and show me the links before you use them. If a download needs a login, give me the link and the exact folder to put the file in.
- Detailed first-person hands and weapons, since the player looks at them all the time. Render them with a separate camera or renderer feature so they never clip into walls.
- HUD: clean, white, few elements, one professional font, no tiny labels, no decorative fake data.

**Budgets for a mid-range Android phone (about 6 GB RAM)**

| Item | Limit |
|---|---|
| Frame rate | 60 FPS on medium, never under 30 on low |
| Draw calls | 150 |
| Triangles on screen | 300,000 |
| Texture memory | 350 MB, ASTC compressed |
| Memory allocated per frame in play | 0 bytes |
| Download size | 300 MB |

Use LODs, occlusion culling, GPU instancing, texture atlases and object pooling. Add three quality levels, dynamic resolution and automatic detection on first launch.

## 6. Sound

- Layered gunshots (body, mechanism, tail), with different tails indoors and outdoors
- 3D positioned footsteps by surface, bullets passing by, distant fire, wind, radio voices as subtitled text
- Original or CC0 music that changes between calm, tension and combat
- Lower the volume of everything else for a moment after an explosion

## 7. Code quality

- Small components, assembly definitions, events between systems, no giant manager classes
- Clear folders: `Player`, `Weapons`, `AI`, `Mission`, `UI`, `Audio`, `FX`, `Editor`, `Tests`
- Edit Mode and Play Mode tests for damage, ammo, reload, spawning, save data and mission progress
- Save progress and settings locally. No accounts, ads or purchases in this version.

## 8. How to work

Work in phases. A phase is finished only when its check passes.

| Phase | Build | Check |
|---|---|---|
| 0 | Look at my computer, list what is missing, give me install steps | Empty URP project builds an APK |
| 1 | Grey-box map, movement, portrait controls | I can move and look on my phone |
| 2 | One rifle with full feel, one enemy | Shooting feels good before anything else is added |
| 3 | All weapons, all enemies, cover AI | Ten-minute fight with no errors |
| 4 | Full mission and survival mode | Both can be finished from start to end |
| 5 | Final art, lighting, effects | Screenshots reviewed against section 5 |
| 6 | Sound, menus, settings, tutorial | A new player understands it with no help |
| 7 | Performance and bug fixing | All budgets in section 5 met |
| 8 | Signed AAB and Play Store files | Build is ready to upload |

Rules for every phase:

1. Write a short plan in `PLAN.md`, then build. Do not wait for my approval unless a choice costs money or cannot be undone.
2. After each change, compile in batch mode, read the log and fix every error and warning that you caused.
3. Run the tests. Render portrait screenshots at 1080x2400 from fixed cameras, open them, judge them honestly and fix what looks weak.
4. Build a development APK and give me the exact `adb install` command. Then give me a list of at most five things to test by hand.
5. Commit with a clear message and update `PROGRESS.md`, so a new session can continue from there.
6. Never say something works if you did not run it. Say what you could not test.
7. Do not leave TODOs, empty methods or fake buttons in a finished phase.
8. Give me terminal commands one at a time, each in its own block.

If time or quality forces a choice, protect them in this order: shooting feel, frame rate, controls, graphics, amount of content.

## 9. My reference images

1. Look in the project folder, the `references` folder and the images attached to this chat. Put the ones you can reach as files into `references/`. If some exist only in the chat, tell me which ones to save there.
2. Open every image. Work out from its content which scene it shows, because the file names may be random. Give each file a clear name.
3. Write `ART_GUIDE.md`: the main colours as hex values, sun angle and warmth, fog, materials, building shapes, uniforms and equipment, and the mood of each area.

| Image shows | Use it for |
|---|---|
| The whole base from a hill | Skyline, mountains, building shapes, menu background |
| Container yard, first person | The main target for how the game looks in play: hands, gun, light, cover |
| Inside the command building | Interior light, dust, desks, screens |
| Roof and radar dome | Roof fight, helicopter, smoke |
| Explosion and escape | Final run, effects, loading screen |
| Four soldiers | Enemy types: rifleman, rusher, sniper, heavy |
| A map from above | Mood only. Section 10 decides sizes and positions. |

- The images are references for real 3D work. Never paste one onto a flat plane and call it a scene. You may use them directly only for the menu background, loading screen and store pictures.
- If an image is missing, follow the text in this prompt and continue.
- If an image shows a real logo, a readable brand or something from a known game, leave that part out.
- In Phase 5, render the game from the same angle as each image, put both side by side in `Screenshots/compare/`, list the five biggest differences and fix them. Repeat at least three times.

## 10. Exact map

Units are metres. X is east, Z is north, Y is up. Positions are centres unless noted. The player moves from south to north. Generate the map from one data file, so that I can change numbers and rebuild.

| Area | X | Z | Notes |
|---|---|---|---|
| Forest entry | -40 to 40 | 0 to 35 | Player starts at (0, 0, 5). Pine trees, rocks, one patrol of 3 |
| Fence | -40 to 40 | 35 | 3 high, broken gap 3 wide at X -12 |
| Container yard | -35 to 35 | 35 to 85 | First big fight, 10 enemies in two groups. Also the survival map |
| Command building | -18 to 18 | 90 to 120 | Two floors, 4 high each, roof at Y 8 |
| Roof | -18 to 18 | 90 to 120 | Low wall 1.1 high. Radar dome radius 5 at (-10, 8, 112). Pad radius 6 at (9, 8, 103) |
| Escape ground | -30 to 30 | 120 to 165 | Helicopter lands at (0, 0, 152) |

Containers are 2.44 wide and 2.59 high. Rotation 0 means the long side runs east to west.

| No. | X | Z | Length | Rotation | Second one on top |
|---|---|---|---|---|---|
| 1 | -22 | 45 | 12.2 | 0 | Yes |
| 2 | 4 | 46 | 12.2 | 90 | No |
| 3 | 20 | 44 | 12.2 | 0 | No |
| 4 | -28 | 58 | 12.2 | 90 | No |
| 5 | -14 | 57 | 6.1 | 0 | No |
| 6 | -2 | 62 | 12.2 | 0 | No |
| 7 | 14 | 58 | 12.2 | 90 | Yes |
| 8 | 27 | 60 | 6.1 | 0 | No |
| 9 | -18 | 70 | 12.2 | 0 | No |
| 10 | 6 | 73 | 6.1 | 90 | No |
| 11 | 20 | 74 | 12.2 | 0 | Yes |
| 12 | -4 | 79 | 6.1 | 0 | No |

Command building:
- Main door 2.4 wide at (-6, 0, 90). East side door 1.2 wide at (18, 0, 105).
- Ground floor: entrance hall, corridor 3 wide running north, server room on the west side, office on the east side. 6 enemies.
- Upper floor: radar control room, where the engineer is found, and two small rooms. 4 enemies.
- Inside stairs in the north-east corner, going up to the roof. Outside metal stairs on the north wall, from the roof to the ground.

Rules for the map:
- Low cover is 1.1 high and high cover is at least 2. Place cover every 5 to 8 metres in fight areas.
- Every fight area has at least two routes, so the player can flank.
- No straight line of sight longer than 60 metres, except from the roof.
- Enemies never appear in view of the player or closer than 18 metres.
- Test that the NavMesh connects every area and that the player cannot get stuck or leave the map.

## Start now

Work through all phases in order without waiting for me. Stop only when you need an install, a login, a file from me, a purchase or a test on my real phone. When you stop, tell me the one thing to do next in simple English.

1. Check where you are running. If this is a cloud session with no Unity editor, tell me straight away and explain how to open this project in Claude Code on my own Windows computer.
2. Check Windows, disk space, RAM, graphics card, Git, Git LFS, Unity Hub, Unity editor, Android SDK and NDK, JDK and adb. Show me a short table of what is ready and what is missing.
3. Read all reference images and write `ART_GUIDE.md`.
4. The name is decided: Silent Radar. First mission: Last Signal.
5. Create the project, the folder structure, `CLAUDE.md` with these rules, `PLAN.md`, `PROGRESS.md` and `ASSETS.md`.
6. Build the empty APK, then continue to Phase 1.

## 11. Film look

Follow this in every art phase.

1. Opening: a 20 to 30 second real-time 3D cutscene. Helicopter over snowy mountains at dawn, the team inside, landing in the forest, then the camera moves smoothly into the player's eyes and play begins with no cut.
2. Short cutscenes of 5 to 10 seconds: finding the engineer, the helicopter being forced off the roof, and the final escape. Use Timeline and Cinemachine. The player can skip all of them.
3. Camera: real lens feel, slow controlled moves, light handheld movement, focus on one clear subject. Frame every shot for a portrait screen.
4. Light: one strong low sun, warm light against cold blue shadow, clear silhouettes, light beams through fog and dust. Light each area by hand and do not leave default Unity lighting anywhere.
5. Big moments: a container falls, a window wall breaks, the radar dome collapses, snow slides off the roof. Slow time briefly on the last enemy of each area.
6. Ending: the base explodes behind the helicopter, then the title appears over the mountains.
7. Characters need proper body and face models with motion-captured animation. Never ship box or capsule people. If you need a model or animation, give me the link and the folder to put it in.
8. Before finishing Phase 5, take 10 portrait screenshots. For each one ask: would this work as a store picture for a professional game? If not, fix it and take it again.
9. Keep the frame rate budget. If an effect is too heavy, bake it or replace it with a cheaper one that looks close.

## 12. Skills and tools

1. Before each phase, think deeply first: what does professional work look like here, what can go wrong, and which skill or tool would make the result better? Write the answer in PLAN.md in a few lines.
2. Check the skills, plugins and MCP servers you already have, and use the ones that fit.
3. If a skill is missing, create it in .claude/skills/<skill-name>/SKILL.md without asking. Give it a clear description of when to use it, exact steps, commands that you have tested, common mistakes and a final check. Put reusable scripts in the same folder.
4. Create these when their phase begins, not all at once: unity-batch-build, unity-scene-builder, portrait-shooter-controls, weapon-feel, enemy-ai, cinematic-lighting, cutscene-director, mobile-performance, visual-review, asset-licence-check.
5. When a problem takes more than two tries, research it in the official documentation, solve it, then save the lesson in the right skill.
6. If an MCP server would help, check who made it, its source code, recent updates and what access it needs. Tell the user in simple English what it does and give the install command. Wait for a yes before installing anything made by other people.
7. Never put passwords, API keys or the signing key in a skill, in CLAUDE.md or in Git.
8. Do not spend time making skills that the current phase does not need. The game comes first.
9. If a new skill does not load in this session, read its SKILL.md directly and follow it. Say if a restart is needed.

## 13. Portrait and landscape (added by the user on 2026-12-25)

This replaces every older rule that says portrait only.

Rotation
- Support portrait, landscape left and landscape right. Leave upside-down portrait off.
- When the phone turns, change the layout smoothly in under 0.3 seconds. Never restart the level, lose progress, drop a frame of input state or leave a button stuck as pressed.
- If the phone turns during a fight, pause for a moment and show "Tap to continue".
- Setting: Auto, Portrait only, Landscape only. Follow the phone's own rotation lock in Auto.

Two real layouts, not one stretched layout
- Portrait: action in the top 65% of the screen, thumb controls in the bottom 35%.
- Landscape: move stick at the lower left, fire and aim at the lower right, the other buttons in a curve around the fire button, the centre kept clear. Optional second fire button at the upper left.
- Both layouts for the main menu, HUD, pause, settings, loading, mission end and tutorial.
- The button size and position editor saves a separate layout for each direction.
- Every control stays inside the safe area, away from the camera hole, rounded corners and gesture bar. Every button is at least 48dp.

Camera
- Portrait: vertical field of view 75 to 80 degrees. Landscape: horizontal field of view about 80 to 90 degrees, with the vertical value calculated from the screen shape.
- Separate hands and weapon position for each direction. The gun never covers the target.
- Look speed and aim assist feel the same in both directions.
- Frame every cutscene for both directions, with the main subject always visible.

Performance
- Check draw calls, triangles and culling in both directions. The frame rate budget is the same.

Test before calling it finished
1. Screenshots of every screen and one fight at 1080x2400, 2400x1080, 1080x1920, 1920x1080, 1200x2000 and 2000x1200. Open every one and fix anything cut off, overlapping, too small, stretched or hidden.
2. Automatic tests that rotate the screen while moving, shooting, reloading, in a menu and in a cutscene.
3. Build the APK and give at most five things to test on the phone in both directions.
