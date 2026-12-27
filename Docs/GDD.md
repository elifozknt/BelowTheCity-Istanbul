# GDD — Below The City: İstanbul (draft v0.3, PART 3)

**Tagline:** Every city has another city beneath it.
**Genre:** Third-person open-area exploration, driving, stealth and puzzle adventure · single player · 5–10 min (course submission)
**Tone:** Curious and cinematic, not horror. Sunset Istanbul ↔ an underground tech city lit in turquoise and gold.

## Story
On the last delivery of their shift, the courier Deniz receives a package with no address on it. The package vibrates with an unknown phone signal. The signal stretches from Galata to Taksim and leads to a metro station that is on no map: Station Zero. Beneath the historic cisterns sleeps a forgotten city that has carried the city's energy for centuries: District Zero.

## Worlds
| Above ground — Cinematic Istanbul | Below ground — District Zero |
|---|---|
| ~210×150 m playable area: the Karaköy shore and pier, Galata hill (ramps and stairs), Taksim Square and the metro, a garage | Abandoned metro → cistern → industrial facility → hidden city → energy core |
| Pink/purple/orange sunset, neon Turkish signs, wet asphalt, ferry, tram | Turquoise/gold/electric blue, moving platforms, bridges, robots |

## Original mechanic: Dual World Energy System
Every energy line repaired underground changes the surface: street lights and neon signs turn on, the tram moves, the metro doors open, civilian NPCs switch to different routines and new missions unlock. The state is kept across scenes and saved.

## Missions
| # | Mission | Area | Rubric counterpart |
|---|---|---|---|
| 1 | The Last Delivery: delivery by van, GPS route | Garage → Karaköy | Vehicle physics, HUD, GPS |
| 2 | Unknown Signal: signal scan in Galata | Galata | Raycast interaction, scanner |
| 3 | Station Zero: wake and ride the stone dragon (optional), then the metro and the hidden passage | Istanbul → Taksim metro | Trigger, scene change |
| 4 | Machines Below: escape the Sentinels, repair nodes, Mender escort | District Zero | NPC AI (25 points), physics objects |
| 5 | Wake the City: activate the core | Core → surface | Victory, Dual World |

**Lose:** if a Sentinel catches you or your health runs out, it is Game Over and the game continues from the last checkpoint.
**Win:** the core activates and Istanbul lights up again.

## NPC types
- **Civilian:** Idle, Wander, Observe, React, Return, Interact. Reacts to danger and flees.
- **Sentinel:** Idle, Patrol, Investigate, Chase, Capture, Search, Return. Uses a vision cone, LOS and hearing, and alerts the other Sentinels.
- **Mender:** Idle, Follow, NavigateToFault, Repair, Recharge. An ally that runs on a battery.
- **Sentinel (District Zero):** the core guards start Offline; security turns on once 2 lines are repaired.

## District Zero flow (Missions 4–5)
Arrival → wake the Mender → 3 lines (any order): west (cell + bridge lever), east (the Mender repairs it, avoid the Sentinels), north (elevator + console) → the barrier lifts → core → light wave → surface elevator → fireworks in Istanbul → Victory.

## Controls
Keyboard: WASD move, mouse camera, Shift run, Space jump, F enter/exit vehicle, E interact, Q scanner, Tab phone, M map, Esc pause.
In a vehicle: W/S throttle/brake-reverse, A/D steering, Space handbrake, H horn, F exit.
Gamepad: left stick/right stick, A jump, Y enter/exit, X interact, RT/LT throttle/brake, B handbrake, Start pause.
