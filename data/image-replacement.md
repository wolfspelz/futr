# Image replacement: decisions

Record of which proxied or hotlinked images must be replaced by first-party artwork and which may stay. Decided by Heiner Wolf on 2026-10-18.

**Where things live**

- Host policies (the source of truth, machine-read): `data/image-sources.yaml`
- Tool: `tools/images/images.py` (`inventory`, `source`, `apply`, `remove`)
- Skill for the interactive loop: `/myimages` (`.claude/skills/myimages/SKILL.md`)
- Generated results: `data/artwork/<universe-slug>/`, served at `/artwork/...`

List the images and their policy with:

```bash
python tools/images/images.py inventory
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

# Process (since 2026-12-03)

Claude presents one image at a time (`/myimages`). For each one Heiner Wolf decides:

- **Replace**: Heiner makes a replacement image by hand and provides it. Claude stores it in
  `data/artwork/` and it takes the place of the old image (`images.py apply`).
- **Skip**: there is no replacement and the image is dropped (`images.py remove --everywhere`).

A source used by several entities is presented once, and the decision applies to all of them.
