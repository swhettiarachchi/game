# Design

Silent Radar: about 60% infiltration, 40% action. Full text of the wishes: `docs/STUDIO_UPGRADE.md`. Research done on 2026-12-25. We take ideas and feelings only, never names, maps, sounds or art.

## What players loved, what they hated, what we do

### Project I.G.I. (2000)

| Finding | Source | We do |
|---|---|---|
| Loved: large outdoor places and strong sound | [Wikipedia, quoting GameSpot](https://en.wikipedia.org/wiki/Project_I.G.I.) | Wide yard and hills around every base. Sound tells where danger is |
| Loved: the open areas and more than one way to finish a task | [Player reviews on GOG](https://www.gog.com/en/game/i_g_i_2_covert_strike) | Three real ways into every base, tested by a bot |
| Had a map that tracks patrols and cameras | [Cubed3](https://www.cubed3.com/games/reviews/pc/project-i-g-i-im-going-in) | Tablet and binoculars. Only what the player has seen is shown, so scouting is worth doing |
| Hated: no saving in a mission, a long quiet run lost to one shot | [Cubed3](https://www.cubed3.com/games/reviews/pc/project-i-g-i-im-going-in), [Wikipedia](https://en.wikipedia.org/wiki/Project_I.G.I.) | Checkpoint every 2 to 4 minutes, a few own saves on Operator |
| Hated: guards do not react when a friend dies beside them | [Cubed3](https://www.cubed3.com/games/reviews/pc/project-i-g-i-im-going-in) | A guard who sees or hears a friend fall always reacts. Automatic test |
| Hated: shot within about two seconds of the first step | [Cubed3](https://www.cubed3.com/games/reviews/pc/project-i-g-i-im-going-in) | Noticing takes time, the first bullet always misses |
| Hated: enemies come back without end | [Cubed3](https://www.cubed3.com/games/reviews/pc/project-i-g-i-im-going-in) | Help is a fixed number of guards who live in a real place |
| Hated: indoors gives no way to plan | [Cubed3](https://www.cubed3.com/games/reviews/pc/project-i-g-i-im-going-in) | Windows, vents, sounds through doors and camera screens show what is inside |

### I.G.I.-2 (2003)

| Finding | Source | We do |
|---|---|---|
| Loved: a live map of guards and cameras to plan with, several routes | [VideoGamer](https://www.videogamer.com/reviews/igi-2-covert-strike-review) | Same feeling, but marks must be earned by looking |
| Loved: an alarm brings about ten men once, not a stream | [WorthPlaying](https://worthplaying.com/article/2003/4/19/reviews/9538-pc-review-igi2-covert-strike/) | Fixed groups, already in our game (7 groups, 30 men) |
| Loved: different footsteps on each ground | [WorthPlaying](https://worthplaying.com/article/2003/4/19/reviews/9538-pc-review-igi2-covert-strike/) | Built: snow, rock, concrete, metal, wood. Guards will hear them differently |
| Hated: perfect aim at any distance | [GOG players](https://www.gog.com/en/game/i_g_i_2_covert_strike), [VideoGamer](https://www.videogamer.com/reviews/igi-2-covert-strike-review) | Aim gets worse with distance and with the player's speed. Tested |
| Hated: guards walk through a door one after another, ignore a broken camera | [VideoGamer](https://www.videogamer.com/reviews/igi-2-covert-strike-review) | Doorways are cover on both sides. A broken camera is a clue (step C) |
| Hated: few saves and stealth that forces trial and error | [GOG players](https://www.gog.com/en/game/i_g_i_2_covert_strike) | Being seen has steps, and the player can escape and hide again |
| Hated: weak sound of the silenced gun | [WorthPlaying](https://worthplaying.com/article/2003/4/19/reviews/9538-pc-review-igi2-covert-strike/) | A quiet shot still needs a low thump |

### Call of Duty campaigns

| Finding | Source | We do |
|---|---|---|
| Loved in "All Ghillied Up": the patrol walks past while you lie still | [Kotaku](https://kotaku.com/what-modern-warfares-all-ghillied-up-got-right-1649797510) | One such moment in every mission |
| Loved: clear instructions with a reason, and the game answers when you try something else | [Kotaku](https://kotaku.com/what-modern-warfares-all-ghillied-up-got-right-1649797510) | Mira says why, never only what. She comments on the player's own way |
| The tension comes from the story, not from a separate stealth level | [Kotaku](https://kotaku.com/how-modern-warfares-all-ghillied-up-was-made-1838858026) | Quiet parts carry the story |

### Mobile shooters

| Finding | Source | We do |
|---|---|---|
| Loved: a simple mode that fires by itself, and a manual one | [DualShockers](https://www.dualshockers.com/call-of-duty-mobile-review/) | Auto shoot: off, when aiming, always. Built |
| Hated: auto fire is late and weak against moving targets | [148Apps](https://www.148apps.com/news/call-of-duty-mobile-first-impressions) | 0.12 s, can be set to zero |
| Hated: aiming far away with a thumb is imprecise | [TechRadar](https://www.techradar.com/gaming/call-of-duty-warzone-mobile-review) | Most fights between 8 and 40 m. Aim help. Bursts far away |
| Hated: heat, empty battery, low settings that spoil the picture | [TechRadar](https://www.techradar.com/gaming/call-of-duty-warzone-mobile-review) | Low level designed by hand, 30 FPS cap there, heat measured |
| Hated: enemy sounds cannot be heard on a phone speaker | [TechRadar](https://www.techradar.com/gaming/call-of-duty-warzone-mobile-review) | Every important sound also has a small mark at the edge |
| Hated: paying to get guns early | [DualShockers](https://www.dualshockers.com/call-of-duty-mobile-review/) | Power is never sold |

### Fair stealth, from people who made it

| Lesson | Source | We do |
|---|---|---|
| Noticing builds up over time. Eyes check several body parts, and how many must be visible depends on the stance | [Splinter Cell: Blacklist](https://gamedeveloper.com/design/bringing-balance-to-stealth-ai-in-splinter-cell-blacklist) | Six points of the body, faster when near, lit, standing and moving |
| Sound travels through doors, not through walls | same | Distance along the walking path |
| Hearing is weaker when the guard is not on the screen | same | Yes, on Story and Operator |
| A change matters only while it is fresh: a lamp out 5 seconds ago, not 5 minutes | same | Doors, lamps and cameras remember when they changed |
| An alarmed guard does not simply become calm again | same | He returns to his post but stays careful |
| Instant failure is a punishment, not tension | [PC Gamer interview](https://www.pcgamer.com/splinter-cell-blacklist-game-director-talks-stealth-goggles-abusive-insta-fail-missions) | One short section in the whole game at most |

Pages we could not open: GameSpot, GameRevolution, MobyGames, Gamezebo and GamesBeat refused. Their opinions above come second-hand from Wikipedia. Few pages describe how binoculars felt, so that part is our own idea and needs a player's test.

## How each system feels, how it fails, how we test it

| System | It should feel | It fails when | Test |
|---|---|---|---|
| Move and hide | Quick, quiet, certain | The player thinks he is hidden and is not | Bot stands behind each cover height; guard must not see him |
| Rifle | Heavy, exact, loud | Recoil fights the thumb | Rate, spread, both directions, then the phone |
| Auto shoot | Helps, never decides | It gives a hidden player away | Built, 10 scene tests |
| Guard senses | Fair, readable before it is dangerous | He sees through walls or forgets a dead friend | Times for near, far, dark, crouched |
| Alarm | A place on the map that I can stop | Alarm is only a timer | Chain with power cut, button blocked, missed radio check |
| Scouting | I made a plan and it worked | The map shows everything for free | Marks only for things seen |
| Health in four parts | Mistakes cost something | Players hide and wait | Only the current part refills |
| Weapons and workbench | Each gun has a reason | One best gun | Table of time to kill at 10, 25, 50 m |
| Story | I care about Ivo | Long talk stops the play | Every line under 8 seconds |
| Co-op | We did it together | Host leaves, all is lost | Two clients, 200 ms delay, 5% loss |

## Unity decisions from the official pages

- The GPU Resident Drawer does [not work with OpenGL ES](https://docs.unity.com/en-us/engine/6000.3/manual/analysis/graphics-performance-profiling/in-urp/reduce-draw-calls-urp/reduce-rendering-work-on-cpu/gpu-resident-drawer). The test phone uses OpenGL ES, so we keep joining shapes ourselves.
- A path search runs [at once and can hurt the frame](https://docs.unity.com/en-us/engine/6000.3/script-reference/unityengine/ai/navmesh/calculatepath). At most two each frame. A half path also counts as success, so the end must be checked.
- [Cinemachine](https://docs.unity3d.com/Packages/com.unity.cinemachine@3.1/manual/index.html) for cameras and [Timeline](https://docs.unity3d.com/Packages/com.unity.timeline@1.8/manual/index.html) for scenes, in step E.
- Online cost, read from search results only, check the [price page](https://unity.com/products/gaming-services/pricing) again before step H: Lobby is free under fair use, Relay has a free amount of traffic and costs money above it. Nothing is switched on without the user's yes.
