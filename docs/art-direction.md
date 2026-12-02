# Art direction

Source of truth for the look of Kindred Arena. It was extracted from the living documents of the earlier planning chat (creature sheets, prompt kit, UI kit, asset manifest) so it travels with the code. The living documents stay in the project workspace; this file is what a thread or a local session reads before making any asset.

## Rules that never change
- **Style:** heroic anime, 2D, clean confident lineart in a dark shade of the body colour (never pure black), cel shading with 2 to 3 hard-edged tones, strong rim light in the element colour.
- **No chibi** (no big heads, no baby proportions, no kawaii or mascot look). Head is 1/4 to 1/3 of the body.
- **No Pokemon look.** Every design is checked against the starters and mascots of that franchise. Two designs were already thrown out for this reason (an orange salamander with a tail flame, a serpent water creature).
- **Four legs, real animal proportions**, dynamic 3/4 pose. No bipedal or upright creatures.
- **Free tier only** for every tool.

## "Living creature" rule (approved 21 Nov 2026)
A creature looks born from its element, not an animal painted one colour. All 12 use the same five pieces:
1. Recognisable base animal in an action pose.
2. Armour plates on shoulders and back made of the element's material (obsidian, barnacles and shells, bark).
3. A mane around the neck (embers, kelp and anemones, moss and ferns).
4. A tail with a special end (burning coals, fan of fins, bundle of leaves).
5. A row of glowing elements along the spine (magma blisters, pearls, seed pods).

Rarity is detail, not size: common = clean shape, 1 elemental trait, up to 4 colours; rare = one extra accessory, 5 to 6 colours; epic = more elaborate silhouette, own particles and glow, up to 7 colours, imposing but never aggressive. Commons have no glow.

## Palette by element
| Element | Base | Shadow | Accent | Glow |
| --- | --- | --- | --- | --- |
| Fire | #FF6B3D | #D9542C | #FFC94A | #FFB089 |
| Water | #38B6FF | #1E8FD6 | #7FD3FF | #CDEFFF |
| Plant | #3FD68A | #2A9E62 | #5BE3A0 | #A6F0C6 |

Mood of the game UI: "bioluminescent night" (dark navy ground, glowing accents). Fonts: Baloo 2 (display) and Nunito (body).

## Creatures (12)
| Creature | Element | Rarity | Base animal | Status (2 Dec 2026) |
| --- | --- | --- | --- | --- |
| Brasito | Fire | Common | Volcanic axolotl | Approved; polish pending |
| Ascuo | Fire | Common | Fast ember lizard | To generate |
| Volcrin | Fire | Rare | Basalt tortoise | Generated, one image |
| Pirofex | Fire | Epic | Three-tailed flame fox | Redo (came out standing on two legs); v2 prompt ready |
| Gotin | Water | Common | Reef wolf pup | Approved |
| Marejo | Water | Common | Sea lion | To generate (v1 sat flat) |
| Hidrel | Water | Rare | Sea lynx | Redesigned (serpent was too Pokemon); polish pending |
| Abismar | Water | Epic | Abyssal anglerfish | Generated, one image |
| Brotin | Plant | Common | Living-wood wolf pup | Approved |
| Musgor | Plant | Common | Mossy armadillo | To generate |
| Raizon | Plant | Rare | Stump bear | Generated, one image |
| Silvar | Plant | Epic | Forest stag | Generated, one image |

Roles: Tank (high HP, low attack), Fast (high speed, low HP), Attacker (high attack, medium speed), Balanced. Exact numbers live in the remote config.

## Scenario (scenario.com) setup
- **Plan and model:** free plan, 50 credits, model **Z-Image Turbo** at 1 credit per image. Training a custom style model is Pro only (about 30 USD per month), so it is not used.
- **Consistency without training:** use the approved starters (Brasito, Gotin, Brotin) as style reference images and repeat the five-piece structure in every prompt.
- **Observed quality:** the free model gives a flatter, more cartoon look than the target "heroic anime". Good as concept art and as a reference set, not as final art.
- **Credits left:** about 3 on 21 Nov 2026. The refill date is not recorded; check the Scenario account before planning a session.
- **Settings:** 1:1, highest resolution, 4 to 8 variations per batch, medium strength on shape references.
- **Browser flow:** Juan signs in himself; the thread drives the browser. Profile or consent pop-ups in Scenario are Juan's to fill or close.

