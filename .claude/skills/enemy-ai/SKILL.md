---
name: enemy-ai
description: Enemy soldiers in Silent Radar - sight, hearing, cover, flanking, bursts, fair accuracy, squad limits, animation and death. Use when changing how enemies think, move or shoot, or when adding an enemy type.
---

# Enemy AI

Rules
- Values live in `EnemySettings` (`Settings/Rifleman.asset`).
- An enemy may only use what it sees (cone and ray), hears (`Noise`) or is told by the squad after a delay.
- Every bullet is a ray from the enemy's eyes. Walls and friends stop it. The first bullet of a burst always misses. `EnemyAim` holds the maths and is tested.
- `Squad`: all groups together have two shooters. It shares cover places so two never take the same, and switches `FightState`.
- Come from different sides: `Squad.FreeSide` gives each enemy the side of the player with the fewest friends; `EnemySettings.flanking` is how strongly he follows it.
- Far groups sleep (`wakeArea`) and wake one by one, never in view. Places are in `Soldiers.Posts`, groups in `CombatBuilder.GroupPlan`.
- Rooms use `Rifleman in rooms`. Both sides of every doorway in `MapBuilder.Doors` are cover.
- Cover places are found when the map is built (`CoverFinder`) and checked again with rays before use.
- Think every 0.15 s with a different start for each enemy, never all in one frame.
- Real speed of an animation comes from the clip, so feet do not slide.

Steps
1. Change code or settings, run `Map`, then `PlayTest`.
2. `CombatTests` must pass: wall, first bullet, hearing, cover, death, no garbage.

## Common mistakes

- Low cover alone is not enough: containers block the shot from most barriers. Corners of high cover give most of the good places.
- Dressing a soldier in the editor (adding parts, saving meshes) puts most bones back in the T-pose. `Soldiers.Repose` writes the poses again; call it before measuring and before saving.
- A test that waits for a picture must wait one more frame: the texture shows the frame before.
- Tests that walk past enemies start a fight. Switch every `Squad` off in tests that are about something else.
- Hiding must be tested: put the player behind each cover height and check `ITarget.Notice` while a guard walks past (`FeelRoomTests`). A crouched head at 1.1 m is not hidden by 1.1 m cover.
- `Scenery.Cargo` only draws. `MapBuilder.CargoSolids` makes the colliders. A new scene needs both, or eyes and bullets go through.
- A ray that starts inside a collider does not hit it, but a friend in front does.

## Final check

Fight tests pass. Difficulty needs a real player: ask the user.
