# Broken: whole game check

Rules: `docs/FULL_CHECK_BRIEF.md`. State before the work: Git tag `before-graphics-fix`.
Pictures: `Screenshots/tour` (not in Git; make them again with `bash tools/full-tour.sh things feel 1 0 2`). "walk 022" is `LastSignal_walk_1/sheet_022.jpg`, "things 043" is `LastSignal_things_1/sheet_043.jpg`.

## Numbers
| | A | B | C | All |
|---|---|---|---|---|
| Found | 35 | 27 | 4 | 66 |
| Fixed, with a new picture | 28 | 3 | 0 | 31 |
| Removed from the game | 7 | 2 | 1 | 10 |
| Remaining | 0 | 22 | 3 | 25 |

A = breaks the feeling of a real place at once. B = seen when looking. C = small.

## Main cause
All 85 kinds of things in the mission map are shapes made by our own code, with textures drawn by code. Repairing them one by one cannot reach the test corner. They must be replaced with scans, or removed.

## Faults
| No. | Place | Picture | What is wrong | Cause | Serious | Status |
|---|---|---|---|---|---|---|
| 1 | Every soldier | things 024 | Sideways lean over 3 degrees while aiming (3.8), reloading (6.7) and when hit (8.0) | moves were recorded for another body | A | fixed: soldier/ally_moves |
| 2 | Every soldier | things 024 | Hands do not close round the rifle; fingers go through it | rifle laid between the palms, no finger pose, no hand lock | A | fixed: soldier/ally_details |
| 3 | Every soldier | things 003 | Clothes, skin, straps and boots shine the same way, like clay | one shader without real roughness maps | A | fixed: soldier/ally_details |
| 4 | Aurora squad | things 003 | Backpack is a stack of boxes | built by code | A | fixed: soldier/ally_moves |
| 5 | Aurora squad | walk 014 | Brown camouflage, not our white and grey | weak model colours | B | fixed: look/15_allied_squad |
| 6 | Enemy squad | things 024 | Red arm bands are hard glowing rings | built by code | B | fixed: look/16_enemy_squad |
| 7 | Every soldier | realism/corner | Face does not blink or breathe | no face movement in the model | B | open |
| 8 | Every soldier | things 024 | Rifle far away is seven boxes | built by code | B | fixed: soldier/ally_moves |
| 9 | Player | rotation/1080x1920_6_reload | Rifle is made of flat plates, sight is an empty frame, brown everywhere | built by code | A | fixed: look/02_yard |
| 10 | Player | rotation/1080x2400_2_pause | Sleeves look like clay and end in blocks | low-detail arms cut from a soldier | A | fixed: realism/corner/hands_high |
| 11 | Test corner | realism/corner | Arm skin spikes at the bent elbow | weak skin weights in the free model | A | fixed: realism/corner/hands_high |
| 12 | Test corner | realism/corner | Soldier leans back | stance made for another skeleton | A | fixed: soldier/ally_moves |
| 13 | Outside, everywhere | walk 022 | Sky is painted: smudged clouds | drawn by code | A | fixed: look/02_yard |
| 14 | Outside, everywhere | walk 071 | Mountains are sharp triangles, all the same size, like paper | built by code | B | open: dark rock with snow in its cracks (look/15), was A; still softer than a photo |
| 15 | Outside, everywhere | walk 095 | Pink sun side and violet shade on everything | sun and shade colours too strong | A | fixed: look/08_escape |
| 16 | Outside, everywhere | walk 082 | Nothing touches the ground: weak contact shadows | no baked or screen shade | B | open |
| 17 | Inside, ground floor | walk 071 | Large areas are nearly black | lamps too weak, no bounced light | A | fixed: look/04_corridor |
| 18 | Inside, upper floor | walk 055 | Sun beams are flat orange sheets with hard edges | drawn cards | A | removed |
| 19 | Inside, everywhere | things 043 | Brown glow on dark walls with no source | sky reflection leaks into rooms | B | open |
| 20 | Lamps outside | things 043 | Glow is a flat ball that stays in front of things | drawn cards | B | open |
| 21 | Yard and forest | walk 022 | Snow edges are square blocks, seen at every step | low-resolution mask picture | A | fixed: look/11_ridge |
| 22 | Yard and forest | walk 002 | Snow is the same noise everywhere | texture drawn by code | A | fixed: look/11_ridge |
| 23 | Yard | walk 022 | Bare ground is a dark smear, no asphalt or gravel | texture drawn by code | A | fixed: look/02_yard |
| 24 | Everywhere outside | walk 095 | No tracks, footprints, drifts or small stones | never made | B | open |
| 25 | Ridge | walk 002 | Ridge is a smooth pink cone | built by code | A | fixed: look/11_ridge |
| 26 | Forest | walk 014 | Pines are flat spikes on a stick | built by code | A | fixed: look/11_ridge |
| 27 | Forest | walk 014 | Rocks are smooth brown loaves with painted snow | built by code | A | fixed: look/11_ridge |
| 28 | Forest | things 043 | Player can stand inside branches; the screen fills with flat triangles | no size kept free round trees | B | open |
| 29 | Ridge | things 048 | Bushes are bare sticks | built by code | C | removed |
| 30 | Yard | walk 022 | Containers are boxes with painted spots for rust, no doors, locks or marks | built by code | A | fixed: clear paint, bare steel lock bars, hinges and handles (look/20) |
| 31 | Yard | walk 022 | Cases are clean blocks, many the same | built by code | A | fixed: look/08_escape |
| 32 | Yard | walk 095 | Barriers and blast walls are plain blocks | built by code | A | fixed: look/16_enemy_squad |
| 33 | Yard | things 048 | Truck: simple shapes, flat glass | built by code | A | removed; scanned covered car stands there (look/12_car) |
| 34 | Yard | things 049 | Forklift: simple shapes | built by code | A | removed; scanned generator stands there |
| 35 | Yard | walk 022 | Fence net shows green and yellow dots | thin pattern without smaller copies | A | fixed: no coloured dots, clean net (look/21) |
| 36 | Yard | walk 022 | Fence foot and posts are plain blocks and tubes | built by code | B | open |
| 37 | Watchtowers | things 042 | Towers: thin beams and one flat yellow window | built by code | B | removed from the mission |
| 38 | Yard | walk 022 | Lamp posts are tubes with white squares | built by code | B | open |
| 39 | Yard, north | walk 095 | Fire is an orange ball, smoke is black blobs | drawn particles | A | removed |
| 40 | Yard, north | walk 095 | Straight pink line on the snow at the fire | light stops at its edge | B | removed with the fire |
| 41 | Building outside | walk 095 | Huge flat walls with one stain pattern, no doors, pipes or joints | plain cubes | A | fixed: rain pipes, cable runs, vents, roller doors, lamps, door frame, wall posts (look/22, look/23) |
| 42 | Building outside | rotation/2400x1080_4_fire | Lit windows are flat yellow squares | drawn cards | A | fixed: look/12_car (blinds behind the glass) |
| 43 | Building outside | things 047 | Stairs are solid saw teeth | plain cubes | A | fixed: look/09_escape_look_back |
| 44 | Roof | walk 071 | Roof is one empty snow field | never dressed | B | open |
| 45 | Roof | things 052 | Air units are rusty boxes | built by code | B | open |
| 46 | Roof | things 040 | Radar dome is a ball with noise and drawn lines | built by code | B | open |
| 47 | Roof | walk 071 | Landing pad floats on the snow, letter unclear | flat disc | B | open |
| 48 | Roof | walk 055 | Masts are thin crossed sticks | built by code | C | open |
| 49 | Inside, everywhere | walk 071 | Rooms are empty: no doors, furniture, cables or pipes | never dressed | B | open: ceilings, beams, ducts, wall foot and more furniture (look/24 to 27), was A; big rooms still have much bare floor |
| 50 | Inside, everywhere | walk 055 | Floor looks like black oil with white blobs | too shiny, bump too strong | A | fixed: look/04_corridor |
| 51 | Inside, everywhere | walk 082 | Walls and ceilings are the same noise | texture drawn by code | A | fixed: look/04_corridor |
| 52 | Stair hall | things 043 | Inside stairs are saw teeth, seen from below too | plain cubes | A | fixed: look/05_inside_stairs |
| 53 | Upper floor | walk 055 | Radar screens are flat green cards, all the same | drawn card | A | removed |
| 54 | Upper floor | walk 055 | Desks are boxes | built by code | B | open |
| 55 | Sky | things 047 | Transport helicopter is a rough shape with flat tail | built by code | A | removed |
| 56 | Sky | things 040 | Attack helicopter is a rough shape | built by code | A | removed |
| 57 | Training room | feel, walk 1 | Walls, trees and barriers have the same faults as the map | built by code | A | fixed: real firs, new container, no toy tower or pixel numbers (modern/quick/room_yard_medium) |
| 58 | Training room | feel, walk 1 | Sandbags are flat, targets are plain boards | built by code | B | open |
| 59 | Training room | feel, walk 1 | Smudged daytime clouds | drawn by code | B | open |
| 60 | Pause menu | rotation/1080x2400_2_pause | Large grey boxes, wide plain letters, no order | first version | B | open |
| 61 | Fight screen | rotation/2400x1080_4_fire | Second fire button covers the hit message | places not checked together | B | open |
| 62 | Fight screen | rotation/2400x1080_4_fire | Four red arrows stand in one line over the AUTO button | warnings are not joined | B | open |
| 63 | Fight screen | rotation/1080x1920_6_reload | Buttons lie on the rifle and are hard to see | thin rings without a dark base | B | open |
| 64 | Fight screen | rotation/2400x1080_4_fire | Muzzle flash is a yellow ball | drawn particle | B | open |
| 65 | Map in the corner | rotation/1080x1920_6_reload | Only grey rectangles | drawn from boxes | C | open |
| 66 | Start of the game | not present | No title screen, loading picture or cutscene, so none could be checked | never made (new work, not a repair) | C | open |

## State after the new soldiers and the new mission world
"Fixed" means one new fixed picture shows it. The full picture tour has not been run again yet, so new faults may appear.
Seen in the new pictures, to be numbered in the next tour: holes in the back of the vest, stock high against the jaw, rough edge where the covered car is thinned, inside floors a little pale, triangles 365,185 in the whole map before joining.
