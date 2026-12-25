---
name: realistic-soldier
description: The soldiers, the player's own hands and the rifle of Silent Radar - body, uniform, grip, posture, moves and close-up checks. Use when changing or adding a person, a rifle, a pose or an animation, or when a soldier looks fake, leans, or his hands miss the gun.
---

# Realistic soldier

| Part | File |
|---|---|
| Body, avatar, uniforms, red sleeve lines | `Editor/OperatorImport.cs`, maps from `tools/pack-operator.ps1` |
| Rifle parts and places (grip, front, sight, muzzle) | `Editor/RifleModel.cs` |
| Finger pose, hands on the gun | `Editor/Grip.cs` |
| Moves without lean, controller, tags | `Editor/SoldierMoves.cs` |
| Dressing, levels of detail, hand rig | `Editor/Soldiers.cs`, in play `Art/HandLock.cs` |
| Player's hands | `Editor/Hands.cs`, `Gear.Rifle` |

Rules
- One skeleton for body and moves (`mixamorig`). A move made for another skeleton leans.
- Never pose the body by code. Hands are the exception: they are locked to the rifle by Animation Rigging. State tag `aim` = sight goes to the right eye, tag `free hand` = left hand is released.
- Red lines are dyed into the cloth picture, never added as an object.
- No night tubes by day: they hang where he looks through the sight.

Steps
1. `tools/unity.ps1 -Action Operator` (body, rifle, moves; 100 s). Only the moves: `-Action Moves`. Then `Map` for the mission.
2. `CHECK=moves SIDE=Ally` and `CHECK=details` with `-Action SoldierCheck`: pictures in `Screenshots/soldier`, numbers in `Logs/unity-soldiercheck.log`.
3. Open the pictures. Look at fingers, wrists, sight and eye, stock, boots, the vertical line.
4. `-Action PlayTest -Filter Game.Tests.SoldierTests`: every upright move under 3 degrees sideways, hands on the rifle.

## Mistakes already made
- Cloth that shines like varnished wood: the metal map was full. Look at the metal channel before blaming the light.
- All pictures show the same pose, or hands float: adding parts resets bones. Call `Soldiers.Repose` last.
- Correcting lean too weakly: Unity keeps the middle of the body still, so the hips turn back. Measure again after each pass.
- The left hand cannot reach: move `RifleModel.Front` nearer, do not stretch the arm.
- `WaitForEndOfFrame` never comes in batch mode. Wait one more frame.

## Final check
No fault left in both picture sheets at full size, SoldierTests pass, frame rate measured with ten soldiers in view.
