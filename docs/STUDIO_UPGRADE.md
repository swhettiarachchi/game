# Silent Radar: studio upgrade

Raise Silent Radar to the level of a professional studio game. Keep everything that already works. This file adds to the main prompt. Where the two disagree, this file wins.

**The feeling I want:** the tension of old tactical infiltration games such as Project I.G.I., where you study a base, choose your own way in and one mistake wakes everyone. When it goes loud, the gunfights should feel as fast and solid as Call of Duty. The story should play like a film.

Take ideas and feelings only. Do not copy any name, character, story, map, logo, sound, interface or asset from those games or any other.

## 1. Think and research first

You have web access. Before you write code:

1. Read reviews and player opinions of Project I.G.I., I.G.I.-2, Call of Duty campaigns, Call of Duty: Mobile, and the best mobile shooters. Read official Unity documentation for every system you plan to use.
2. Write `DESIGN.md`: what players loved, what they hated, and what we will do about each point. Give a source link for each finding.
3. Look at the current project and write what is good, what is weak and what must be rebuilt.
4. Think deeply about each system in this file: how it feels, how it can fail, and how to test it.
5. Update `PLAN.md`, then start building without waiting for me.

Start from these known lessons:

| Old problem or strength | What we do |
|---|---|
| Players loved scouting with binoculars and a live map | Make scouting a real system that changes the mission |
| Players loved choosing their own route | At least three ways into every base |
| No save during a mission frustrated many players | Automatic checkpoints, plus limited manual saves on normal difficulty |
| Enemy AI was often called weak | AI is a main feature, with its own tests |
| Enemies could shoot through walls unfairly | Enemies need a clear line of sight. Bullets pass only through thin wood and metal, for both sides |
| Missing multiplayer was criticised | Co-op online, added after the offline game is excellent |

## 2. Balance of the game

- About 60% infiltration and 40% action. The player can finish most areas silently, loudly or with a mix.
- Going loud is a choice with a price, not an instant failure. Only one short section in the whole game may fail on detection.
- Three difficulty levels: Story, Operator, Ghost.
- Missions last 12 to 20 minutes, with checkpoints every 2 to 4 minutes, so they fit phone play.

## 3. Infiltration systems

**Scouting**
- Binoculars with zoom, distance and night vision. Mark guards, cameras, alarms and doors. Marks stay on the map.
- Field tablet with a satellite view of the base, objectives, patrol paths you have seen, and a place to draw your route.

**Detection**
- Guards see by distance, light, stance and movement. They hear footsteps by surface, gunshots, broken glass, doors and falling bodies.
- Clear states: calm, curious, searching, alarmed, returning. Show each one with body language and voice first, and a small edge marker second.
- Guards notice open doors, missing partners, bodies and disabled cameras. They check in by radio. A missed check-in sends a patrol.
- Alarm buttons are real objects that a guard must reach. The player can stop the guard or cut the power first.

**Tools**
- Security cameras, floodlights, alarm boxes, fuse boxes and computers to disable
- Lockpick and hacking as two short touch minigames, under 8 seconds, with no pause in the world
- Zip lines, ladders, roof hatches, fence cutting, vents, vehicles to hide behind
- Silent takedown from behind, moving bodies, distraction items, suppressed weapons with limited durability

**Health**
- Health is split into four parts. Only the current part refills by itself. Medical kits restore the rest.

## 4. Weapons

- Carry one main weapon, one secondary, one sidearm, a knife and two types of equipment.
- **Change weapons at any time in the field:** quick swap button, hold for a weapon wheel, and pick up any weapon an enemy drops. Slow time slightly while the wheel is open in offline play.
- 12 weapons with invented names: 3 assault rifles, 2 submachine guns, 2 sniper rifles, 1 marksman rifle, 1 shotgun, 1 light machine gun, 2 pistols.
- **Workbench:** muzzle, barrel, sight, underbarrel, magazine, stock, grip. Choose up to five parts per weapon. Every part has a benefit and a cost. Show the gun in 3D, let me turn it with a finger, and show the change in each value.
- Unlock parts by playing. Never sell power for money.
- Shooting range to test every build before a mission.
- Each gun needs its own recoil pattern, sound, reload, weight and inspect animation. Switching must feel different for a pistol and a machine gun.

## 5. Story campaign

An original thriller in a fictional northern country. Improve it, but keep it simple, human and easy to follow.

**Main people**
- **Kade Voss**, the player. A calm recovery specialist who once left a teammate behind.
- **Mira Solen**, voice on the radio. An analyst who begins to doubt her own agency.
- **Ivo Rask**, the missing radar engineer. He sent the last signal on purpose.
- **Commander Hale**, the man who sends you in, and who is hiding why.

| Mission | Name | Place and time | Main idea |
|---|---|---|---|
| 1 | Last Signal | Radar base, dawn, snow | Find Ivo. Learn that the base was attacked from inside |
| 2 | Dead Freight | Moving cargo train, blizzard | Follow the stolen signal equipment along the train |
| 3 | Low Tide | Harbour, night, rain | Pure infiltration. Copy the shipping records and leave no trace |
| 4 | Glass House | Mountain mansion, evening party | Enter unseen, record a meeting, learn that Hale is involved |
| 5 | Blackout | City power station, night | The city goes dark. Fight and sneak with night vision |
| 6 | Clear Sky | Return to the rebuilt radar base, sunrise | Stop the final signal. One choice changes the ending |

