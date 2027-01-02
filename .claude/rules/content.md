---
paths:
  - "data/**/*"
---

# Content Structure & Organization

## Data Directory Structure
```
data/
├── metrics/{MetricName}/info.yaml
├── proxy/{host}/{path}/{filename}          # Proxied images (see Image Proxy)
├── image-sources.yaml                      # Per-host policy: keep or remove (tools/image-mgmt)
└── universes/
    ├── wanted.yaml                         # Universes we want, home page list (show: true = chip)
    └── {UniverseName}/
        ├── info.yaml
        ├── _artwork/{slug}.{webp,jpg}          # First-party images, generated or hand-made (see Artwork)
        ├── _artwork/unused.yaml                # Metadata of own images that no info.yaml uses
        ├── _powers/{PowerName}/info.yaml
        └── {CivilizationName}/
            ├── info.yaml
            └── {MetricName}/info.yaml  (datapoint)
```

## Naming Conventions
- **Universe folder**: Universe name (e.g., `Star Trek`, `Orions Arm`)
- **Civilization folder**: `{PowerOrCivName} {Year}` (e.g., `Federation 2373`)
- **Power folder**: `_powers/{PowerName}` (e.g., `_powers/Federation of Planets`)
- **Metric datapoint folder**: Must match an existing metric name in `data/metrics/`
- **Civilization `date` field**: Must be parseable as a year

## Markdown in Readmes
- Headings are offset by +2 levels: `#` renders as `<h3>`, `##` as `<h4>`, etc.
- Always start with `#` for top-level headings in readme fields and files 
- Continue with `#` for main sections in readme files considering that:
  - `##` will be really small at effecitvely `<h4>`
  - The page alreads has a page header and the readme part being embedded into the page does not need its own main heading
  - use `##` only if really necessary to sub-devide a section of the readme even further

### Readme Example

```markdown
The Federation of Planets is a union of various species in the Milky Way Galaxy.

# Membership

The Federation was founded in 2161 by United Earth, the Vulcan High Command,
the Andorian Empire, and the Tellarite Confederacy. Member worlds share
resources and knowledge and maintain peace within their territories.

# Starfleet

Starfleet is the exploratory and defensive arm of the Federation.
```

Note: no top-level heading (the page already has one), `#` for sections, `##` only if really needed.

## Short Description

Universe, power and civilization have a short description, `summary` in the info.yaml. It stands at the top of the page beside the main image, so that the tables, powers and pictures start on the first screen. The full description (`readme`) stands further down and stays complete in itself.

- 1 to 4 short paragraphs, about 50 to 90 words together, not much taller than the main image. No headings, lists or tables.
- It says who or what this is and what makes it special, for a reader who does not know the universe. It is also the description for search engines and link previews, so the first sentence has to work alone.
- It contains only facts that are in the `readme` or the datapoints of the entry. Language and tense as in the `readme`.
- YAML form: literal block (`summary: |`) directly before `readme`, or before `verifiedBy`/at the end if the readme is a file.
- Without `summary` the page shows the start of the `readme` at the top (the paragraphs before the first heading, up to 90 words) and the rest below.
- Written by a model for an entry with `verifiedBy`, it is a draft until the human has read it. Show it in the chat.

## Language

One universe, one language.

- A universe folder has exactly one language. It is set with `language` in the info.yaml of the universe (`en` or `de`), without it the universe is English.
- The language fixes all content of the universe: short descriptions and readmes of the universe, its powers, civilizations and datapoints, free-text values of datapoints (see below), image captions and descriptions, and its social media posts with their questions and polls (`tools/social`). No mixing of languages inside a universe.
- If a universe is to be shown in another language, it gets a universe folder of its own. It is not a translation layer over the first one: the two are separate universes and are handled separately, so a presentation in another language can also differ in content (other lore, other values).
- Perry Rhodan exists in German only (`language: de`), because it is a German series.
- Free-text values (`value` of a metric with `type: text`, e.g. Tech Summary) are written in the language of the universe: "Transitionstriebwerk, Energieschirme, Impulsgeschütze und Positroniken." in Perry Rhodan.
- Not translated: names of metrics, the level names of scales in a readme ("Domain 13 Galactic Power", "TL 9 FTL"), values that a metric defines itself (numbers, levels, fixed lists), tags and file names.

## Timestamps
All info.yaml files MUST have `created` and `changed` date fields (format: `YYYY-MM-DD`):
- **New files**: Set both `created` and `changed` to today's date
- **Modified files**: Update only `changed` to today's date (never change `created`)

