# Reviews

## Step B, feel test room, 2026-12-25

| View | Judgement |
|---|---|
| Game director | Clear in seconds: boards left, guard right, light at the far door. Not exciting, and it need not be |
| Level designer | One way in to the guard, by choice. Three routes start in step E |
| Combat designer | Rate, spread and board falls are right in tests. Feel is not judged by a person |
| AI engineer | He notices slowly, forgets, searches and walks his round again. He does not hear steps yet (step C) |
| Art director | Same sky and materials as the mission. Concrete repeats, boards are plain |
| Sound designer | Not heard by Claude. A board makes no sound of its own when it falls |
| Performance engineer | 29.8 FPS (the limit is 30), worst frame 38 ms, all four places, both directions, Galaxy M04 on Low |
| New player | The arc says that somebody looks. Nothing explains the arc in words yet (tutorial, step E) |

Three worst problems, fixed and tested again
1. A crouched head was visible over low cover. Crouch is lower now.
2. Nothing told the player that a guard was noticing. The arc does.
3. Arrows for enemies outside the view hid each other. They keep a distance now.

## Project review before the studio upgrade, 2026-12-25

**Good, keep it**
- Movement, touch controls and turning the phone. All tests pass, and one phone runs it.
- Rifle, aim help, auto shoot. Numbers in one file.
- Enemies use cover, come from different sides, two shoot at once.
- Everything is made by scripts that can run again.
- 28 to 30 FPS in a fight on a Galaxy M04, which is weaker than the target phone.

**Weak, improve it**
- Guards have two moods, calm and fight. No doubt, no search, no return.
- Health refills completely. The upgrade wants four parts.
- Rooms are almost empty. Walls repeat the same concrete.
- Hands, sleeve and rifle look plain close up. Soldiers have still faces.
- Red arrows for enemies outside the view lie on top of each other.
- Menu text uses Unity's standard letters.
- Nobody has judged the sounds yet. Claude cannot hear them.

**Must be rebuilt or is missing**
- One way through the map. The upgrade needs three.
- No alarm, cameras, doors that open, scouting, checkpoints, mission goals or story.
- One weapon, and `Rifle` holds rules that every weapon needs. Split it when the second gun is built.
- `Squad` mixes who may shoot with who knows what. Knowledge moves out in step C.

**Honest limits**
- Faces with film quality, motion capture and voice actors cannot be made by code. They need bought or recorded material, or a smaller version: masks, helmets, radio voices, faces in shade.
- Six missions at the level of the first one are many months of work. Release 1 is Mission 1 and survival.
