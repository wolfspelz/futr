# Image replacement: decisions and status

Record of which proxied or hotlinked images must be replaced by first-party artwork and which may stay. Decided by Heiner Wolf on 2026-10-18, loop paused on 2026-10-20 after the Honorverse trials.

**Where things live**

- Host policies (the source of truth, machine-read): `data/image-sources.yaml`
- Tool: `tools/imagegen/imagegen.py` (`inventory`, `source`, `generate`, `apply`, `remove`)
- Skill for the interactive loop: `/myimages` (`.claude/skills/myimages/SKILL.md`)
- Generated results: `data/artwork/<universe-slug>/`, served at `/artwork/...`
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
| assets.warhammer-community.com | keep | official Games Workshop promotional images (changed from replace on 2026-12-06) |
| bilder.deutschlandfunk.de | keep | news site uses the images itself, accepted as OK (changed from replace on 2026-12-04) |
| deviantart.com | replace | fan art, individual artists' copyright |
| encrypted-tbn0.gstatic.com | replace | Google image thumbnails, unknown origin |
| hips.hearstapps.com | keep | magazine site (Popular Mechanics) uses the images itself (changed from replace on 2026-12-06) |
| i.redd.it | replace | Reddit upload, unknown origin |
| images.immediate.co.uk | replace | magazine publisher CDN |
| images.prismic.io | replace | CDN of a commercial site |
| m.media-amazon.com | replace | Amazon product images |
| mythcreants.com | replace | blog, reposts publisher covers |
| perrypedia.de | replace | same as www.perrypedia.de |
| roadtovrlive-5ea0.kxcdn.com | replace | news site CDN |
| static.thcdn.com | replace | retail CDN |
| static.wikia.nocookie.net | keep | fandom wikis use these images themselves, accepted as OK (changed from replace on 2026-12-04) |
| static0.gamerantimages.com | keep | news site uses the images itself, accepted as OK (changed from replace on 2026-12-04) |
| wh40k.lexicanum.com | replace | Games Workshop material |
| www.baen.com | replace | publisher cover images, hotlinked |
| www.modelermagic.com | replace | individual photographer's copyright |
| www.perrypedia.de | replace | wiki text is CC BY-NC-SA, but cover scans are publisher copyright |

**Content rules (2026-12-04):** kept without replacement are DVD and Blu-ray box covers (reason "DVD cover") and official promotional posters and photos (reason "promotional"). Each one gets a full-path `keep` entry in `data/image-sources.yaml`. Single images the user chose to keep (OPA logo, OPA mech fan art, Imperial Aquila) are recorded the same way.

Images with a free licence in their own yaml (Public Domain, CC0, CC BY, CC BY-SA) are kept regardless of host. Images under `/artwork/` are always kept.

# Status on 2026-12-06

| | Images |
|---|---|
| keep | 154 |
| replace, still open | 0 |

The loop is complete. Run 2026-12-04 to 2026-12-06: 22 apply operations (replacements plus a few added images) and 5 removals (the Firefly crew photo was restored afterwards), in Firefly, Perry Rhodan and Warhammer 40,000. The rest, including all of Star Trek and The Expanse, were closed by keep rules or by single keep decisions. Earlier status on 2026-10-20: keep 86, open 66.

Done so far: the Honorverse universe tile (Mattingly cover from mythcreants.com) was removed without replacement; the Baen cover `0743435710-med.jpg` was replaced by `data/artwork/honorverse/honor-beneath-manticoran-warships.jpg` (Honorverse and Haven 1903 PD). The candidates from the Honorverse trials were never applied and are no longer in `data/inbox/`.

Honorverse done on 2026-12-03: artwork Hammerhead Broadside, Hammerhead Shot and Haven Octagon added; all Baen covers removed.

Lesson from the trials: images generated from prompts with spelled-out geometry were not good. That approach was dropped on 2026-12-02.

# Process (since 2026-12-03)

Claude presents one image at a time (`/myimages`). For each one Heiner Wolf decides:

- **Replace**: Heiner makes a replacement image by hand and provides it. Claude stores it in
  `data/artwork/` and it takes the place of the old image (`imagegen.py apply`).
- **Skip**: there is no replacement and the image is dropped (`imagegen.py remove --everywhere`).

A source used by several entities is presented once, and the decision applies to all of them.

# Images still to replace

None as of 2026-12-06. Run `python tools/imagegen/imagegen.py inventory` to check for new ones after content changes.