## Editors, Researched and Verified
`editors` applies to every info.yaml. `researchedBy`, `verifiedBy` and `rejectedBy` apply to the entries of the universes (universe, power, civilization, datapoint), not to metrics.

- `editors` names who is **responsible**. It always contains names of humans only, e.g. `[wolfspelz]` (GitHub username). A human is always responsible, also for content that a model or crawler produced on their behalf. Never write a model or agent into `editors`.
- `researchedBy` names who **researched** the entry: a human (GitHub username) or an agent (`<vendor>-<model-and-version>`, e.g. `anthropic-claude-opus-5-5`, the actual model ID with its version). It is a single value.
- `verifiedBy` names the human who **checked the entry and stands for it** (GitHub username). It is the gate for publication: only entries with `verifiedBy` are in the default view of the website. An entry without it is unverified, whatever else it says.
- `verifiedBy` stands for a human who looked at this entry one by one. A model writes it only with the name of a human who reviewed that entry individually in the same session (e.g. the `newciv` skill), never for entries nobody looked at and never for many files at once. Approving must not become rubber-stamping.
- An entry counts as verified only if its civilization and its universe are verified too. A new universe or civilization that is not verified keeps everything below it out of the default view.
- `rejectedBy` (with optional `rejectedReason`) marks an entry a human turned down. The file stays, the entry is in no view. Only the Incoming page shows it and can bring it back.

The website has three views (switch in the header, `?view=verified|unverified|all`): Verified (default), Unverified (only entries without `verifiedBy`) and All (both, the unverified ones marked). On localhost the unverified entries have an editorial menu (approve, reject) that writes `verifiedBy` or `rejectedBy` into the info.yaml, and `/Incoming` lists everything that is open or rejected. The public site only reads. Decisions are committed like every other change of the data, other people send them as a pull request.

Examples:
- By a human, or by a model with an individual review by the human (e.g. the `newciv` skill, where the user decides on every value): `editors: [wolfspelz]`, `verifiedBy: wolfspelz`.
- Researched by a model without an individual review, in bulk or entered right after its research: `editors: [wolfspelz]`, `researchedBy: anthropic-claude-opus-5-5`, no `verifiedBy`. A human approves it later on the website.

- A model only fills gaps this way. It does not write new values over an entry that has `verifiedBy`. If research disagrees with a verified value, report it instead.
- A decision (`verifiedBy`, `rejectedBy`) is not a change of the content, `changed` stays as it is.
- When changing an existing file, keep the `editors` entries that are already there and add the new responsible human if they are not listed.

## YAML Schemas

### Metric (`data/metrics/{MetricName}/info.yaml`)
```yaml
title: Population              # Display name
created: 2026-02-04
changed: 2026-02-04
type: number                   # Data type
unit: People                   # Unit of measurement
range: "0-1e12"                # Optional range
tags: [index, featured]        # index=show in index, featured=shown on the start page
order: 0.0                     # Sort order (lower = earlier)
icons: [https://...]           # Icon URLs
images:
  - src: https://...           # Direct image URL
    text: "Caption"            # Caption, one line
    description: |             # What the picture shows, more than the caption (see Image Descriptions)
      One or more paragraphs.
    link: https://source       # Source page URL (required)
    author: "Artist Name"      # Creator/artist (required if known)
    license: "CC BY-SA 4.0"    # Short license identifier
    legal: "https://creativecommons.org/licenses/by-sa/4.0/"
    tags: [main]               # "main" = primary/tile image for lists
links:
  - src: https://...
    text: "Link text"
references:
  - src: https://...
    text: "Reference text"
editors: [github_username]
readme: |                        # Optional, readme.md file prevails
  Markdown description
```

**Symbols are required.** Every metric has symbol drawings (SVG files in the metric folder) and a `symbols` section in its info.yaml. When creating a new metric, create its symbols in the same step. Format and style: `data/metrics/readme.md`, section Symbols.

