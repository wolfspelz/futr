# Image replacement: decisions and status

Record of which proxied or hotlinked images must be replaced by first-party artwork and which may stay. Decided by Heiner Wolf on 2026-10-18, loop paused on 2026-10-20 after the Honorverse trials.

**Where things live**

- Host policies (the source of truth, machine-read): `data/image-sources.yaml`
- Tool: `tools/imagegen/imagegen.py` (`inventory`, `source`, `generate`, `apply`, `remove`)
- Skill for the interactive loop: `/myimages` (`.claude/skills/myimages/SKILL.md`)
- Generated results: `data/artwork/<universe-slug>/`, served at `/artwork/...`
- Per-universe prompt glossary: `data/universes/<Universe>/artstyle.md` (exists for Honorverse)
- Candidates not yet applied: `data/inbox/` (gitignored, local only)
- Log of every generate/apply/remove: `data/image-generation.log`

Regenerate the list below any time with:

```bash
python tools/imagegen/imagegen.py inventory
```

# Host decisions

| Host | Policy | Reason |
|---|---|---|
| en.wikipedia.org | ask | Wikipedia, licence per image (PD, CC) |
| honorverse.fandom.com | ask | fandom wiki, uploads are mostly publisher material |
| memory-alpha.fandom.com | ask | fandom wiki, Paramount material |
| memory-beta.fandom.com | ask | fandom wiki, Paramount material |
| science.nasa.gov | ask | NASA imagery is public domain |
| warhammer40k.fandom.com | ask | fandom wiki, Games Workshop material |
| wiki.fed-space.com | ask | fan wiki, licence unclear |
| www.ex-astris-scientia.org | ask | fan site, Paramount material |
| www.quora.com | ask | user upload, unknown origin |
| www.trekbbs.com | ask | forum upload, unknown origin |
| github.com | keep | project assets |
| orionsarm.com | keep | same as www.orionsarm.com |
| raw.githubusercontent.com | keep | project assets |
| upload.wikimedia.org | keep | Wikimedia Commons, licence per image (PD, CC) |
| www.orionsarm.com | keep | Orion's Arm content is CC BY-NC-SA, attribution required |
| assets.warhammer-community.com | replace | Games Workshop promotional images |
| bilder.deutschlandfunk.de | replace | broadcaster's press images |
| deviantart.com | replace | fan art, individual artists' copyright |
| encrypted-tbn0.gstatic.com | replace | Google image thumbnails, unknown origin |
| hips.hearstapps.com | replace | magazine publisher CDN |
| i.redd.it | replace | Reddit upload, unknown origin |
| images.immediate.co.uk | replace | magazine publisher CDN |
| images.prismic.io | replace | CDN of a commercial site |
| m.media-amazon.com | replace | Amazon product images |
| mythcreants.com | replace | blog, reposts publisher covers |
| perrypedia.de | replace | same as www.perrypedia.de |
| roadtovrlive-5ea0.kxcdn.com | replace | news site CDN |
| static.thcdn.com | replace | retail CDN |
| static.wikia.nocookie.net | replace | fandom CDN, mixed publisher material |
| static0.gamerantimages.com | replace | news site CDN |
| wh40k.lexicanum.com | replace | Games Workshop material |
| www.baen.com | replace | publisher cover images, hotlinked |
| www.modelermagic.com | replace | individual photographer's copyright |
| www.perrypedia.de | replace | wiki text is CC BY-NC-SA, but cover scans are publisher copyright |

Images with a free licence in their own yaml (Public Domain, CC0, CC BY, CC BY-SA) are kept regardless of host. Images under `/artwork/` are always kept.

# Status on 2026-10-20

| | Images |
|---|---|
| keep | 86 |
| replace, still open | 66 |

Done so far: the Honorverse universe tile (Mattingly cover from mythcreants.com) was removed without replacement; the Baen cover `0743435710-med.jpg` was replaced by `data/artwork/honorverse/honor-beneath-manticoran-warships.jpg` (Honorverse and Haven 1903 PD). Ten candidates for a new Honorverse tile and three for the Haven power tile sit in `data/inbox/`, none applied.

Lesson from the trials: generate fresh, text only, at high quality, with the geometry spelled out from `artstyle.md`; do not iterate by editing the previous candidate and do not send the copyrighted original as reference. Details in the skill.

# Chosen way forward: create in ChatGPT, apply here

The images are made by hand in ChatGPT (which translates lore into geometry better
than the raw API), saved as PNG, then applied with the tool. Per image:

1. Generate in ChatGPT, save the PNG (for example to the Desktop).
2. Tell Claude: the entity and index from the list below, the file, a caption, and
   the prompt used in ChatGPT.
