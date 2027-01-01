# Image Style Honorverse

As of 2027-01-02, first version. It covers pictures in open space only.

This guide says how pictures from the Honorverse should look. It complements the general FUTR image style (`.claude/skills/civgallery/style.md`). The general variants A, B and C are reportage photos for planets, cities and interiors. For scenes in open space (stations, shipyards, ships, fleets, battles) this guide applies.

The space style was taken from variant D, "Fotografie im All", of the Perry Rhodan guide (`data/universes/Perry Rhodan/image-style.md`) and fitted to the Honorverse. Each rule is marked:

- **Canon:** documented in the sources.
- **Rule:** decision of Heiner Wolf, taken over from the Perry Rhodan guide or made for the Hephaestus picture.
- **Experience:** learned from failed and corrected pictures.

## Photography in Space

The picture looks like a real photo taken in space, like the NASA photos of the ISS (Rule). It is not an illustration, a rendering or a model.

- **Sky** (Rule). Deep black, with a fine, sparse field of stars: many faint points, few brighter ones, slightly different in color, none in front of a ship or the planet and fading towards the atmosphere. This differs from the Perry Rhodan guide, which allows hardly any stars. No star clouds, no nebulae, no haze, no glow around anything.
- **Light** (Rule). It comes only from the sun, in or outside the picture, from one recognizable direction:
  - the side facing the sun is bright and crisp, in the true color of the material, with small hard glints on metal
  - a clear shadow line runs across every hull and every large module, as on a moon
  - superstructures, trusses and modules cast hard shadows on what lies behind them
  - the far side lies in deep shadow, but not entirely black: a very faint, slightly cool fill of about 5 to 10 percent of the sunlight keeps plates and structure barely readable. Near a planet this fill is its reflected light and comes from the planet's side
  - windows and position lights stand out only in the shadow
  - no all-round light, no rim light, no glowing outlines
- **Camera** (Rule). Long telephoto lens from a ship nearby. Everything sharp from front to back, no blur, no bokeh, no vignette, no artificial HDR, fine sensor grain. One single exposure.
- **Planet** (Experience). In low orbit the limb looks as in ISS photos: a slightly curved horizon, a thin blue line of atmosphere, clouds with small natural structures, rather pale than saturated. It is exposed like the sunlit ship. On the day side no city lights.
- **Suns** (Rule). A sun as the motif looks like a filtered telescope image (SDO/AIA 304 Å orange-red or 171 Å golden): finely grained surface, active regions, dark filaments, darker towards the limb, delicate prominences. No flames, no fireball. In an ordinary scene it is a small bright disc or stays outside the picture.
- **Material** (Rule). Metal and paint that have been used: slightly different tones from plate to plate, streaks, scratches, discoloration, repaired places. Metal, not chrome, and not concrete or plastic either. Dark hulls are anthracite in the light, with readable plates.
- **Battle in vacuum** (Rule). Beams are thin, sharp, straight lines without glow. An explosion is a short, white-hot, spherical flash of gas with fragments flying straight outwards. No fire, no smoke, no rolling fireball. A hit ship shows a hole with white-hot edges and escaping gas.

## Working with the Image Generator

- **Photos as references** (Rule). Light, material and camera come from real photos only. Painted or rendered pictures, own earlier ones included, rub off and make the whole result look painted. A massing model is allowed for layout and camera position, if its role is limited to that in the prompt.
- **Proven photos**, in the job folder of the Perry Rhodan gallery Großes Imperium 8000 v. u. Z., `output/imagegen/perry-rhodan/grosses-imperium-8000-v-u-z/ref-astro/` (not in the repository): `iss-iss056e201248.jpg` (station above the limb, black sky), `iss-s134e010137.jpg` (station in front of the planet), `iss-sts108-342-002.jpg` (close, hard light on used modules), `sdo-0171.jpg` and `sdo-0304.jpg` (suns).
- **At most about five references** (Experience). The image tool takes no more.
- **Evenly lit** (Experience). The generator lights everything almost evenly from the front, like a studio rendering. Give the direction of the sun, and for each large part which side is lit and which lies in shadow. If that is not enough, a second pass changes only the light.
- **Everything turns dark** (Experience). When relighting, the generator darkens the material as well. Ask for the sunlit surfaces to be at least as bright as before.
- **Name each property** (Experience). "Photorealistic" alone is not enough. Spell out camera, light, material and wear.

## Orbit Is Not a Planet

- **Check every motif** (Rule). Architecture, equipment, vehicles and symbols must fit weightlessness and vacuum.
- **Not in orbit** (Rule): dry docks, basins and tubs, quays, harbour and gantry cranes, ships as if lying in water, skylines, towers that all point up, stacked containers, windmills.
- **Instead** (Rule): structure in all three dimensions without up and down, free-floating ships held by slender arms, open frames around a hull, work pods with thrusters.
- **No unprotected people on outer decks** (Rule).

## Warships

- **Shape** (Canon): a long spindle, round in cross-section and widest amidships, tapering towards both ends and flaring there into a hammerhead. Two rings of impeller nodes sit just before the hammerheads. Missile tubes, lasers and grasers line the broadsides, the hammerheads carry the lighter chase armament.
- **Hammerheads** (Experience). Describe them as wide, drum-shaped ends with a blunt cone that grow out of the hull. Otherwise the generator puts cubes on thin necks.
- **Not** (Rule): wings, fins, conning towers, ship's bridges, decks, engine nozzles and exhaust.
- **Wedge and sidewalls** (Canon): ships run on impeller wedges, two bands of stressed gravity above and below the ship, with sidewalls on the flanks. Close to a station they use thrusters, so no wedge is visible there.

## Space Stations

- **Order** (Rule). A large station has a readable plan: a main structure, districts with different functions, and individually designed segments of different size. Not a chaotic cluster, not a chain of modules.
- **Crowded** (Rule). Hephaestus is built over in centuries: modules sit on every strut, space is scarce.
- **Variety** (Rule). Nodes, modules and yards differ in design, size and function. Colors vary, but as worn accents on a base of grey and off-white.
- **No ship shapes as modules** (Experience). If a ship serves as a reference, the generator builds the station from hammerheads as well. Say that the shape is for ships only.
- **Scale** (Experience). Size comes from many tiny parts, not from large plates. Work out how long a known ship may be in pixels (a warship of 1.2 km at a station of 50 km is about one fortieth of its length) and name it in the prompt. Big smooth panels, visible bolts and large windows make a station look like a tabletop model.