### Universe (`data/universes/{UniverseName}/info.yaml`)
```yaml
title: Star Trek
created: 2026-02-04
changed: 2026-02-04
tags: [index, featured]
order: -1000                   # Negative = sort earlier
showcaseMetrics: [Population, Planets, Kardashev]  # Metrics shown in tables
calendar: { before: BBY, after: ABY, zero: true }  # Optional, see Calendar below
language: de                                      # Optional, see Language below
icons: [https://...]
images:
  - src: https://...           # Direct image URL
    text: "Caption"            # Caption, one line
    description: |             # What the picture shows, more than the caption (see Image Descriptions)
      One or more paragraphs.
    link: https://source       # Source page URL (required)
    author: "Artist Name"      # Creator/artist (required if known)
    license: "CC BY-SA 4.0"    # Short license identifier
    legal: "Full license text or URL"
    tags: [main]               # "main" = primary/tile image for lists
links:
  - link: https://official-site.com
    text: "Official Website"
editors: [github_username]
researchedBy: github_username  # Optional, who researched the entry (human name or agent model and version)
verifiedBy: github_username    # The human who checked the entry. Without it the entry is unverified and not in the default view
summary: |                     # Short description beside the main image (see Short Description)
  One to four short paragraphs.
readme: |                        # Optional, readme.md file prevails
  Markdown description
```

#### Calendar

Dates (the civilization `date` and datapoints of metrics with `unit: Year`, e.g. Founding Date, FTL Date) are always stored as signed numbers in the universe's own year count: 19 BBY is `-19`, 2000 BCE is `-2000`, 1903 PD is `1903`. The optional `calendar` of the universe only names them on the site:

- `before`: label of years below 0 (`BBY`, `BCE`): `-19` reads "19 BBY". Without it, years below 0 keep a minus and get the `after` label: `-141` reads "−141 PD".
- `after`: label of year 0 and later (`ABY`, `PD`, `AT`). Leave it out to show plain numbers (Reality: "1850").
- `zero`: whether a year 0 exists (BBY/ABY: `true`, BCE/CE: `false`). Default `true`. Informational, for durations across year 0.

Only one calendar per universe, no calendar per civilization. Universes without a calendar show plain numbers. Calendars are not converted into each other, and different year lengths are ignored.

### Power (`data/universes/{Universe}/_powers/{PowerName}/info.yaml`)
```yaml
title: Federation of Planets
created: 2026-02-04
changed: 2026-02-04
tags: [index]
order: 0.0
images:
  - src: https://...           # Direct image URL
    text: "Caption"            # Caption, one line
    description: |             # What the picture shows, more than the caption (see Image Descriptions)
      One or more paragraphs.
    link: https://source       # Source page URL (required)
    author: "Artist Name"      # Creator/artist (required if known)
    license: "CC BY-SA 4.0"    # Short license identifier
    legal: "Full license text or URL"
    tags: [main]               # "main" = primary/tile image for lists
links:
  - src: https://...
    text: "Wiki link"
editors: [github_username]
researchedBy: github_username  # Optional, who researched the entry (human name or agent model and version)
verifiedBy: github_username    # The human who checked the entry. Without it the entry is unverified and not in the default view
summary: |                     # Short description beside the main image (see Short Description)
  One to four short paragraphs.
readme: |                        # Optional, readme.md file prevails
  Markdown description
```

### Civilization (`data/universes/{Universe}/{CivilizationName}/info.yaml`)
```yaml
title: Federation 2373         # Display name (often includes year)
created: 2026-02-04
changed: 2026-02-04
date: 2373                     # Year or time period (required)
power: Federation of Planets  # Reference to power folder name (optional)
tags: [index, featured]
order: 100.0
images:
  - src: https://...           # Direct image URL
    text: "Caption"            # Caption, one line
    description: |             # What the picture shows, more than the caption (see Image Descriptions)
      One or more paragraphs.
    link: https://source       # Source page URL (required)
    author: "Artist Name"      # Creator/artist (required if known)
    license: "CC BY-SA 4.0"    # Short license identifier
    legal: "Full license text or URL"
    tags: [main]               # "main" = primary/tile image for lists
links:
  - src: https://...
    text: "Link text"
editors: [github_username]
researchedBy: github_username  # Optional, who researched the entry (human name or agent model and version)
verifiedBy: github_username    # The human who checked the entry. Without it the entry is unverified and not in the default view
summary: |                     # Short description beside the main image (see Short Description)
  One to four short paragraphs.
readme: |                        # Optional, readme.md file prevails
  Markdown description
```