3. Claude runs `apply`, which converts to JPEG, stores it under `data/artwork/`,
   rewrites every yaml block that used the old source, stores the prompt, and deletes
   an orphaned proxy copy:

```bash
python tools/imagegen/imagegen.py apply --entity "data/universes/<Universe>/<Entity>" --index N --file "C:/Users/wolf/Desktop/<file>.png" --text "<caption>" --prompt "<ChatGPT prompt>"
```

`--insert --tags "[main]"` adds a new image at a position instead of replacing one.
`remove --entity ... --index N` drops an image without replacement.
Attribution is always "Heiner Wolf (generated with ChatGPT)", CC BY-SA 4.0.

# Images still to replace

Entity paths are under `data/universes/`. `#n` is the 1-based index in the entity's `images:` list, as the tool uses it. The same source appears several times when several entities share it; one `apply` fixes all of them.


## Firefly

| Entity | # | Host | Caption |
|---|---|---|---|
| Firefly | 1 | static.wikia.nocookie.net | Firefly series logo |
| Firefly | 2 | static.thcdn.com | Firefly Blu-ray box set cover art |
| Firefly | 3 | images.immediate.co.uk | Firefly crew promotional photo |
| Firefly | 4 | m.media-amazon.com | Firefly promotional poster |
| Firefly | 5 | roadtovrlive-5ea0.kxcdn.com | Serenity ship in space |
| Firefly | 6 | www.modelermagic.com | Serenity ship render |
| _powers/Union of Allied Planets | 2 | static.wikia.nocookie.net | Anglo-Sino Alliance Navy fleet |
| _powers/Union of Allied Planets | 3 | static.wikia.nocookie.net | IAV Dortmunder (Alliance patrol vessel) |
| _powers/Union of Allied Planets | 4 | static0.gamerantimages.com | Firefly-class transport landing |
| Alliance 2517 | 1 | static0.gamerantimages.com | Firefly-class transport landing |
| Alliance 2517 | 2 | static.wikia.nocookie.net | IAV Dortmunder (Alliance patrol vessel) |
| Alliance 2517 | 4 | m.media-amazon.com | Firefly promotional poster |
| Alliance 2517 | 5 | static.wikia.nocookie.net | Anglo-Sino Alliance Navy fleet |

## Honorverse

| Entity | # | Host | Caption |
|---|---|---|---|
| _powers/People's Republic of Haven | 1 | www.baen.com | In Enemy Hands - Honor captured by Haven, the most Haven-centric novel |
| _powers/People's Republic of Haven | 2 | www.baen.com | The Short Victorious War - Haven launches war against Manticore |
| _powers/People's Republic of Haven | 3 | www.baen.com | War of Honor - diplomatic breakdown, war resumes between Haven and Manticore |
| _powers/People's Republic of Haven | 4 | www.baen.com | At All Costs - massive fleet battles between Haven and Manticore |
| _powers/People's Republic of Haven | 5 | www.baen.com | Echoes of Honor - Honor escapes Haven's prison planet Hades |
| _powers/People's Republic of Haven | 6 | www.baen.com | Ashes of Victory - Haven's Committee of Public Safety collapses, Republic restored |
| _powers/People's Republic of Haven | 7 | www.baen.com | Mission of Honor - diplomatic mission to Haven for peace negotiations |
| Haven 1903 PD | 1 | www.baen.com | The Short Victorious War - Haven launches war against Manticore (1905 PD) |
| Haven 1903 PD | 2 | www.baen.com | The Honor of the Queen - exact era (1903 PD), Haven's alliance with Masada |
| Haven 1903 PD | 4 | www.baen.com | In Enemy Hands - Honor captured by Haven |
| Manticore 1903 PD | 1 | www.baen.com | The Honor of the Queen book cover |

## Perry Rhodan

| Entity | # | Host | Caption |
|---|---|---|---|
| Perry Rhodan | 1 | bilder.deutschlandfunk.de | Perry Rhodan - Noch immer im Weltraum unterwegs |
| _powers/Arkoniden | 1 | perrypedia.de | Arkonidische Trichterbauten (Titelbild Atlan Blauband 32) |
| _powers/Posbis | 1 | www.perrypedia.de | Ein Posbi auf dem Titelbild von Perry Rhodan Heft 1858 |
| _powers/Posbis | 2 | www.perrypedia.de | Die TELTRAIM trifft auf ein Posbi-Fragmentraumschiff |
| _powers/Posbis | 3 | www.perrypedia.de | Die ALTA-663 auf dem Posbiplaneten Frago mit Posbi-Raupen |
| _powers/Solares Imperium | 1 | deviantart.com | Kugelraumer at sunset |
| Großes Imperium 2040 | 1 | deviantart.com | Kugelraumer-Flotte patrouilliert - arkonidische Raumschifftechnologie |
| Posbis 2114 | 1 | www.perrypedia.de | Titelbild Perry Rhodan Heft 148 "Sprung in den Interkosmos", Ankunft an der Hundertsonnenwelt |
| Posbis 2114 | 2 | www.perrypedia.de | Die Hundertsonnenwelt mit ihren künstlichen Atomsonnen |
| Posbis 2114 | 3 | www.perrypedia.de | Silberband 16 "Die Posbis" |
| Solares Imperium 2040 | 1 | deviantart.com | Ships for eternity - Kugelraumer fleet |

