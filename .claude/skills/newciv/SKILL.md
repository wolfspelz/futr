---
name: newciv
description: Interactive research session to add a new civilization to FUTR
argument-hint: [civilization-spec]
---

# Add Civilization - Interactive Research Session

Research and add a new civilization (power at a point in time) to the FUTR database.

**IMPORTANT: At the start of every session, read `.claude/rules/content.md` for YAML schemas, directory structure, and naming conventions.**

## Input
The user provides a **civilization specification** - a hint at universe, power, and time frame.
Examples: "Andorians from Star Trek at Federation founding", "Galactic Empire at fall of Coruscant"

## Workflow

### Step 1: Identifying
1. **Read `.claude/rules/content.md`** for schemas and structural conventions
2. Research the specification online to verify it's unambiguous
3. Identify: Universe, Power, Civilization name, Date
4. Check if the universe/power already exists in `data/universes/`
5. Ask clarifying questions if the specification is ambiguous
6. Ask the user which language all texts (readme fields, descriptions) should be written in (e.g., English or German)
7. Confirm the identified civilization and language with the user

### Step 2: General Research
1. Search for descriptive and metric data about the civilization
2. Find material on: population, territory, technology, government, military, culture
3. Check existing metrics in `data/metrics/` that could apply
4. Propose new metrics if needed (ask user)
5. Present findings and ask which metrics to include

### Step 3: Metrics Research
1. Research specific values for each selected metric
2. Determine confidence levels
3. Find min/max ranges where uncertain
   - **Canon/semiCanon values**: Consider whether min/max are needed. If the value is exact and certain, omit min and max. If the source gives an approximate or rounded number (e.g., "about 50,000 worlds"), estimate plausible min/max ranges, since canon does not always mean precise. Official media (official maps, TV shows, movies, published novels, studio-sanctioned material) is always `canon`, not `semiCanon`. Use `semiCanon` only for secondary sources (RPG sourcebooks, technical manuals, creator interviews, decanonized material).
4. **Cross-check values against existing data** (e.g., compare Kardashev to Earth today (Reality: Current) = 0.73 and other civilizations, but also show other comparisons of other metrics) -- these comparisons are for validation only, do not include them in readme fields
5. **In-universe comparisons**: When sources compare to places that share real-world names (e.g., "Sol System", "Earth", "Mars"), assume they refer to the in-universe version at the same time period, not real-world data. Research the in-universe reference to properly contextualize the comparison.
6. Gather reference URLs for all values

### Step 4: Presentation and Discussion
1. Present all proposed data in tables:
   - New metrics (if any)
   - Power info
   - Civilization info
   - **Datapoints table with comparisons** (see format below)
2. Discuss the values with the user. Adjust, recalculate and research again as often as needed, and show the changed values after each round.
3. The discussion ends only when the user is satisfied with ALL metrics.

### Step 5: Wait for the Signal (HARD STOP)
Research, presentation and discussion (Steps 1 to 4) are strictly separate from the implementation (Step 6).

- **Do NOT create or change any file under `data/` before the user gives the signal to implement.** No universe, power, civilization, metric or datapoint files, no directories, no readme drafts written to disk.
- The signal is an explicit statement of the user that the implementation may start (e.g. "implement", "umsetzen", "leg los"). Approving or correcting a single value is NOT the signal. Silence on a value is NOT the signal. An approved plan is NOT the signal.
- If the user seems satisfied but has not said so, ask once whether there is anything left to discuss and wait. Never decide yourself that the discussion is over.
- End the turn after each presentation or answer and wait for the user.

**Datapoints Comparison Table Format:**
For EVERY datapoint, show comparable values from existing civilizations to help maintain consistency.
Include a short **Rationale** column summarizing why the value was chosen (key source, calculation method, or reasoning):

| Metric | Value | Min | Max | Confidence | Rationale | Comparisons (same universe) | Comparisons (other universes) |
|--------|-------|-------|-------|------------|-----------|----------------------------|-------------------------------|
| Population | - | 8e9 | - | canon | Wiki states ~8 billion | Empire 2040: 25e9 | Earth today (Reality: Current): 8e9, Federation 2373: 1e12 |
| Kardashev | 0.82 | 0.85 | 0.87 | calculated | 8e9 x 20kW/person = 1.6e14 W | Empire 2040: 1.2 | Earth today (Reality: Current): 0.73, Federation 2373: 2.1 |
| Planets | 12 | - | - | canon | Source lists 12 colonies | Empire 2040: 150 | Federation 2373: 150 |