### Datapoint (`data/universes/{Universe}/{Civilization}/{Metric}/info.yaml`)
```yaml
created: 2026-02-04
changed: 2026-02-04
value: 150                     # Main measured value (required)
min: 100                       # Lower bound (1 std deviation)
max: 200                       # Upper bound (1 std deviation)
confidence: canon              # See confidence levels below
tags: [index]
order: 0.0
references:                    # REQUIRED: must cite sources
  - link: https://en.wikipedia.org/...
    text: "Wikipedia - Source"
  - link: https://memory-alpha.fandom.com/...
    text: "Memory Alpha"
images:
  - src: https://...           # Direct image URL
    text: "Supporting image"   # Caption, one line
    description: |             # What the picture shows, more than the caption (see Image Descriptions)
      One or more paragraphs.
    link: https://source       # Source page URL (required)
    author: "Artist Name"      # Creator/artist (required if known)
    license: "CC BY-SA 4.0"    # Short license identifier
    legal: "Full license text or URL"
    tags: [main]               # "main" = primary/tile image for lists
editors: [github_username]
researchedBy: github_username  # Optional, who researched the entry (human name or agent model and version)
verifiedBy: github_username    # The human who checked the entry. Without it the entry is unverified and not in the default view
readme: |                        # Optional, readme.md file prevails
  Explain HOW the value was derived.
  Include calculations if applicable.
```

### Confidence Levels

Ordered from most to least reliable:

- `canon` - Directly stated in official primary canon sources (movies, TV shows, published novels in the main series). The value is explicitly given, not interpreted.
- `semiCanon` - From secondary canon sources that are not fully authoritative: RPG sourcebooks, technical manuals, creator interviews, companion guides, decanonized material (e.g., Star Wars Legends), or spinoff series with ambiguous canon status.
- `calculated` - Mathematically derived from canon or semiCanon values using straightforward formulas. The inputs are reliable, only the derivation step is added.
- `informedGuess` - Educated estimate based on substantial research. No direct source states the value, but multiple contextual clues point toward it.
- `calculatedGuess` - A calculation where one or more inputs are themselves guesses. The math is sound but the assumptions are uncertain.
- `wildGuess` - Rough order-of-magnitude estimation with little supporting evidence. Used when a value is needed but sources are scarce or contradictory.

## Image Sources

**Preferred sources:**
1. **Wikimedia Commons** - Free, embeddable, well-licensed images
2. **Wikipedia** - Direct image links (upload.wikimedia.org)
3. **Official promotional images** - Press kits, official sites with permissive policies
4. **Internet Archive** - Historical images, screenshots

**Never use:**
- Cosplay or fan costume images
- Fandom wiki image URLs for embedding (they block external embedding via CSP)

**Fandom wikis are fine for:**
- `links` and `references` fields (text links, not embedded images)
- Research and fact-checking

**Image requirements:**
- Verify the image can be embedded (test from different origin)
- All images MUST have complete attribution: `src`, `link`, `author`, `license`, `legal`
- If the universe has an `image-rights.md` (`data/universes/<universe>/image-rights.md`), a rights holder has given permission: read it before adding or changing an image and use its fields, including `permission`
- Never write "Fair Use" in `legal`. For copyrighted images use the Bildzitat (§ 51 UrhG) wording from CLAUDE.md, section Image Rights

**Image Descriptions:**
- Every image has a caption (`text`, one line). Every own image (artwork) also gets a `description`: a text block of one or more paragraphs about the scene, in the language of the caption.
- The description says what the caption has no room for: where and when the scene is, who and what is in the picture, what happens, and what it means in the lore of the universe. It describes the scene, not the picture as a picture: no notes on style, light, camera, generation or reconstruction (those stay in the prompt and in the catalog of the gallery).
- Present tense: what happens in the scene and what follows from it is told in the present ("the ship lifts off", "In 2161 the Andorian Empire joins ..."). Past tense only for what lies before the scene. It ties what one sees to the lore and, where there is one, ends with what the scene means for the civilization. More in `tools/social/descriptions.md`.
- It is written when the picture is generated, by whoever writes the prompt, and shown to the user together with the picture for approval. `image-mgmt.py add` refuses an image without a description.
- Older images have no description yet. An image gets one at the latest when it is planned for publication (social media, see `tools/social/descriptions.md`): `image-mgmt.py describe` writes it into every file that uses the image.
- Descriptions and the questions of posts have a high bar: thorough research and a brainstorming first, specific facts a fan may not know, not only what is well known (`tools/social/descriptions.md` and `tools/social/questions.md`, sections How and The bar).
- Facts in a description are checked like facts in a readme: against the entity's page and its sources, and by new research (web, the browser if a site blocks) where the page does not cover the scene. Nothing is invented to fill the text.
- A description written by an agent is a draft until a human has read it. Posts are reviewed by a human before they are published.
- YAML form: a literal block (`description: |`), indented two spaces deeper than the key. Line breaks and blank lines between paragraphs stay. Never write the block by hand, use `image-mgmt.py add` or `describe`.

