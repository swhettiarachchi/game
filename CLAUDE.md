# Silent Radar

First-person shooter for Android. SCREEN_ORIENTATION = portrait and landscape. Unity 6.3 LTS (6000.3.31f1), URP, C#. Solo developer on Windows 10.
Read `PROGRESS.md` first, then `PLAN.md`. The full brief is `docs/BRIEF.md`; its sections 1 to 13 are binding. The studio upgrade is `docs/STUDIO_UPGRADE.md`: it adds to the brief, and where they disagree, the upgrade wins. Work through its steps A to J in order. Auto shoot is in `docs/AUTO_SHOOT.md`. **The newest plan is `docs/LIFE_AND_FLIGHT.md` (one connected game: ground war, air war, My Base, character, My Log). Where files disagree, it wins. Work in the order of its section 7.**
These rules override the Claude Code Game Studios template in `.claude/`, including its "ask before every write" rule.

## Realism first (rule from the user, 2026-12-25, wins over everything below)

**Now: `docs/FULL_CHECK_BRIEF.md` (whole game check, progress in `BROKEN.md`), with `docs/SOLDIER_BRIEF.md` as its most serious part.** `docs/REALISM_BRIEF.md` is the current work. No new features until the user says yes to the finished corner. Keep gameplay code, replace the art.
- Visible art is never built from cubes, cylinders or code. Only scanned or professionally made assets with a checked licence in `ASSETS.md`.
- Interface pictures are renders of our real 3D models. Thin white icons, one serious condensed font, one red accent.
- One 15 by 15 metre corner first. Show it and wait for a yes before the rest of the map.
- It is finished when it looks real, not when the code works. Use the `realism-check` skill.
- The unfinished helicopter door gunner is on branch `parked-door-gunner`.

## Identity (decided by the user; do not suggest other names)

- Game, app name and title screen: **Silent Radar**. First mission: **Last Signal**.
- Package name: `com.silentradar.game`. Unity company name: `Silent Radar`.
- Do not connect this game to any company or other project of the user, in files, credits, metadata or store text.
- Story: the mountain radar base went silent at 04:12. The missing engineer sent one last signal before the line went dead. A four-person Aurora Unit team enters at dawn to find the engineer and escape before the base is destroyed.
- Title logo: clean, wide, white capital letters over the snowy mountains, with one thin red radar sweep behind the letters. No other decoration.
- Before Phase 8: check the name again on Google Play, the App Store, Steam and trademark databases. Tell the user if anything is too close.

## Rules for every phase

1. Write a short plan in `PLAN.md`, then build. Wait for approval only if a choice costs money or cannot be undone.
2. After each change, compile in batch mode, read the log, and fix every error and warning we caused.
3. Run the tests. Render screenshots from fixed cameras in portrait and landscape (section 13 lists the six sizes), open them, judge them honestly, fix what is weak.
4. Build a development APK, give the exact `adb install` command and at most five things to test by hand.
5. Commit with a clear message and update `PROGRESS.md`.
6. Never say something works if it was not run. Say what could not be tested.
7. No TODOs, empty methods or fake buttons in a finished phase.
8. Give the user terminal commands one at a time, each in its own block, in simple English.

If time or quality forces a choice, protect in this order: shooting feel, frame rate, controls, graphics, amount of content.

## Interface style (rule from the user, 2026-12-25)

The UI/UX always looks real-world, never like a cartoon. People, guns, grenades and rounds in icons are pictures of our own 3D models with real light (`Editor/IconStudio.cs`). Other signs are thin and precise, like on real instruments. Muted colours, one red accent, no bubbly shapes. Learn clarity and grouping from professional shooters; copy nothing.

## Legal

- Everything is original. Nothing from Call of Duty or any other game. No real gun brands.
- CC0 or commercial-use assets only, recorded in `ASSETS.md`. Use the `asset-licence-check` skill. Unclear licence means do not use it.

## Team and aircraft (rules from the user, 2026-12-25)

- The team is **Aurora Unit**, fictional and international. Never use real units, "SEAL", the trident or real emblems. Say "special operations style discipline".
- Two outfits, same people: rescue uniform (My Base, daily life, rescue) and combat uniform (battles). White, dark grey, one red sleeve line.
- White and red helicopter: rescue only, never armed. Battles: dark grey helicopter and dark grey jet. White jet: travel only.
- No cross symbols and no unreadable text on anything. A plain red line and our own emblem.
- English only in the first release. No Sinhala in the game. Prepare text for translation.
- Captain Claire Bennett (commander, guide), Lieutenant Noor Halden (pilot).

## Technical rules