- Query existing civilizations in `data/universes/` for comparison data
- Prioritize comparisons from the same universe first
- Include Earth today (Reality: Current) as baseline reference where applicable
- These comparisons are for validation only -- do NOT include them in readme fields or files

**Kardashev Calculation Rationale (REQUIRED):**
For every Kardashev value, show the calculation rationale including per-person power consumption:

1. **Calculate total power**: Estimate civilization's total energy consumption in Watts
2. **Calculate per-person power**: Total power / Population = Watts per person
3. **Compare to Earth today (Reality: Current) baseline**: Earth uses ~19 TW for 8.3e9 people = ~2,300 W/person
4. **Apply Kardashev formula**: K = log10(Power) / 10 - 0.6 (where Power is in Watts)
   - Type I = 10^16 W (~1.2e6 W/person for 8e9 people)
   - Type II = 10^26 W (full stellar output)
5. **Show the math**: Present the calculation transparently so it can be verified

Example rationale:
```
Population: 50e12, Estimated power: 10^24 W
Per-person: 10^24 / 50e12 = 2e10 W/person (vs Earth today (Reality: Current): 2,300 W/person = 9 million x more)
Kardashev: log10(10^24) / 10 - 0.6 = 24/10 - 0.6 = 1.8
```

### Step 6: Implementation (only after the signal)
**No images in this step.** Images are generated afterwards in Step 7. Do not download or embed external images and do not run the Image Selector. Write no `images:` key into new files and leave existing `images:` lists untouched.

0. **Tags question (REQUIRED, never skip)**: before any file is written, ask the user with the AskUserQuestion tool, as a question of its own in the session, which tags the new civilization gets. Present these options:
   - `[index, new]`
   - `[index, new, featured]`
   - `[index]`
   - `[new]`
   - `[new, featured]`
   - AskUserQuestion takes at most four options. Offer the first four as options and name `[new, featured]` in the question text as available through "Other".
   - Ask it every time, also when the answer seems obvious and also when the universe already exists. Do not assume an answer, do not fold it into another question or into a text paragraph, and do not continue with the implementation before the user has answered.
   - Say in the question what the tags do: `index` lists the civilization, `new` marks it as new in the lists. The code reads `featured` only on universes (`Index.cshtml` shows the universes with the `featured` tag as tiles on the start page). On a civilization `featured` has no visible effect at present.
   - If an option with `featured` is chosen, also add `featured` to the `tags` of the universe info.yaml (new universe: `tags: [index, new, featured]`; existing universe: add it and update `changed`). Otherwise an existing `featured` tag of the universe stays as it is.
   - A featured universe without images shows an empty tile until the user's image package arrives. Say this in the question if the universe is new or has no images.
1. Write the short description (`summary`, rules: `.claude/rules/content.md`, section Short Description) and the readme texts for universe (if new), power (if new) and civilization, and the readme of each datapoint (how the value was derived). See Writing Style.
2. Gather links to official/wiki pages for the `links` fields.
3. **Metric symbols**: metrics carry SVG symbols that are chosen from the datapoint value (`symbols:` in `data/metrics/{Metric}/info.yaml`, see `data/metrics/readme.md`). Nothing has to be drawn per civilization, and the small symbol of a civilization in tables is assigned automatically from its datapoints. But check the wording of text values against the `words` patterns of the metric, first match wins:
   - Government: e.g. "Democratic federal republic" gives democracy, "... Alliance" or "Federation" gives federation
   - Location: "sector", "cluster" or "region" in the text gives the cluster symbol before planet or system is tried. Write "Earth, Sol System", not "Earth, Sol System (Sector 100)"
   - If this changes a value the user approved, tell the user.
4. Create directories and info.yaml files following schemas in content.md:
   - `data/universes/{Universe}/info.yaml` (if new universe -- include `tags: [index, new]`)
   - `data/metrics/{NewMetric}/info.yaml` (if new metrics)
   - `data/universes/{Universe}/_powers/{Power}/info.yaml` (if new power)
   - `data/universes/{Universe}/{Civilization}/info.yaml` (with the tags the user chose in the tags question)
   - `data/universes/{Universe}/{Civilization}/{Metric}/info.yaml` (datapoints)
   - **`editors`** (rules: `.claude/rules/content.md`, section Editors, Researched and Verified): in this skill the user always reviews the values (Steps 4 and 5), so `editors` is the reviewing human and the same human is in `verifiedBy`, e.g. `editors: [wolfspelz]` and `verifiedBy: wolfspelz`, in every info.yaml the skill writes (universe, power, civilization, datapoints). Without `verifiedBy` the entry is not in the default view of the website.
