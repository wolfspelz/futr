---
name: civgallery
description: Research, generate and refine the image galleries and emblems of a FUTR civilization with Codex, then take them over on command
argument-hint: [civilization]
---

# Civilization Gallery - Image Research and Generation

Create the image galleries of a civilization: three series of ten images (Life, iconic motifs, industry and spaceflight) and its emblems. Life is the daily life of the population: typical members of the population in their normal routines, in the fantastic, futuristic surroundings of their civilization at this date. It follows the FUTR image style and workflow in `style.md` and `workflow.md` of this skill folder and uses the mechanics of the `image` skill.

The skill runs on its own for an existing civilization, and it is called by `newciv` as its Step 7 after a new civilization is written.

**IMPORTANT: Read these files completely before starting:**
- `.claude/skills/civgallery/style.md` (Leitbild, content and style of the images)
- `.claude/skills/civgallery/workflow.md` (research, series planning, checks, catalog)
- `data/universes/{Universe}/image-style.md`, if it exists (image style guide of the universe: its ships, peoples, places, and the faults found in earlier galleries)
- `.claude/skills/image/SKILL.md` (rules and sections Job Folder, Generate, Check, Add)
- `.claude/rules/content.md`, section Artwork, and CLAUDE.md, section Image Rights

## Input
A civilization that exists under `data/universes/{Universe}/{Civilization}/`, given by name, path or FUTR link. When called from `newciv`, it is the civilization just written.

Run on its own: identify universe, power and civilization from the argument. If it is ambiguous or the civilization does not exist, ask. This skill does not create or change civilizations, powers, universes or datapoints. It only adds images, and only at the takeover.

## Overview
Two stops: after the image research (Step 2) and after the first round of images (Step 5). Between them everything runs automatically. Nothing is written under `data/` before the takeover command (Step 7), except agreed additions to the image style guide of the universe (Step 6).

Job folder: `output/imagegen/{universe-slug}/{civilization-slug}/` (gitignored), with `refs/`, `research.md`, `motifs.md`, the job files, the images and `catalog.md`. If the folder already holds an earlier run, continue it: read `research.md`, `motifs.md` and `catalog.md` and tell the user where the run stands instead of starting over. The Life series was called "typical" before 2026-12-18: an earlier run keeps its `typical-NN` IDs and file names, and artwork already taken over is not renamed.

## Style and Workflow Documents
Two files in this skill folder are the user's documents. They stay files of their own. Do not copy their rules into this skill and do not change them unless the user asks.

- `style.md`: Leitbild with the four check questions, the Techlevel criteria for each image, styles A, B and C, lettering and insignia, the look of emblems. It applies to every single image and has precedence. **It is the only one of the two that the Codex children see.**
- `workflow.md`: the orchestration. Research, Techlevel findings before the choice of motifs, the three series, the style decision and balance, the checks after each generation, emblems, catalog and export control. Only you read it. Never hand it to a child.

"The workflow document" below means both files together.

**Image style guide of the universe:** in addition to `style.md`, read `data/universes/{Universe}/image-style.md` of the universe the images are generated for, if the file exists. It holds what is specific to this universe: ship forms and their geometry, the look of its peoples, places and architecture, what is canon, what the user decided and what earlier galleries taught. It complements `style.md` and is binding for research, motif planning, prompts and checks. Where the two differ, `style.md` wins, and you tell the user. Its rules that touch a motif are spelled out in the prompt of that motif, like the rules of `style.md`. If the universe has no such file, say so in the research presentation (Step 2) and go on with `style.md` alone. Do not create or change the file on your own: additions are proposed after each refinement round and written only after the user agrees (Step 6).

**Read all of them again, completely, at three points** (`style.md`, `workflow.md` and the image style guide of the universe), also if you read them earlier in the session. The session is long, and a summary of a document is not the document:
1. before the motif planning (Step 3)
2. before checking the first image of a round (Step 4, and every later round)
3. at the start of the refinement (Step 6), and again whenever the session was resumed or compacted

