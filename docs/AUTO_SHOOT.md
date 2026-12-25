# Auto shoot (from the user, 2026-12-25)

When the weapon is loaded and the player aims at an enemy, the gun fires by itself.

Setting "Auto shoot": **Off** (press the fire button), **When aiming** (default; aiming down sights with the crosshair on an enemy), **Always** (hip and aiming). Ask once in the tutorial with a short live example of each choice. Can be changed any time in the pause menu.

When it may fire
- The weapon is loaded, ready and not being swapped, reloaded or inspected.
- The crosshair is on an enemy who is alive, in clear view and within the weapon's useful range.
- Never through walls, at teammates, civilians, bodies, or enemies who are surrendering.
- Waits after the crosshair reaches the enemy: 0.12 s for most guns, 0.25 s for sniper rifles. The player can change this from 0 to 0.4.
- Stops at once when the crosshair leaves the enemy.

How each weapon fires
- Automatic guns: short controlled bursts at long range, continuous fire up close.
- Pistols and marksman rifles: single shots at a natural speed.
- Shotgun: only at close range.
- Sniper rifle: only while aiming down the scope and holding steady.

Protect the stealth game
- Off while no guard has noticed the player. Separate setting "Auto shoot while hidden", off by default.
- Never throws grenades, uses the knife or shoots cameras and barrels.

Auto reload: Off, When empty, When safe. "When safe" reloads if the magazine is below 30% and no enemy has been in view for 2 seconds. Firing, sprinting or swapping weapons can cancel a reload.

Controls and feedback
- The fire button always works, even when auto shoot is on.
- A small on/off button on the HUD that the player can move or hide in the layout editor, in portrait and landscape.
- The crosshair changes slightly when auto shoot is about to fire.

Fair play
- No extra damage, accuracy or range. Bullets still follow recoil and spread.
- Allowed in co-op. In future player-against-player modes, match auto shoot players with each other, or limit it to hip fire at close range.

Tests
- Every weapon with each setting, both directions, through glass, thin wood, fences, smoke and half cover.
- No shot while hidden, at teammates or through solid walls. Then a short phone test list.
