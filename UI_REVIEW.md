# UI and graphics review, 2026-12-25

Compared: our two screenshots with ten from a professional mobile shooter (its graphics on LOW). We learn the standard only. We do not copy its icons, emblems, names, fonts, colours, guns, uniforms, maps or layout. Our look: white, cold grey and one red accent.

Order: most visible first.

| # | Subject | What they do well | What ours does badly | Exact fix |
|---|---|---|---|---|
| 1 | Hands and weapon | Fill a third of the screen. Gloves with folds and pads, long gun with many parts, sharp reflections, worn edges | Hands are smooth tubes. Gun is flat, blurry noise as paint, no reflection on Low | Sculpted gloves and sleeves from our licensed soldier model, new rifle parts, bright worn edges, baked shade between parts, sky reflection on every level |
| 2 | Surfaces | Blocks, plaster, stains, cracks; every wall says what it is made of | One cloud noise for every material. On Low no relief at all | Own painted textures for concrete, painted steel, frozen ground, cloth and gun, with relief on Low too |
| 3 | Light | Clear sun side and shade side, dark corners, bright sky | Sun at 7 degrees: nearly everything is in flat blue shade | Higher clear sun, brighter sky, baked bounce light and dark corners |
| 4 | Shapes | Roof edges, balconies, cables, barrels, cars; no long straight line stays empty | Bare box walls, bare skyline | Caps, posts, pipes, cables, barrels, sandbags, roof, truck, tower behind the wall |
| 5 | Ground | Cracks, sand against walls, kerbs | One flat snow colour | Cleared concrete with cracks, tyre tracks, snow against the walls, stains |
| 6 | Buttons | Dark see-through discs, filled white pictures, thin edge | Thick white rings, empty middle, lost on snow | Dark discs at 45 percent, one icon set with one line weight, thin edge |
| 7 | Button groups | Curve around the thumb, fire separate, same distances | Different sizes in no clear order, bullets inside fire say nothing | Fire largest, then aim, then jump, crouch, reload in one curve |
| 8 | Touch areas | Larger than the picture | Exactly as large as the picture | 25 percent larger, tested that they never overlap |
| 9 | Button answer | Pressed, active and cancel states | Only fire gets brighter | Scale, brightness and vibration in the first frame; aim turns into a red cancel |
| 10 | Weapon and ammunition | Cards with gun pictures at the bottom centre, health below | Loose number in a system font | Weapon cards, health bar, equipment ring |
| 11 | Information | Map with place name, goal, short kill messages | None | Minimap, goal with progress, fading messages |
| 12 | Font | One narrow professional font | Default Unity font | Inter (open licence), two weights |
| 13 | Menus | Grouped pages, large pictures, tabs | A column of grey boxes | Rebuilt after the small area is approved |
| 14 | People | Layered gear, calm poses | Good models, boards in the range are plain boxes | Shaped steel targets; people get team colours only, no copied uniforms |

## Real causes in our project
- Colour space is already linear and there is anti-aliasing (2x on Low). Those are not the cause.
- The cause is: no material textures, relief switched off on Low, flat ambient light without baked corners, a sun below the walls, and simple shapes.