5. **Update `showcaseMetrics` in Universe info.yaml** (REQUIRED):
   - Check which metrics have datapoints across multiple civilizations in this universe
   - Update `showcaseMetrics` list to include all metrics that enable comparisons
   - Example: `showcaseMetrics: [Population, Kardashev, Planets, Star Systems, Warships]`
6. **Add `sources` to Universe info.yaml** (REQUIRED for new universes, update for existing):
   - Add a `sources` key listing ALL URLs that were valuable during research
   - Include every link that contained useful information, contributed to content generation, or informed metric values
   - Organize with comments by category (primary, wiki, Kardashev estimates, forums, etc.)
   - These are not displayed on the site but serve as a reference for future research in the same universe
   - Example:
     ```yaml
     sources:
       # Primary
       - https://official-wiki.example.com/Main  # population, territory, governance
       # Fan wikis
       - https://fandom.example.com/wiki/Topic  # war losses data
       # Kardashev estimates
       - https://kardashev.fandom.com/wiki/Civ  # Type II classification
       # Forums
       - https://forums.example.com/thread/123  # ship count estimates
     ```
7. Verify all files created
8. Check if `.claude/settings.local.json` was modified (new permissions added during research)
9. Do NOT commit. Commit only when the user explicitly asks for it (see CLAUDE.md).
10. Continue with Step 7 without asking.

### Step 7: Image Gallery (after Step 6)
Run the `civgallery` skill for the civilization just written: invoke it with the Skill tool (`civgallery`, argument: universe and civilization) and follow it completely. It researches images, emblems and logos, stops to present and refine the research, generates the three image series and the emblems with Codex on the user's command, stops for the refinement and takes the images over only on the user's explicit command.

- Hand over the research of this session: the skill reuses what Steps 1 to 6 found.
- Captions use the language confirmed in Step 1.
- All image work lives in that skill. Do not generate, download or add images here.
- The skill can also be run later on its own for an existing civilization. If the user wants no images now, skip this step and say so.

## Writing Style
- **All descriptions and readme texts MUST be written in present tense** (historisches Prasens / historical present), regardless of language. Example: "Das Imperium umfasst 50.000 Welten" (not "umfasste"), "The Empire controls 150 worlds" (not "controlled").
- **Use em dashes (Gedankenstrich) rarely**. Prefer commas, periods, or restructured sentences.
- **In-universe perspective**: Write all descriptions (universe, power, civilization readmes) from an in-universe point of view, as if recorded by an accomplished historian within that universe. No publishing details, no meta-references to books, episodes, or authors. Focus on events, peoples, politics, and technology as historical facts.
- **Readme/description length**: Descriptions must be at least 1/4 page and at most 1 page long (roughly 75-300 words). The short description (`summary`) has about 50 to 90 words in 1 to 4 short paragraphs.
- Write in the language confirmed with the user in Step 1. (Of course keep all YAML keywords in English.)
- **After writing all readme texts, use the `humanizer` skill to refine them** before including them in YAML files.

## Finding New Universes
When looking for civilizations to add, these lists are good starting points:
- https://en.wikipedia.org/wiki/List_of_science_fiction_universes
- https://en.wikipedia.org/wiki/Category:Science_fiction_franchises