**Adding images to existing entities:**
- When adding images to an already existing universe, power, or civilization, include ALL existing images together with the new candidates in the image selector
- This lets the user reorder, deselect old images, or interleave new ones with existing images
- The output of the image selector replaces the entire `images:` list in info.yaml

**Image selector usage:**
- Pipe JSON directly into the selector instead of creating temp files:
  `echo '<json array>' | python tools/imageselector/imageselector.py`
- Do NOT create temporary JSON files for image selection

## Image Proxy

Wikimedia/Wikipedia images often block external embedding. Download these to a local proxy folder.

**Pattern:**
- Original URL: `https://upload.wikimedia.org/wikipedia/commons/d/d5/Example_Image.PNG`
- Local path: `data/proxy/upload.wikimedia.org/wikipedia/commons/d/d5/Example_Image.PNG`
- Reference in YAML: `/proxy/upload.wikimedia.org/wikipedia/commons/d/d5/Example_Image.PNG`

The local path mirrors the original URL structure (preserving slashes).

**Steps:**
1. Create directory: `mkdir -p "data/proxy/{host}/{path}"`
2. Download the image: `curl -L -o "data/proxy/{host}/{path}/{filename}" "{url}"`
3. Reference with `/proxy/...` URL in the `src` field (served by ProxyController)
4. Keep the original Wikimedia Commons page in the `link` field for attribution

**Example:**
```yaml
images:
  - src: /proxy/upload.wikimedia.org/wikipedia/commons/d/d5/The_Honor_Harrington_Universe.PNG
    text: Map of the Honorverse
    link: https://commons.wikimedia.org/wiki/File:The_Honor_Harrington_Universe.PNG
    author: "Michał Świerczek"
    license: "CC BY-SA 3.0"
    legal: "https://creativecommons.org/licenses/by-sa/3.0/"
```

## Artwork (first-party images)

Images we made ourselves, generated with ChatGPT or hand-made, live in
`data/universes/{UniverseName}/_artwork/{slug}.webp` (or `.jpg`) and are served at `/universes/{universe-slug}/artwork/...` by ArtworkController
(universe-slug: the universe folder name in lower case, other characters than a-z and 0-9 become `-`, e.g. `warhammer-40-000`).
The folder `_artwork` starts with `_` like `_powers`, so it is not loaded as a civilization. The URL keeps `/artwork/` without underscore.
The proxy folder is only for copies of external URLs and keeps their path.

All own images of a universe live in its `_artwork` folder. Their metadata is either in the info.yaml of the universe, power or civilization that uses them, or, for images that no entity of the universe uses, in `data/universes/{UniverseName}/_artwork/unused.yaml` (same block format, sorted by src, no `main` tag), so captions and prompts survive without git history. The Image Sorter (localhost, `/ImageSorter`) shows these in its "Unbenutzt" area: images moved there are written to unused.yaml, images used again leave it. Dragging an image from "Unbenutzt" into the trash can below it deletes it for good after a confirmation dialog: the file (own artwork or proxy copy) and its entry in unused.yaml; if an info.yaml, readme or other yaml/markdown file in `data/` still mentions the image, only the entry in unused.yaml goes and the file stays. `image-mgmt.py remove` moves the metadata of artwork that becomes unused there too. The site does not read the file.

Generated images carry a caption, a description of the scene, this attribution and the prompt used:
```yaml
  - src: /universes/honorverse/artwork/honor-beneath-manticoran-warships.jpg
    text: "Honor beneath Manticoran warships - illustration"
    description: |
      What the picture shows, in one or more paragraphs (see Image Sources, Image Descriptions).
    link: /universes/honorverse/artwork/honor-beneath-manticoran-warships.jpg
    author: Heiner Wolf (generated with ChatGPT)
    license: CC BY-SA 4.0
    legal: "https://creativecommons.org/licenses/by-sa/4.0/"
    prompt: "the final prompt, so the image can be regenerated"
```

Images are not replaced: copyrighted images are removed from the proxy or from hotlinking, and own images are added to the artwork folder as a separate step. Which hosts may stay (`keep`) and which must go (`remove`) is decided per host in `data/image-sources.yaml`. Use `tools/image-mgmt/image-mgmt.py` for both
(`inventory` lists the images with their policy, `remove` drops one, `add` stores a file as artwork and writes its block; it keeps JPEG and WebP files unchanged and turns PNG and any other format into a WebP, where an 8-bit alpha channel stays); never write
these blocks by hand.

## Allowed Tools
- `python -m json.tool` may be used freely for formatting/validating JSON without asking for permission
