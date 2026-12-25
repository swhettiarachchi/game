# How the new parts join the game we have

Plan: `docs/LIFE_AND_FLIGHT.md`. Rule: one player, one save, one weapon system, one health system, one map system, one menu style.

## What exists on 2026-12-25

| Part | State | Weak |
|---|---|---|
| Player: walk, run, crouch, slide, vault, jump, touch, both directions | Works, tested | Feel never judged by the user |
| Rifle, pistol, grenade, auto shoot, auto reload | Works, tested | Other guns are missing |
| Guards: see, hear, call, cover, flank | Works, 30 in the mission | No surrender, no other types |
| Training room (`FeelRoom`) | New look, new buttons, layout editor | Long walls still plain |
| Mission map (`LastSignal`) | Can be walked from forest to landing field, with goals | Old light and materials, over the draw call budget in the forest and at the escape |
| Pause menu and settings | Works | No main menu, no mission end |
| Settings on the phone (`PlayerPrefs`) | Works | There is no game save yet: no progress is kept |
| Helicopters | Two models that hang in the air | Cannot be entered |
| Allies | Stand and aim | No names, no speech, no orders |

"Two taps to a fight" is true today, because the app starts in the training room. It must stay true when My Base becomes the home: main menu, then "Play".

There are no old saves. The first save file gets a version number from the start, so later versions can always read it.

## Where each new part joins

| New part | Joins | How |
|---|---|---|
| Door gunner | `PlayerMotor`, `Rifle`, `PlayerHealth`, `Squad` | New assembly `Game.Air`. While riding, `PlayerMotor` and the hand weapon sleep and the body is carried by the seat. The same `PlayerView`, touch controls, targets, hit areas, effects and health go on. Getting out wakes them again: nothing is copied, so ammunition and health cannot change |
| Air gun | `HitArea`, `ShotEffects`, `Noise`, `ShootingChoice`, `AutoTrigger` | Same hits and the same auto shoot rules, with heat in place of magazines |
| Enemies answer | `EnemyBrain`, `Squad` | They already aim at the player's place. Riding only changes where that is and how easy it is to hit |
| Goals | `GoalTrack` | New steps for "take the helicopter", "clear the yard", "land" |
| Buttons in the air | `TwoWayRect`, `HudButtons`, layout editor | Own group of buttons for the air; ground buttons are hidden, not removed |
| Player as pilot (step 3) | The same `Game.Air` craft | Another driver for the same body: route now, thumb later |
| My Base (step 4) | Its own scene, same player, same menus, same materials | Mission board loads the mission; the armoury is the training room |
| Save (step 4) | One file, `version`, written to a second file first and then swapped | Habits, log, choices, unlocks |
| My Log (step 5) | The save above, photos in the app's own folder | No second diary |
| Conversations (step 6) | Save (memory), text table ready for translation | |
| Norrhavn (step 7) | `MapBuilder` parts, new tiles | |

## People and outfits

The team models are the licensed Mixamo soldiers. Rescue uniform, faces like in the references, and women in the team need new models: none of the models we have fits. This is needed for step 4, not for the helicopter. It will need the user's sign-in and a yes for the download.

## Crosses and text

The health bar had a "+" sign; it is now a pulse line. No other picture, model or icon in the game has a cross. The references have crosses and broken text; they are only looked at, never used as textures.