- Scenes, prefabs, lighting and builds are made by editor scripts that can run again. Never hand-edit `.unity`, `.prefab` or `.meta` files.
- Build and test through `tools/unity.ps1` (skill `unity-batch-build`).
- The map comes from `design/map/base_map.source.json`. After a change run `node tools/map-build.js`; every rule must pass. Never edit `base_map.json` by hand.
- Small components, assembly definitions, events between systems, balance values in ScriptableObjects, zero bytes allocated per frame in play.
- Budgets on a 6 GB phone: 60 FPS medium, never under 30 on low, 150 draw calls, 300,000 triangles, 350 MB textures (ASTC), 300 MB download.

## Sections 11 (film look) and 12 (skills and tools)

Full text in `docs/BRIEF.md`. Follow section 11 in every art phase and section 12 always. Main points:
- Real-time cutscenes with Timeline and Cinemachine, framed for portrait and landscape, all skippable. No box or capsule people in a shipped build.
- One low sun, warm light against cold shadow. No default Unity lighting anywhere.
- Ten portrait screenshots must pass the "store picture" question before Phase 5 ends.
- Think before each phase and write it in `PLAN.md`. Create a missing skill only when its phase begins.
- After two failed tries, research official docs and save the lesson in the right skill.
- Get a yes before installing anything made by other people, including MCP servers.
- Never put passwords, API keys or the signing key in a skill, this file or Git.

## Skills for all work (rules from the user, 2026-12-25)

1. Before every task, check the skills list and `.claude/skills`. If a skill fits, load it, follow it fully, and tell the user in one line which one is used.
2. If no skill fits and the work will come again, create `.claude/skills/<skill-name>/SKILL.md` without asking: when to use it, exact steps, tested commands, common mistakes, final check.
3. Think and research official documentation before writing a skill. Test it on real work here before relying on it.
4. Studio upgrade skills, created when their step begins. A: game-research. B: weapon-feel, touch-controls (ours is `portrait-shooter-controls`), unity-batch-build. C: guard-senses (improve `enemy-ai`), alarm-network, scouting-tools, mission-test-bot. D: beauty-corner, cinematic-lighting, mobile-performance. E: level-design, story-and-dialogue, cutscene-director, adaptive-music. F: weapon-workbench. G: play-store-release. H: online-coop, network-test. Every step: visual-review, studio-review, asset-licence-check.
5. If one exists under another name, improve it. No duplicates.
6. When something fails twice, find the real cause, fix it, and add the lesson to the right skill.
7. Subagents may do separate jobs (research, testing, review). Never let two of them change the same Unity scene at the same time.
8. For skills, plugins or MCP servers made by other people: check the maker, the source code and the access they need, explain it in simple English, and wait for a yes.
9. If a new skill does not load, read its SKILL.md directly and follow it.

## Section 13 (portrait and landscape)

Full text in `docs/BRIEF.md`. Every screen, button, camera and cutscene is made for both directions from the start.
- Read the screen through `ScreenInfo`, never `Screen.width`, so tests can turn the phone.
- Every HUD or menu rect gets a `TwoWayRect` with one place for each direction.
- A new action (fire, reload, cutscene) also gets a rotation test in the phase that adds it.

## This PC

8 GB RAM, 2-core CPU, Intel UHD 610. C: is nearly full; Unity and its caches go on E:. Run long Unity jobs in the background, one at a time.

## Unity permissions (given by the user on 2026-12-24)

Do all Unity work yourself. Do not ask the user to click in Unity if code or a command can do it.

Allowed without asking, for this project only:
- Find and run Unity Hub and the editor; open, close and restart the editor for this project.
- Create and change scenes, prefabs, materials, lighting, animations, scripts and project settings.
- Install official Unity packages from the Unity Package Manager.
- Run Play Mode, tests, light baking, screenshots and Android builds.
- Install the test APK on the user's phone with adb when it is connected.

How to work:
1. Use the command line (`-batchmode`, `-executeMethod`, `-logFile`) and editor scripts for everything. Read the log after every run and fix the errors.
2. Batch mode fails while this project is open in the editor. Check first. Save open work, close only this project's editor, run, then reopen it if the user needs to see the result.
3. If live control of the editor would help, suggest one trusted Unity MCP server. Check its maker, source and recent updates, explain its access in simple English, and wait for a yes.
4. Commit before every big change.

Ask first before:
- Paying for anything, or accepting a licence or terms.
- Signing in or needing a password. The user types it.
- Deleting or changing files outside this project folder.
- Uploading or publishing anything to Google Play.

If something needs the user's hand, give one step at a time in simple English with the exact button name.