The workflow document is binding for Leitbild, the four check questions, the Techlevel check, the three series, styles A, B and C, lettering and insignia, the checks after each generation and the catalog. It was written for a chat session, so in this skill the following replaces its release and download rules:

| Workflow document | In this skill |
|---|---|
| Production only after an explicit release per step | One release for everything: after the user's command in Step 2, motif planning and the first round of series 1, 2 and 3 and the emblems run without asking. Do not stop for approval of the motif lists or between the series. |
| Step 4, emblems | Emblems and logos are part of the image research. In Step 2 the researched candidates are presented, then discussed, researched again or given a template image by the user. The emblems are then made in the first round together with the series. |
| Chat download names, ZIP | Do not apply. The files live in the job folder under their export names. |
| Uploaded templates | Reference images are files in `refs/`, passed to Codex with a role each. |
| YAML entries in the catalog | The catalog lists the target entity per image. The yaml is written by `image-mgmt.py add` at the takeover, not by hand. |

## Workflow

### Step 1: Research (automatic)
1. **Reuse what is known.** Read the image style guide of the universe (`data/universes/{Universe}/image-style.md`) first, if it exists: its findings are known and are not researched again, and its open points show where research is still needed. Then read the files of the civilization: the readme texts of universe, power and civilization, the datapoints with their readmes (Techlevel, Tech Summary, Population, Warships, Largest Warship, Location and others), the `sources` list of the universe and the existing `images:` lists and `_artwork/` of the universe, so the new motifs do not repeat existing images. When called from `newciv`, also use everything found in that session. Do not research again what is already known.
2. **Own image research.** Research what the texts do not answer: what things look like.
   - the list of recognition motifs (Wiedererkennungsmotive) of the workflow document: ships and ship classes, stations, places, planets, buildings, species, uniforms, palette, design language, typical technology, famous events, each with source and whether it fits the date of the civilization
   - the figure reference (Figurenreferenz) for every species and people that can appear
   - the daily life of the population at this date, for the Life series: who the population is (one people or several, and in which proportions), and which normal routines exist. Ordinary life (home, food, family, travel, market, school, leisure, festivals) and working life (researchers and scientists, engineers and technicians, and the other trades that mark this civilization), in the capital and on the main planets as well as on fringe planets, in colonies, on stations and ships. Per routine: who does what, where, with which technology, with source or marked as reconstructed.
   - iconic motifs of this civilization and of the work it comes from (film, series, book, game, comic) at this date: the scenes people recognize, important turning points and decisive scenes, each with the work, the place in it (film, episode, volume) and whether it fits the date of the civilization
   - from both, a list of scene candidates for the three series
   - **emblems and logos** of universe, power and civilization at this date: insignia, coats of arms, flags, seals, logos of the state, its fleet, factions and institutions, and the logo of the universe itself. Per find: what it is, whose it is, from when to when it is valid, whether it fits the date of the civilization, source. Note where the design changed between epochs or works, and where nothing is documented.
   - **reference images** for them: download the best picture per ship class, place, building, species, uniform, emblem and logo into `refs/` of the job folder, with a `refs/index.md` (file, what it shows, source URL, fits the date yes or no). Prefer official material. Reference images are never copied to `data/` and never shown on the site.
   - Section Blocked Websites of the `newciv` skill applies. Research subagents are allowed.
3. **Combine both** into `research.md` in the job folder: findings that matter for the choice of motifs, in German, with sources, plus recognition motifs, figure reference and Techlevel findings (what is common technology, special use or rare privilege).

### Step 2: Research Presentation and Refinement (HARD STOP)
Show the results of the image research and wait. Nothing is generated before the user's command.