## Star Trek

| Entity | # | Host | Caption |
|---|---|---|---|
| Star Trek | 1 | hips.hearstapps.com | The iconic starship |
| Star Trek | 2 | images.prismic.io | Captains |
| _powers/Klingons | 1 | images.prismic.io | Klingon Empire promotional art from startrek.com |
| Klingon Empire 2161 | 1 | images.prismic.io | Klingon Empire promotional art from startrek.com |

## The Expanse

| Entity | # | Host | Caption |
|---|---|---|---|
| The Expanse | 1 | static.wikia.nocookie.net | MCRN Tachi in original military livery, concept art by Ryan Dening / North Front Studio |
| The Expanse | 2 | static.wikia.nocookie.net | Rocinante in flight with PDCs deployed, Season 3 screenshot |
| The Expanse | 5 | static.wikia.nocookie.net | OPA ship Tynan, a battered retrofitted freighter with Epstein drive |
| The Expanse | 6 | static.wikia.nocookie.net | Tycho Station and the LDSS Nauvoo under construction, CGI from the TV series |
| The Expanse | 7 | static.wikia.nocookie.net | MCRN Tachi docked in the Donnager's hangar bay |
| The Expanse | 11 | static.wikia.nocookie.net | Tycho Station in the Belt, screenshot from Season 5 Episode 1 |
| _powers/Belter | 1 | encrypted-tbn0.gstatic.com | OPA logo, the split-circle anarchist A emblem |
| _powers/Belter | 2 | static.wikia.nocookie.net | OPA ship Tynan, a battered retrofitted freighter with Epstein drive |
| _powers/Belter | 3 | i.redd.it | OPA mech with Tycho Manufacturing patch, 3D fan art |
| Outer Planets Alliance 2350 | 1 | static.wikia.nocookie.net | Tycho Station and the LDSS Nauvoo under construction, CGI from the TV series |
| Outer Planets Alliance 2350 | 2 | static.wikia.nocookie.net | Tycho Station in the Belt, screenshot from Season 5 Episode 1 |
| Outer Planets Alliance 2350 | 3 | static.wikia.nocookie.net | OPA ship Tynan, a battered retrofitted freighter with Epstein drive |
| Outer Planets Alliance 2350 | 4 | encrypted-tbn0.gstatic.com | OPA logo, the split-circle anarchist A emblem |

## Warhammer 40,000

| Entity | # | Host | Caption |
|---|---|---|---|
| Warhammer 40,000 | 1 | assets.warhammer-community.com | Space Marines wallpaper |
| Warhammer 40,000 | 2 | wh40k.lexicanum.com | The Emperor confronting Horus |
| Warhammer 40,000 | 3 | wh40k.lexicanum.com | The Emperor on the Golden Throne |
| Warhammer 40,000 | 4 | wh40k.lexicanum.com | Galaxy map of the Imperium |
| _powers/Imperium of Man | 1 | wh40k.lexicanum.com | The Imperial Aquila, symbol of the Imperium |
| _powers/Orks | 1 | assets.warhammer-community.com | Ork Boyz |
| _powers/Orks | 2 | wh40k.lexicanum.com | An Ork Mob |
| _powers/Orks | 3 | wh40k.lexicanum.com | Orks battle Blood Angels Space Marines |
| _powers/Orks | 4 | wh40k.lexicanum.com | Ork Battlewagon |
| Imperium of Man M41 | 1 | wh40k.lexicanum.com | The God-Emperor entombed upon the Golden Throne |
| Imperium of Man M41 | 2 | wh40k.lexicanum.com | Map of the Imperium before the Great Rift |
| Orks M41 | 1 | assets.warhammer-community.com | Ork WAAAGH! |
| Orks M41 | 2 | wh40k.lexicanum.com | Primary Ork Domains in the galaxy |
| Orks M41 | 3 | wh40k.lexicanum.com | Orks artwork |
