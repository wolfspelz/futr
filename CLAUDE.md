# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Overview

FUTR (Fictional Universe Taxonomy Research) collects and analyzes statistical data about civilizations from fictional universes (Star Trek, Orion's Arm, etc.). Website: https://www.futr.space/

The data also holds civilizations from real-world history (universe Reality). That is true and wanted, but it is not part of how we describe the project.

## Describing FUTR

- The short description of FUTR is: "Numbers and facts about civilizations from fictional universes." Use it, or stay close to it, wherever the project is described: website, profile and page descriptions on social media, bios, readmes.
- Do not add "and real history" or similar to a description.
- Do not put a call to action into a description ("Tell us where we are wrong" and similar). Invitations belong in posts and welcome texts, not in the description of the project.

## Perspective

- This project is neither Western-centric nor Sol-centric.
- Reality data covers all of humanity. When researching a value (largest ship, largest city, first invention), check all regions of the world (China, India, the Islamic world, Africa, the Americas and others), not only Europe and North America. Do not write "not checked" for a region, check it.
- Fictional universes are treated on their own terms. Earth, humans and human history are not the default or the yardstick. Alien and machine civilizations get the same care as human ones.

## People, Opinions and Discussion

- FUTR is not a documentation project. It is about finding things out together: discussions, opinions and decisions.
- The goal is not as much data as possible, but as much interaction between people as possible. Opinions of people count.
- What the website stands for is data a human looked at and approved. A human is always responsible and is named in `editors`. The human who checked an entry is named in `verifiedBy`. Only entries with `verifiedBy` are in the default view of the website (see `.claude/rules/content.md`, section Editors, Researched and Verified).
- Data may also be researched automatically and in quantity, by a model or crawler. Such data is raw material for the judgement of humans, not a result. It MUST carry `researchedBy: <agent-model-and-version>` and MUST NOT carry `verifiedBy`. The website shows it only in the views Unverified and All, where it is marked.
- A human approves unverified entries one by one (editorial menu and `/Incoming` on localhost). Approving must not become rubber-stamping. A model writes `verifiedBy` only with the name of a human who reviewed that entry individually in the same session (e.g. the `newciv` skill), never for entries nobody looked at.

## Commits

- Do NOT add "Co-Authored-By: Claude" to commit messages
- Keep commit messages short: max 2 lines
- NEVER commit automatically. Only commit when the user explicitly asks for it in that turn, even if an approved plan contains a commit step
- One exception: the records of social media posts (`tools/social/published.yaml`, and `tools/social/posting.yaml` when a posting run changed it) are committed and pushed automatically after each post, as `tools/social/posting.md` says (section Commit and push). Only these files, nothing else
- The user often dictates. "Komm mit", "Komm it", "Kommit", "Komet", "Comet" and similar are an incorrect transcription of "commit" and count as an explicit request to commit

## Image Rights

- Never write "Fair Use" in an image `legal` field. Fair Use is US law and does not apply to this German-hosted site.
- Prefer freely licensed images (Creative Commons, Public Domain) with full attribution.
- For copyrighted images that are unavoidable (book covers, film stills, logos) use this `legal` wording:
  `Copyrighted <what> by <author/holder>. Shown as a pictorial quotation (Bildzitat, § 51 UrhG) with source attribution, not under a license. All rights remain with the rights holder. Rights holders can request removal via the Imprint page.`
- Such images need a content relation on the page (the work is a source or subject of the text), not decoration only.
- Social media posts show only our own images that we generated ourselves, never external images, not even when the rights holder allowed their use on the website. This holds for every post, by a run or by hand, on our own channels and in groups of others.
- The takedown contact lives on `/Imprint` (`src/futr/Pages/Imprint.cshtml`).
- Images are not replaced. Copyrighted images are removed from the proxy or from hotlinking, own images are added to `data/universes/<universe>/_artwork/` (served at `/universes/<universe-slug>/artwork/`) and moved with the Image Sorter; tool `tools/image-mgmt/image-mgmt.py` (`inventory`, `source`, `add`, `remove`), host policies (`keep`, `remove`, `ask`) in `data/image-sources.yaml`; all own images of a universe live in `data/universes/<universe>/_artwork/`; their metadata is in the info.yaml of the universe, power or civilization that uses them, or in `data/universes/<universe>/_artwork/unused.yaml` if none does (Image Sorter and image-mgmt keep it). `data/proxy/` holds only copies of external URLs.

## Open Tasks

- Open tasks for the content are in `data/tasks.md`: pictures that differ from the lore and have to be corrected, pictures that have to be made new. A human does them.
- Never add an entry on your own. When you find such a point (while researching, describing or checking a picture or an entry), report it in the chat. Add it only when the user explicitly confirms it as a task, in one or two short sentences. Deviations that are kept on purpose do not belong there. Remove an entry when it is done.

## Tools

Do not ask for these commands in this folder: ls, grep, find, tree

## Purpose-Specific Guidelines

Additional context is loaded automatically based on what you're working on:

- **Web development** (`src/`, `*.csproj`, `*.css`, `*.js`, `*.cs`, `*.cshtml`, `Dockerfile`): See `.claude/rules/development.md`
- **Content/research** (`data/`, `images`, `readme`, `info`, `yaml`): See `.claude/rules/content.md`

## Project Information

## Conceptual Model

**Universes** contain **powers** (named peoples, planets, or empires). Powers can range from galaxy-spanning civilizations to a single individual. It depends on the universe, your interests, and available data.

A **civilization** is a power at a specific point in time. Since powers change over time, we capture snapshots as civilizations (e.g., "Federation 2373" is the Federation of Planets in the year 2373).

**Metrics** describe civilizations with measurable data.

**Example:** Star Trek (universe) → Federation of Planets (power) → Federation 2373 (civilization) → 150 member worlds (datapoint using metric: Planets)

### Entity Relationships
```mermaid
graph LR
    UNIVERSE["Universes:<br/>The lore"]
    POWER["Powers:<br/>Named entity/group/people/organization in a universe"]
    CIVILIZATION["Civilizations:<br/>Power at a time in a universe"]
    METRIC["Metrics:<br/>Definitions of available datapoints and possible values"]
    DATAPOINT["Datapoints:<br/>values"]

    UNIVERSE --> POWER
    POWER --> CIVILIZATION
    CIVILIZATION --> DATAPOINT
    METRIC --> DATAPOINT
```

### Current Display Concept

To make things easier and better understandable, the Power is shown as a second class citizen and Civilizations hang directly under Universe.

```mermaid
graph LR
    UNIVERSE
    POWER
    CIVILIZATION
    METRIC
    DATAPOINT

    UNIVERSE --> CIVILIZATION
    UNIVERSE --> POWER
    POWER --> CIVILIZATION
    CIVILIZATION --> DATAPOINT
    METRIC --> DATAPOINT
```