### Base prompt (always first)
```
stylized anime creature design for a mobile monster-collector game, single original creature, full body, dynamic action pose, natural animal proportions (not chibi, not bipedal), expressive sharp eyes, clean confident lineart in a dark shade of the body color, cel shading with 2-3 hard-edged tones, strong rim light in the element color, crisp readable silhouette, high-quality 2D game key art, plain flat dark navy background
```

### Negative prompt
```
chibi, super deformed, big head, baby proportions, kawaii, cute mascot, plush toy, realistic, photo, 3d render, painterly, soft airbrush, gradient shading, text, letters, watermark, logo, signature, multiple characters, busy background, cropped, cut off, extra limbs, deformed anatomy, human, clothing, armor, gore, pokemon, bipedal, standing upright, plain smooth body, standing still, side profile
```

### Per-creature prompts
Pasted after the base prompt. Colours are the palette hex values.

**Fire**
- Brasito (approved): young axolotl-newt creature born from a volcano, on four sturdy legs, long low body, charcoal-black cracked cooled-lava skin with glowing orange magma showing through the cracks (#FF6B3D), jagged obsidian armor plates on its shoulders and back (#2A1F2E), three pairs of feathery ember gill fronds behind the head glowing yellow (#FFC94A), thick tail ending in a cluster of glowing coals, a row of small glowing magma blisters along its spine, smoke wisps and floating sparks, bright amber eyes. Pose: mid-leap pouncing toward the viewer, ash and embers scattering behind it.
- Ascuo: young slender ember lizard born from a wildfire, on four splayed legs, sooty grey-black scales with glowing orange vein lines (#FF8A3D), small jagged fin-wings of flickering flame membranes, mane of short ember quills around its neck, long whip tail ending in a bright spark, a row of glowing cinder dots along its spine, narrow cunning yellow eyes. Pose: dashing forward low to the ground, leaving an ember trail.
- Volcrin: hulking volcanic tortoise, massive dark basalt shell plates (#5A4A5E) with glowing magma seams (#FF6B3D), smoking vent chimneys on the shell, mane of hardened lava ridges around its neck, heavy pillar legs with obsidian claws, tail of cooling rock segments, a row of glowing magma vents along the shell ridge, stern amber eyes. Pose: braced defensive stance, front 3/4 view, rare rarity.
- Pirofex (v2): majestic adult fox born from a wildfire, quadruped on four slender legs with all four paws visible, horizontal fox body like a real fox, sleek ember-orange fur (#FF6B3D) with charcoal-tipped paws, obsidian armor plates on its shoulders, mane of living flames around its neck, three flaming tails fanning out from yellow to orange (#FFC94A), a row of glowing ember runes along its spine, flame sigil on the forehead, sharp golden eyes. Pose: mid-leap attacking, sparks and ash swirling, intense orange glow, epic rarity. Extra negative: bipedal, standing on hind legs, humanoid, anthro, upright torso.

**Water**
- Gotin (approved): young wolf pup creature grown from the living reef, rough barnacle and seashell armor plates on its shoulders and back (#1B3A8C), thick mane of wavy green-blue kelp and sea anemone tendrils around its neck (#38B6FF), small branching coral horns, tail ending in a fan of translucent fins, a row of small glowing pearl pods along its spine (#7FD3FF), webbed paws, wet glistening deep blue fur (#1E8FD6), cyan eyes. Pose: mid-leap pouncing toward the viewer, water droplets scattering behind it.
- Marejo (redo, v1 sat flat): sturdy four-legged sea-lion creature born from the deep tide, standing on four strong flipper-legs, thick blue hide (#2E9BE0), heavy armor plates of barnacles and limpet shells on its back, mane of curling white sea foam and seaweed, broad flippers with webbed claws, tail ending in a wide shell fan, a row of glowing pearl studs along its spine (#CDEFFF), steady confident eyes. Pose: braced defensive stance, front 3/4 view.
- Hidrel: lean agile sea lynx creature on four long legs, sleek wet fur in bright blue (#38B6FF) with darker tiger stripes (#1E8FD6), overlapping scale and fin plates along its shoulders and back, ear tufts shaped like small fins, long whisker barbels, translucent fin membranes on its elbows (#7FD3FF), long tail ending in a split ribbon fin, a row of glowing cyan photophores along its spine, narrow alert eyes. Pose: sprinting forward low to the ground, water spray trailing behind it, rare rarity. Extra negative: serpent, snake, dragon, eel, no legs.
- Abismar: imposing deep-sea anglerfish creature of the abyss, armored deep navy body (#1B3A8C), jagged bone-like armor plates, mane of trailing bioluminescent filaments, a glowing lure (#CDEFFF) on a stalk over its head, a row of turquoise photophores along its flanks (#4FE0D2), piercing glowing eyes, menacing but not horror. Pose: lunging forward with jaws open, floating plankton particles, turquoise glow, epic rarity.

**Plant**
- Brotin (approved): young wolf pup creature made of living wood, dark brown bark armor plates on its shoulders and back (#5E3B26), thick mane of green moss and small ferns around its neck (#3FD68A), tail ending in a bundle of leaves, a row of small glowing mint seed pods along its spine (#A6F0C6), amber-green eyes. Pose: mid-leap pouncing toward the viewer, leaves scattering behind it.
- Musgor: stocky armadillo creature born from an old forest floor, blue-grey stone armor plates (#6B7A8F) covered in thick moss (#3FD68A), small pink mushrooms with cream dots growing between the plates, mane of hanging lichen and roots, sturdy legs with root-like claws, tail of stacked pebbles, a row of tiny glowing spore pods along its back, calm heavy-lidded eyes. Pose: braced defensive stance, partly curled.
- Raizon: fierce bear creature made of an ancient tree stump, brown bark body (#8A5A3C) with thick bark armor plates on its shoulders, crown of branches with green leaves along its back, mane of hanging roots and moss, root-like claws, a row of glowing sap nodes along its spine, small burning green eyes. Pose: charging forward, rare rarity.
- Silvar: graceful forest stag guardian, slender green-furred body (#3FD68A) with pale mint spots, bark armor plates on its shoulders, branching antlers with leaves and pink blossoms (#FF9AD5), mane of hanging vines and petals, tail of fern fronds, a row of glowing flower buds along its spine, kind but sharp light-green eyes. Pose: mid-gallop, petals swirling, soft green glow, epic rarity.

### Approval checklist
A creature is approved only if every point passes; if one fails, regenerate, do not hand-fix.
- The black silhouette reads at 48 px and says the element.
- Colours match the sheet.
- Clean line in a dark body tone; 2 to 3 hard-edged shading tones.
- Real-animal proportions (no chibi) and eyes in the style of the three starters.
- One character, complete, no text or marks.
- Commons without glow; epics with glow and particles.

### Post-process and file names
Remove the background (32 px transparent margin), scale to 1024 x 1024, split layers into a PSB (`body`, `eyes`, `eyelids`, `mouth`, `feature`, `limbs`, `accessory`), export a 256 x 256 portrait. Names are lowercase, no accents: `crt_fire_brasito.psb`, `crt_fire_brasito_portrait.png`, `crt_water_gotin.psb`, `crt_plant_brotin.psb`, and so on for the 12.

## UI kit: done
28 assets as SVG and PNG @2x, ready for Unity: buttons, 9-slice panels, rarity frames, navigation and currency icons, health bars. Its README (9-slice borders, PPU, compression, tint) and the 82-asset manifest (size, import settings, atlas, Addressables group, story, status) are in the project workspace. The kit is not remade; art tasks reuse it.

## Tools and fallback order
1. **Scenario in the browser** for creatures, while free credits last.
2. **Unity AI generators in the editor**, driven from a local Claude Code session through Unity CLI, only when Scenario credits run out. Goal: match the Scenario look using the approved images as references and the same prompt structure. First check what 6000.6.x offers on a free account; if it needs paid points, it is not used.
3. **Unity AI for other assets** (backgrounds, arena scenes, textures), since those have no Scenario style to match.

Each art session records what it spent and which settings gave the best result in the devlog.

## Open items
- Polish Brasito and Hidrel; redo Pirofex and Marejo; generate Ascuo and Musgor; second image for Volcrin, Abismar, Raizon and Silvar if the first is weak.
- The earlier "round" sketches in the art-direction canvas are obsolete (they were chibi). Replace them with approved images.
- Refill date of the free credits: unknown.
