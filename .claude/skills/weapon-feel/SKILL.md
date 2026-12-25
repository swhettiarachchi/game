---
name: weapon-feel
description: Rifle feel in Silent Radar - recoil, spread, aiming, reload, muzzle flash, tracers, impacts, hit marker, gun sounds and vibration. Use when changing how a gun shoots, looks or sounds, or when adding a weapon.
---

# Weapon feel

Rules
- Balance values live in `WeaponSettings` (`Settings/Rifle.asset`). Never put a number for balance in code.
- Bullets leave from the middle of the screen, the tracer leaves from the muzzle.
- `Ammo` is plain C# and tested in Edit Mode. A reload with a round in the chamber gives one extra round and is faster.
- Recoil is an offset on the camera (`PlayerView.Kick`). Pulling down uses it up first, then it recovers.
- `RifleView` moves the gun only by code: place for each direction, aim, sprint, sway, bob, kick, reload, wall. Aiming puts the sight window in the middle in both directions.
- Effects are emitted from the shared particle systems of `ShotEffects`. Never create objects while playing.
- Sounds are made by `SoundMaker` (our own, no licence needed). They run again with `Map`.

- Auto shoot: `AutoTrigger` holds the rules (Edit Mode tests), `AutoShoot` looks along the crosshair and only sets `Rifle.AutoPull`. It never touches damage, spread or recoil. A new weapon needs its `style`, `autoDelay`, `autoRange` and `autoPause` in its settings asset.
- It fires only when the bullet itself would arrive: same ray, same layers. If bullets later pass thin wood or glass, change both together.
- It is quiet until `FightState.Alert`, never fires at `ITarget.Hostile == false`, and knows nothing about grenades, knife, cameras or barrels.
- A press of fire or a new sprint stops a reload only while rounds are left. An empty gun goes on, or running to cover would never end the reload.

Steps
1. Change the settings asset or the code, run `Map`, then `PlayTest` and `Test`.
2. Open the fight pictures in `Screenshots/rotation` in both directions: does the gun hide the target?
3. Feel, sound and vibration can only be judged on a phone. Say so.

## Common mistakes

- One shot per frame: at 30 FPS the gun becomes slower. Count time and fire as many as are due.
- `collider.name` or a new string each frame makes garbage.

- Tests that fire for long need full magazines first (`Ammo.Collect` and `Ammo.Reload`), or an automatic reload hides the shots.
- A stopped reload must bring the hand back smoothly, not in one frame.

## Final check

Fire, aim and reload tests pass in both directions and zero bytes are allocated while firing.