Present, in German, compact and with the pictures embedded (absolute paths of the files in `refs/`) and their source links:
- recognition motifs, with their reference images
- figure reference per species and people, with their reference images
- scene candidates for the three series (Life, iconic, industry), for Life with the routine, the people shown and the place (capital, main planet, fringe planet, colony, station, ship)
- emblems and logos of universe, power and civilization, with the pictures found and their validity at the date
- gaps: what could not be documented or has no usable picture
- links to `research.md` and `refs/index.md`

**Emblem question, in the same message:** first present the researched emblem candidates, then ask. Show every candidate of the research as its own entry: name, whose it is, the description from the source, validity at the date of the civilization, source, and the picture found (embedded, absolute path in `refs/`) or "no picture found". Include the candidates that do not fit the date and say why they do not. Then propose which of them to generate and say for each what could serve as its template: a picture of the research, the text description only, or nothing usable. The user then decides per emblem: discuss the candidates, send you back to research (other emblems, better pictures, other sources), pick a picture of the research as template, or give an own template image (Vorlagenbild) as a local file. Do not ask for template images without showing the candidates first. An emblem needs a template image. Without one no emblem is generated. The only exception: the user says explicitly that an emblem is to be made without a template (e.g. as a free design, from a description they give, or from a picture of the research they pick). Do not assume this, and do not substitute a picture from your own research for the user's template on your own. Do not ask again for templates the user already gave, or if the user already said that no emblem is wanted.

**Research refinement:** then work on the research together with the user, as often as they want: search for new data, new impressions, new scenes, new example images, other emblems, drop or correct findings. The user may also add own pictures and ideas. After each round update `research.md` and `refs/`, show what changed and wait again.

**The command:** the stop ends only when the user explicitly says to generate the image galleries now (e.g. "erzeuge die Bilder", "generiere die Galerien", "leg los mit den Bildern"). Approving a finding, answering the emblem question or providing a template image is NOT the command. If emblems are wanted and a template image is still missing when the command comes, say so once and ask whether to wait for it, go without that emblem or make it without a template.

After the command, Step 3 and Step 4 run without further questions.

### Step 3: Motif Planning (automatic)
Read `style.md`, `workflow.md` and the image style guide of the universe again first (see Style and Workflow Documents).

From the research as refined with the user, write `motifs.md` in the job folder: the three motif lists with the stable IDs `life-01` to `life-10` (series Life), `iconic-01` to `iconic-10`, `industry-01` to `industry-10`. Per motif: German title, scene, style A, B or C with one reason sentence, Techlevel and epoch, what is documented and what is reconstructed, the answers to the four check questions, the recognition motif, the species with their figure reference, the reference files with their roles, the planned lettering and insignia (usually none). For the Life series, first write the list of normal routines of this civilization into `motifs.md` as the workflow document asks (section Serie 1), then choose the ten motifs from it, spread over areas of life, trades and places, with typical members of the population as it is composed. Per Life motif also note the routine, who is shown and the place. Plan about 10 A, 10 B and 10 C over all 30. Check every draft against the Leitbild and the Techlevel check and replace drafts that fail before any image is generated.