- Tell the story through play, radio talk, found recordings and short cutscenes. No long text screens.
- Each mission has one moment that players will want to record and share.
- Two endings. Neither depends on a hidden trick.
- English voice lines with subtitles in English and Sinhala. Use real voice actors or voices with a clear commercial licence. Until then, use subtitles with simple placeholder sound.

Build Mission 1 to finished quality before starting Mission 2. Mission 1 uses the exact map in the main prompt, with these additions: a scouting hill south-west of the fence, a drainage tunnel into the yard, a cable route onto the command building roof, a camera network with a control room, two alarm buttons and one power room.

## 6. Film quality

- Move from cutscene to play with no loading or hard cut wherever possible.
- Give every scene a clear subject, a light source with a reason, and foreground, middle and background.
- Use facial animation, eye contact, breathing and weight in the characters. A still face breaks the scene.
- Mix sound like a film: near silence before contact, a deep impact, then ringing, then music.
- Interactive music with four layers: hidden, suspicion, hunted, combat. It follows the guards' state.
- Frame every cutscene for portrait and landscape.

## 7. Graphics

- One finished "beauty corner" first: a 20 by 20 metre part of the yard at final quality, running on my phone. Use it as the standard for the whole game.
- PBR materials with wear, snow build-up, wet surfaces and decals. No repeated textures that the eye can catch.
- Baked global light with light probes, one real-time shadowed sun or moon, reflection probes, volumetric-looking fog made with cheap layers.
- Snow that moves with the wind and shows footprints, breath, sparks, smoke that catches light, glass that breaks, wood and thin metal that splinter.
- High-detail hands, sleeves and weapons.
- Ultra, High, Medium and Low settings. Keep the frame rate budget of the main prompt on Medium.
- Compare with my reference images at each art review and fix the five biggest differences.

## 8. Offline and online

**Offline comes first.** The full campaign, survival mode, workbench and shooting range must work in flight mode, with no login. Online features must never block them.

**Online version 1**
- Co-op for 2 to 4 friends: survival mode and special versions of campaign maps, with a room code and quick match
- Leaderboards, daily challenge, achievements, optional cloud save
- Use Netcode for GameObjects with Unity's Multiplayer Services (Relay and Lobby). One player hosts, so no paid game server is needed at the start.
- Reconnect after a short drop, clear connection quality, and a clean return to the menu if the host leaves
- Quick messages and pings only. No open text or voice chat, so the game is safer and simpler to approve.
- Report and block for player names

**Online version 2, only after version 1 has real players**
- 4 against 4: team fight, capture points, and an attack and defend mode with no respawn
- Needs a server that decides the result, client prediction, lag compensation, dedicated servers, matchmaking and cheat protection
- Unity stopped its own game server hosting in 2026, so compare current hosting providers, and show me the monthly cost for 100, 1,000 and 10,000 players before building anything

**Rules**
- Keep game logic separate from networking from now on: input, simulation, presentation.
- Before adding any service, check the current price, free limit and terms on the official page. Tell me the cost and wait for my yes.
- Collect only the data we need. Write the privacy policy and the Google Play data safety answers to match.

## 9. Work like a studio

Before each phase ends, review the build once from each of these views and write honest notes in `REVIEW.md`:

1. Game director: is it exciting, clear and worth telling a friend about?
2. Level designer: are there three real routes, and does each one feel different?
3. Combat designer: does every weapon feel good in the first five seconds?
4. AI engineer: do guards look smart and fair?
5. Art director: does every screenshot look like one game?
6. Sound designer: can I understand the situation with my eyes closed?
7. Performance engineer: does it hold its budgets for 30 minutes without overheating?
8. New player: do I know what to do without reading?

Fix the three worst problems, then review again.

**Automatic tests:** guard sight and hearing, alarm chain, no shots through walls, each mission finished silently and loudly by a test bot, save and load at every checkpoint, all weapon parts, rotation during play, flight mode, and two clients with 200 ms delay and 5% packet loss.

## 10. Order of work

| Step | Build | Move on only when |
|---|---|---|
| A | Research, `DESIGN.md`, project review | Design and plan are complete |
| B | Feel test: one room, one rifle, one guard | Moving, aiming, shooting and hiding all feel good on my phone |
| C | Guard senses, alarms, cameras, tablet, binoculars | A small test base works silently and loudly |
| D | Beauty corner | It looks finished and holds the frame rate |
| E | Mission 1 complete, with cutscenes, sound and tutorial | A new player finishes it and wants Mission 2 |
| F | All weapons, workbench, shooting range | Every weapon has a reason to exist |
| G | Survival mode, menus, settings, saves, store files | **Release 1: offline game with Mission 1 and survival** |
| H | Online version 1 | Four players finish a co-op game on mobile data |
| I | Missions 2 to 6, one at a time | Each one meets the standard of Mission 1 |
| J | Online version 2 | Player numbers and server cost make sense |

- Release after step G, learn from real players, then continue.
- Do not start many systems at once. One finished system is worth more than five half-finished ones.
- If something is beyond what we can do well, tell me honestly and offer the best smaller version.
- Say clearly what you tested, what you did not test, and what needs my phone or my eyes.

## Start now

1. Commit the current project to Git and create a branch named `studio-upgrade`.
2. Save this file in the project and link to it from `CLAUDE.md`.
3. Do step A, show me a short summary in simple English, and continue to step B without waiting.
4. Stop only for a purchase, a login, a licence, a third-party install, a file from me or a phone test.