## Research Sources (by priority)
1. **Official sources** - Creator-sanctioned content (Memory Alpha, Wookieepedia verified)
2. **Fan wikis** - Memory Alpha, Wookieepedia, various fandom wikis
3. **Wikipedia universe lists** - Check if the universe appears on https://en.wikipedia.org/wiki/List_of_science_fiction_universes or https://en.wikipedia.org/wiki/Category:Science_fiction_franchises for overview info and cross-references
4. **TV Tropes** - tvtropes.org for trope classification, scale comparisons (especially https://tvtropes.org/pmwiki/pmwiki.php/JustForFun/AbusingTheKardashevScaleForFunAndProfit for Kardashev analysis), and cross-universe references. Search via `https://tvtropes.org/pmwiki/search_result.php#gsc.tab=0&gsc.q=<query>` replacing `<query>` with the search term.
5. **Atomic Rockets** - projectrho.com for hard-science worldbuilding data, formulas, and tech classification. Search via `https://www.google.com/search?q=<query>&sitesearch=projectrho.com%2Fpublic_html%2Frocket` replacing `<query>` with the search term.
6. **Original works** - Books, shows, movies, games
7. **Scholarly analysis** - Academic papers on fictional universes
8. **Fan calculations** - Well-reasoned community estimates

## Blocked Websites: Use the Browser
For research use the browser whenever websites block access for command line tools or API access.

- Signs of a block: HTTP 403 or 429, a captcha or "checking your browser" page, an empty or stub page, or a fetch tool that refuses the site (common with Fandom wikis, TV Tropes and Cloudflare-protected sites).
- Do not give up on the source, do not fall back to memory, and do not swap in a weaker source only because the fetch failed. Open the page in the browser and read it there.
- Research subagents follow the same rule. Tell each one in its brief: use the browser when a site blocks. A subagent without browser tools does not settle for mirrors, snippets or memory: it returns the blocked URLs and the open questions to the main agent, which reads those pages in the browser.
- Use the browser for reading only. The reference URL of a datapoint stays the original page URL.
- Do not intrude or hack into systems. Use only what is publicly available. The measure for publicly available is a user with a browser who clicks away ads and cookie banners. No bypassing: do only what a decent user would do.
  - Allowed: opening the page, dismissing ads and cookie banners, scrolling, following links, using the site's own search, solving captchas as a normal user with a browser would solve one.
  - Not allowed: logging in or creating accounts, getting around paywalls or login walls, bypassing captchas by technical means instead of solving them, guessing hidden URLs or parameters, using undocumented APIs, spoofing identity, or anything else that works around an access control.
  - If the information is not reachable this way, it is not publicly available. Say so, and look for another public source.

## TV Tropes Reference Pages by Metric

When researching a civilization, check these TV Tropes pages for cross-universe comparisons and community-sourced data. Start with the universe page, then check metric-specific pages.

### Universe Pages (start here)
All FUTR-tracked universes have dedicated pages:
- Star Trek: https://tvtropes.org/pmwiki/pmwiki.php/Franchise/StarTrek
- Star Wars: https://tvtropes.org/pmwiki/pmwiki.php/Franchise/StarWars
- Warhammer 40K: https://tvtropes.org/pmwiki/pmwiki.php/Franchise/Warhammer40000
- Halo: https://tvtropes.org/pmwiki/pmwiki.php/Franchise/Halo
- Honorverse: https://tvtropes.org/pmwiki/pmwiki.php/Literature/HonorHarrington
- The Culture: https://tvtropes.org/pmwiki/pmwiki.php/Literature/TheCulture
- Orion's Arm: https://tvtropes.org/pmwiki/pmwiki.php/Website/OrionsArm
- Perry Rhodan: https://tvtropes.org/pmwiki/pmwiki.php/Literature/PerryRhodan
- Stellaris: https://tvtropes.org/pmwiki/pmwiki.php/VideoGame/Stellaris
- Traveller: https://tvtropes.org/pmwiki/pmwiki.php/TabletopGame/Traveller

### Kardashev
- https://tvtropes.org/pmwiki/pmwiki.php/JustForFun/AbusingTheKardashevScaleForFunAndProfit — hundreds of civilizations pre-categorized Type 0 through IV+ with wattage thresholds
- https://tvtropes.org/pmwiki/pmwiki.php/Main/DysonSphere — civilizations with Dyson spheres (instant Type II+ indicator)
- https://tvtropes.org/pmwiki/pmwiki.php/Main/RingWorldPlanet — megastructure builders

### Techlevel / Tech Summary
- https://tvtropes.org/pmwiki/pmwiki.php/Main/TechnologyLevels — franchise-specific tech tier systems (e.g. Halo's 7-tier Forerunner scale)
- https://tvtropes.org/pmwiki/pmwiki.php/Main/HigherTechSpecies — relative tech rankings within a universe
- https://tvtropes.org/pmwiki/pmwiki.php/SlidingScale/MohsScaleOfScienceFictionHardness — how "hard" a universe's science is (calibrates tech claims)
- https://tvtropes.org/pmwiki/pmwiki.php/Main/SchizoTech — civilizations with inconsistent tech levels
- https://tvtropes.org/pmwiki/pmwiki.php/Main/LostTechnology — post-collapse civilizations with degraded tech

### Class
- https://tvtropes.org/pmwiki/pmwiki.php/Main/GalacticSuperpower — galaxy-spanning powers (Class 15+)
- https://tvtropes.org/pmwiki/pmwiki.php/Main/SufficientlyAdvancedAlien — godlike civilizations (highest Class)
- https://tvtropes.org/pmwiki/pmwiki.php/Main/VestigialEmpire — declining civilizations with shrinking reach
- https://tvtropes.org/pmwiki/pmwiki.php/Main/StandardSciFiHistory — civilization development stages

### Population
- https://tvtropes.org/pmwiki/pmwiki.php/Main/AbsurdlyHugePopulation — fiction's population numbers with franchise examples
- https://tvtropes.org/pmwiki/pmwiki.php/Main/CityPlanet — ecumenopolis population data (Coruscant, Trantor)
- https://tvtropes.org/pmwiki/pmwiki.php/Main/SciFiWritersHaveNoSenseOfScale — flags implausible numbers, useful for sanity checks

### Planets / Star Systems / Territory
- https://tvtropes.org/pmwiki/pmwiki.php/Main/GalacticSuperpower — territory and planet counts for major empires
- https://tvtropes.org/pmwiki/pmwiki.php/Main/SpaceSector — how fiction divides territory into sectors
- https://tvtropes.org/pmwiki/pmwiki.php/Main/ColonizedSolarSystem — single-system civilizations

### FTL
- https://tvtropes.org/pmwiki/pmwiki.php/Main/FasterThanLightTravel — master page categorizing FTL methods
- https://tvtropes.org/pmwiki/pmwiki.php/Main/FasterThanLightIndex — index of all FTL-related tropes
- https://tvtropes.org/pmwiki/pmwiki.php/Main/SubspaceOrHyperspace — specific FTL implementations per franchise

### Government
- https://tvtropes.org/pmwiki/pmwiki.php/Main/TheEmpire — militaristic expansionist empires
- https://tvtropes.org/pmwiki/pmwiki.php/Main/TheFederation — democratic multi-species unions
- https://tvtropes.org/pmwiki/pmwiki.php/Main/HegemonicEmpire — soft-power empires

### Warships
- https://tvtropes.org/pmwiki/pmwiki.php/Main/StandardSciFiFleet — fleet composition tropes
- https://tvtropes.org/pmwiki/pmwiki.php/Main/SpaceNavy — military space forces

### Civilization Age
- https://tvtropes.org/pmwiki/pmwiki.php/Main/Precursors — ancient advanced civilizations and their capabilities
- https://tvtropes.org/pmwiki/pmwiki.php/Main/TheCycleOfEmpires — rise/peak/decline patterns, helps identify snapshot timing

## Atomic Rockets Reference Pages by Metric

Hard-science worldbuilding reference with formulas, calculations, and tech classification systems. Base URL: `https://www.projectrho.com/public_html/rocket/`

### Kardashev
- `techlevel.php` — Kardashev scale definitions, Traveller RPG TLs, linear vs branched tech trees
- `location.php` — megastructures (ringworlds, pocket universes, Big Dumb Objects)
- `alientech.php` — apes-or-angels spectrum, probability of tech gaps between civilizations

### Techlevel / Tech Summary
- `techlevel.php` — core tech level discussion, franchise-specific tier systems (Traveller, Star Hero)
- `scisociety4.php` — divergent tech paths (green/bio vs gray/mechanical, Shaper/Mechanist)
- `engineintro.php` — Drive Table comparing all engine types by performance (chemical through antimatter)
- `fasterlight.php` + `fasterlight2.php` — FTL drive classification with 3 formal taxonomies (Landis, EMF, Peetes Com)

### Class
- `techlevel.php` — Kardashev and Traveller scales as class proxies
- `stellarempire.php` — empire typologies (Stross, Eisler, Pournelle axes), governance models
- `futurehistory.php` — 9 civilization development stages (solar exploration through transcendence)
- `alientech.php` — forerunner civilizations, Clarke's apes-or-angels framework

### Population
- `empiremap.php` — star density formula (N = R^3 * 0.017), habitable planet formula (N = R^3 * 0.0022)
- `stellarcolony.php` — population growth models (Malthusian exponential, logistic)
- `spacecolony.php` — habitat capacities (O'Neill: 25K-2M, Cole bubbles: up to 10M)
- `modelhistory.php` — mathematical civilization projections (Barnes model, HANDY collapse model)

### Planets / Star Systems / Territory
- `empiremap.php` — star count formulas by radius, expansion rate models, colonization economics
- `colonysite.php` — habitable planet density per cubic light-year
- `planetroles.php` — planet function taxonomy (Capital, Factory, Farm, Military, Mine, Gate, Penal)
- `telecommunication.php` — how communication speed constrains maximum empire size

### FTL
- `fasterlight.php` — FTL physics, causality violations, warp vs jump classification
- `fasterlight2.php` — 3 classification taxonomies: Landis (discontinuous/continuous), EMF (Type 0-III+X), Peetes Com (2x2 matrix)
- `telecommunication.php` — FTL comms framework (2x2: FTL travel yes/no x FTL comms yes/no)

### Government
- `stellarempire.php` — historical empire models mapped to SF (Aztec, Mongol, British trade, etc.)
- `empiredyn.php` — empire rise/fall dynamics, energy-shift instability theory
- `telecommunication.php` — comms speed determines centralization vs autonomy

### Warships
- `astromilitary.php` — fleet organization hierarchy (Task Element through Fleet), ship classification
- `spacewarship.php` — warship design types (laserstar, kinetistar, carrier, lancer, patrol)
- `spacewar.php` — warfare motivations, strategic considerations

### Civilization Age
- `futurehistory.php` — 9-stage development framework
- `modelhistory.php` — mathematical timeline projections (8 tech surges over 300 years)
- `empiredyn.php` — empire duration data, rise/fall cycle patterns

## Common Metrics to Research
For any civilization, try to find data on:
1. Population (total, and breakdown by type if available)
2. Kardashev level (energy usage, technological capability)
3. Class (unified 1-20 scale) and Tech Summary (short text description)
4. Number of inhabited planets/worlds
5. Territory size (if measurable) and Location
6. Age of civilization
7. Key dates (founding, major events)

## Counting Warships
The larger the navy, the larger the smallest ship that counts. Small factions would otherwise get a 0 if they have no capital ships, while large navies would be inflated by thousands of patrol boats and armed transports.

The scale is the military and industrial weight of the power, not its number of star systems. A single-system Dyson civilization with millions of battleships is a capital-ship power, a galaxy-spanning trade league with a few gunboats is not. Judge by the size of the battle fleet, with Kardashev and population as hints.

| Scale of the navy | Smallest ship counted | Example |
|---|---|---|
| Small faction, few or no real warships | armed transports, gunboats, corvettes | Mandalore 19 BBY: Kom'rk-class armed transports |
| Local navy, some dozens of warships | frigates and larger, no transports | The Expanse: Mars 2350 (frigates count) |
| Large navy, hundreds of warships of the wall | light cruisers and larger, no destroyers, frigates or cutters | Honorverse: Manticore 1903 PD |
| Huge navy, thousands of capital ships or more | capital ships only | Galactic Empire 19 BBY: Star Destroyers |

- Never count fighters (single-seat or small-crew starfighters without their own role as a ship).
- Say in the datapoint readme which ship classes were counted and where the cut-off lies (e.g. "armed transports, no capital ships" or "light cruisers and larger"), so the number is read correctly.
- Largest Warship is not affected: it is always the largest class in service.

## Shell Pitfalls
- **Never use brace expansion inside double quotes.** `mkdir -p "path/{A,B,C}"` creates a single literal directory named `{A,B,C}`. Use separate `mkdir -p` calls or unquoted brace expansion instead.

## Quality Checks
- All datapoints MUST have references
- Cross-check Kardashev against Earth today (Reality: Current) (K=0.73) for sanity
- Use existing metrics when possible before creating new ones
- **Always update `showcaseMetrics`** in universe info.yaml to include all metrics with datapoints
- **Images only through Step 7** (the `civgallery` skill): generated with Codex, taken over only on the user's explicit command. No external images in `data/`, no API
- **No files before the signal** (see Step 5)
- **New universes MUST have `tags: [index, new]`** (plus `featured` if chosen); **civilizations get the tags the user chose**
- **The tags question was asked with AskUserQuestion and answered** (see Step 6)
- **All info.yaml files MUST have `created` and `changed` dates** (see content.md Timestamps)
