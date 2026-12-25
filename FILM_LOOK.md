# Film look, 2026-12-25

Studied: the trailer the user sent, "Max" (Warner Bros., 2015), https://www.youtube.com/watch?v=6EPPMCwD5bw. 12 paused frames are in `references/film-look` (private study, not in Git, never in the build). Nothing is copied from it: no people, places, story, logos, designs or sound. It is a film trailer, not a Unity tutorial. YouTube shows no transcript for it.

Numbers below are judged by eye from paused frames, not measured. The camera notes come from single frames, so movement is read from motion blur only.

| Subject | What the film does |
|---|---|
| Sun | One hard sun, fairly high and from the side. Every person has one clear dark shadow (006, 018) |
| Light and shade colour | Sun is pale yellow, never orange. Shade is neutral brown-grey, not blue. The whole picture has 2 or 3 colours (008) |
| Contrast | Bright ground close to white, shade dark but still readable. Almost no pure black outside |
| Haze | Far things are paler and lower in contrast. Dust hides half the picture after the explosion (010, 012) |
| Dirt and age | No clean surface: crumbled plaster, stones on the wall, pebbles at every edge, dust on boots and cloth (018) |
| Camera height | Eye level or lower, chest height for close shots. Rarely above people |
| Lens | Long: background is pulled close and soft. Something near the lens is often out of focus (012, 028) |
| Camera movement | Handheld and following; blur comes from real movement (006, 072) |
| People | Weight on one leg, gun hangs from the sling, everyone looks a different way, nobody stands straight (006, 018) |
| Indoors | Dark, with one bright door or window as the only light. Exposure is set for the light, the room falls to black (104) |
| Night | Cool, one soft light from above, faces half dark (084) |

Why it feels real: one light, few colours, dirt where things meet, and always something small lying about.

## The 8 things for our corner
1. One hard, pale sun from the side, higher than now, so shadows have a shape.
2. Neutral shade instead of purple-blue.
3. Fewer and weaker colours.
4. Brighter exposure: sunlit snow near white, shade readable.
5. Haze that pales with distance.
6. Water streaks, stains and lost surface on the walls.
7. Stones and small things at the foot of walls and objects; shade where things touch.
8. Eye-level camera with a longer lens and something close to it.

Our story is a snowy dawn, so the sand colour of the film is not taken, only its order.

## Three rounds on the corner (PC pictures, Low and High level; not measured on the phone)
- **Round 1:** sun, neutral shade, haze, props, rubble, baked contact shade. Weak: brown island shapes on the wall, sand-coloured snow, clean red barrels, crates without lids, little snow on things.
- **Round 2:** those five fixed. Weak: yellow crates and barriers, plastic shine on barrels, flat dark blue sky, regular streaks, empty wall.
- **Round 3:** those five fixed.

## Five biggest differences that remain
1. No people, hands or rifle: the user has not chosen them yet. This is the largest gap.
2. The sky is plain and computed. A photographed sky waits for the user's choice.
3. The container is missing: no free one at Quixel or Poly Haven.
4. Snow is still slightly warm, without boot prints, and the edge of the path is too even.
5. The film softens its background and moves; our pictures are sharp and still.

Honest note: the ground and the two walls are simple meshes made by our code that carry the scanned colour, relief and height. All other objects are scanned or artist-made models. About 370,000 triangles are in the corner by adding up the parts, over our 300,000 budget; barriers and stones need lighter copies before the phone test.

## Round 4: the photographed sky
- Sky: stierberg_sunrise (Poly Haven, CC0), chosen by the user. Our sun comes from the same side as the sun in the photograph, but stands 8 degrees high instead of 3.3. Shade colours follow the measured sky.
- Lighter copies of the barriers, rocks and rubble: 245,347 triangles in the whole corner (counted by Unity), under the 300,000 budget.
- Still weak: no people, hands, rifle or container; flat grey snow in shade without boot prints; blurred trees behind a sharp wall; the snow in the photograph is warmer than ours. Not measured on a phone.

## Round 5: soldier, hands and rifle
- One maker for all three (Quantum Assets, Fab). 284,943 triangles in the whole corner, counted by Unity; budget 300,000.
- Unity's retarget pushed the hips forward, so stance and legs are copied from the recorded skeleton for these pictures (`FighterImport.Stand`). In play the moves need the same correction.
- Still weak: some fingertips cut into the rifle guard; a thin torn sleeve edge at the bottom of the player's view; no red sleeve line; no container; no boot prints; no breath in cold air. The soldier is a still pose, nothing moves. Not on a phone.