### Step 4: First Round (automatic)
- One job file and one Codex child per motif as in the `image` skill, sections Job Folder and Generate. Format 16:9. Export names as in the workflow document, e.g. `earth-alliance-2245-iconic-03-hyperion-cruiser.png`, later versions `-v02`, `-v03`.
- The image prompt in the job file is written in English and carries, spelled out: the scene, universe, power and date, the recognition motif, the features of the world, the figure reference of every species in the picture, the concrete technical solution and its exclusions from the Techlevel check, the chosen style with its full name ("A – Natürlich brillant", "B – Kräftige Reportage" or "C – Gebraucht") and its visible realization, the photographic base, and the lettering and insignia decision.
- **Each job file names `style.md` for the child**: its absolute path, with the instruction to read it completely before generating. For series images the section "Embleme" does not apply, for emblems the sections on the Techlevel check and on styles A, B and C do not apply. The job file also says: the child generates exactly the one image of this job, and where the job file and `style.md` differ, the job file wins and the child reports the difference. `workflow.md` is never named in a job file.
- **Each job file also names the image style guide of the universe for the child**, if it exists: its absolute path, with the instruction to read it completely before generating, after `style.md`. The same rule applies: where the job file and the guide differ, the job file wins and the child reports the difference.
- **Style A is the realistic photograph and must look clearly different from B.** For an A motif the prompt carries the realism paragraph of `style.md` (section Variante A) spelled out: matt and used surfaces, matt floors without mirror reflections, no glowing edges, light strips, glow or lens flares, holo displays wherever the scene needs them, without special restraint, dominating the picture only where the scene requires it (e.g. a large holo advertisement), translucent and in natural colours instead of a uniform blue, visible energy fields only where the scene needs them and then small and faint, few recognizable light sources with real shadow, natural focal length, light film grain, restrained natural colours. Functional light that belongs to a recognition motif (e.g. an engine glow) stays, but small and faint, and the prompt says so, so that the child sees no contradiction. For an A motif no block of the prompt may ask for the opposite: write modernisation and technology by form, material and function, without "smooth", "gleaming", "glowing" or "energy fields" as a general wish.
- **Style C is the used look.** For a C motif the prompt carries the section Variante C of `style.md` spelled out and placed in the concrete scene: where the wear from use is, in which corners and under which equipment dirt and a stray part lie, which plates carry patina, a welded patch or a retrofitted part, where a line runs on the outside. It says explicitly: used, not broken, not dirty overall, not new and not shiny, and the technology stays that of the Techlevel. The photographic rules of A apply to C as well. The wear lies on modern technology, and the prompt says so with its exclusions: no rust as a surface colour (at most a small trace at an edge or seam), no lattice masts, truss scaffolds, antenna clusters, pipe bundles, hoses, ladders or railings of present-day build, no tin robots; retrofits and outside lines are closed, smooth units and flat conduits in the design language of the world.
- The prompt in the job file still carries the style and the Leitbild points spelled out, and the rules of the image style guide of the universe that touch the motif (e.g. the geometry of a ship form, the look of a people). `style.md` and the guide are the child's background, not a replacement for the prompt.
- Run the series in order (Life, iconic, industry), at most five children at a time.
- In the same round generate the emblems settled in Step 2, by Step 4 of the workflow document: square PNG with real alpha channel, the user's template image as reference 1 (silhouette, colours, proportions), with the alpha check. IDs `emblem-01`, `emblem-02` and so on.
- Before checking the first image, read `style.md`, `workflow.md` and the image style guide of the universe again (see Style and Workflow Documents).
- After each image: the check of the `image` skill, plus the rules of the image style guide of the universe for everything the image shows (ships, peoples, places), plus the four check questions, the six Techlevel criteria, the figure control (every recognizable figure against the figure reference, also small ones in the background), style, lettering and insignia, and the small web view. Style check for A: mirror floors, glowing edges, holo displays that dominate the picture without the scene requiring it or are all blue, or a render look are a deviation and are corrected. After the round put the A and the B main versions side by side: if the two groups do not differ at first sight, correct the A images. Style check for C: the place must read as used (abrasion, dirt in corners and under equipment, patina, single repairs) and never as broken, derelict or dirty overall; a C image that looks new and clean, one that looks like a ruin, or one whose technology looks old or like present-day industry (rusty surfaces, lattice masts, hoses, tin robots), is a deviation. On a deviation start a targeted correction and repeat the full check, at most two corrections per motif in this round. A motif that still fails is shown as open with its gap named, never counted as finished.
- Keep `catalog.md` in the job folder up to date while generating: per version the export file, motif ID, German title, style and reason, caption, description (the text for `description` in the image block: the scene in the lore, one or more paragraphs, written with the image and checked against it, see `.claude/rules/content.md`, Image Descriptions), alt text, the exact prompt (from the prompt file), the references used, the check result and the status (main version, variant, failed, dropped). Add the style balance (A, B and C per series and in total).

### Step 5: Presentation (HARD STOP)
Show the user all main versions grouped by series, and the emblems: image (embedded, with absolute path), motif ID, title, caption, description, style, recognition motif, and open points where a check did not pass. Add the style balance and links to `catalog.md` and `motifs.md`. Then end the turn and wait.

### Step 6: Interactive Refinement
Read `style.md`, `workflow.md` and the image style guide of the universe again at the start of the refinement (see Style and Workflow Documents). Job files of refinement runs name `style.md` and the image style guide of the universe for the child as in Step 4.

The user refers to single images or to groups ("iconic-03", "all industry images", "everything with Minbari"). Possible requests:
- **change**: new version from the chosen version (it is reference 1), the task names the change and what must stay
- **replace**: a new motif under the same ID, planned and checked as in Step 3
- **drop**: mark the motif as dropped in the catalog. Files of earlier versions stay.
- **add**: further motifs or variants, with new IDs or version numbers
- **emblems**: the emblems of the first round are refined like the other images. For a further emblem the emblem question of Step 2 applies: present the researched candidates, then discussion, new research or a template image from the user.

Apply each request to all images of the named group, run the full check again, update catalog and style balance, show the changed images and wait. Repeat as often as the user wants. Never decide yourself that the refinement is over.

**Additions to the image style guide of the universe, after each refinement round:** in the same message that shows the changed images, propose what the round taught for `data/universes/{Universe}/image-style.md`. Only what holds for the universe beyond this one civilization and this one image: a rule the user stated, a correction that had to be made on several images, a fault the image model repeats, a point of canon that was settled, an open point that is now closed. Per proposal: the section it belongs to, the wording in the language of the guide, its mark (canon, the user's decision, experience from corrected images) and the images it comes from. Also name entries of the guide that the round showed to be wrong or too narrow, with the proposed change. If the round taught nothing for the guide, say so in one sentence. Write nothing before the user agrees; the user can accept, change or reject each proposal. After agreement, enter the accepted proposals, add a line to the change log of the guide and show what was entered. If the universe has no guide yet, propose to create one with these entries. This file is the one exception to the rule that nothing is written under `data/` before the takeover. Do NOT commit.

### Step 7: Takeover (only on explicit command)
Nothing is written under `data/` before the user explicitly says to take the images over (e.g. "übernehmen", "take over"). Approving or praising an image is not the command.

- **Target**: the user can name universe, power or civilization, for all images, for a group or per image. **Default is the universe** if nothing is said.
- Take over the main versions that are not dropped and not open, in the order of the series, unless the user names a selection or an order. Tell the user which open motifs are left out.
- Per image as in the `image` skill, section Add: `--entity` is the target folder, `--text` the caption in the language of the readme texts of the target (when called from `newciv`: the language confirmed there) and without any added notes on style, reconstruction or flashback (never "(Stil C, gebraucht)", "(frei rekonstruiert)", "(freier Entwurf)", "(Rückblick)", "free interpretation" or similar, such notes belong only in `catalog.md` and `motifs.md`; a year may stay), `--description-file` the description of that version from the catalog (in the language of the caption, and like the caption without notes on style, reconstruction or flashback), `--prompt` the exact prompt of that version. An image without a description is not taken over: write it first and show it to the user.
- `main` tag: only on the image the user names. If the target has no main image and the user named none, ask once which image becomes the main image.
- Emblems are taken over the same way, with their alpha channel (`image-mgmt.py add` turns the PNG into a WebP and keeps the 8-bit alpha channel). Their target is the entity the user names, default the universe.
- New images are added after the existing images of the target unless the user names a position.
- Write the target entity and the artwork path of each taken-over image into `catalog.md`.
- Do NOT commit.
