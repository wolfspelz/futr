---
name: myimages
description: Replace copyrighted images one at a time. Claude presents an image, the user supplies a replacement (stored in data/artwork) or skips it (the image is dropped)
---

# Replace copyrighted images

Process defined by the user on 2026-12-03. Claude presents one image at a time. For each
one the user decides:

- **Replace**: the user makes a replacement image by hand and provides it. Claude stores it
  in `data/artwork/` and it takes the place of the old image.
- **Skip**: the user passes over the image. There is no replacement and the image is dropped.

Claude does not generate images and does not write prompts unless the user asks.
Tool: `tools/imagegen/imagegen.py` (run from the repo root).

## Rules

- Never commit. Never run `/mypublish`. The user asks for both.
- One image per turn. Present it, then end the turn and wait for the decision.
- Drop an image only after the user has skipped that image. No answer, a question or a change
  of topic is not a skip.
- Present only images whose policy is `replace`. Never touch `keep`. Settle `ask` with the user first.
- The same source can be used by several entities. Present it once, list all places, and
  apply the decision to all of them.
- Attribution is written by the tool: author "Heiner Wolf (generated with ChatGPT)", CC BY-SA 4.0.
  If the user says an image was made another way, settle the attribution before applying.
- Kept without replacement (decided 2026-12-04): DVD and Blu-ray box covers (reason "DVD cover")
  and official promotional posters and photos (reason "promotional"). Do not ask: add a `keep`
  entry with the image's full path (e.g. `static.thcdn.com/productimg/.../x.jpg`, without
  `/proxy/`) and the reason to `data/image-sources.yaml`, tell the user, and move on.
  Fan art, screenshots, concept art and renders are not covered.
- Host rule (decided 2026-12-04): images hosted by fandom wikis or by news/magazine sites are
  kept, because those sites use them themselves. When the next image comes from such a host,
  switch the host to `keep` in `data/image-sources.yaml` (reason as for the others), tell the
  user, and move on.
- "Skip" with a reason like "it is fine where it is" means keep, not drop. If unclear, ask.
- The proxy folder stays a mirror of external URLs. Replacement images go to `data/artwork/`.

## Step 1: queue

Read `data/image-replacement.md` (host decisions, status), then get the open list:

```bash
python tools/imagegen/imagegen.py inventory
```

Work by universe in the order of the list, unless the user names another one. Do not rely on
remembered index values: they shift after every `remove`, so run `inventory` again each time.

## Step 2: present one image

Show the picture itself inline: the file under `data/proxy/...`, or for an external URL a
download in the scratchpad. If it cannot be loaded, say so and give the URL. Add:

- entity and index, plus every other entity that uses the same source;
- caption, source host and rights holder;
- whether it is the tile image (`tags: [main]`, or first in the list if none has the tag);
- how many images are still open.

Then ask: replacement or skip?

## Step 3a: replace

The user provides the file as a path or a chat attachment. Caption and prompt are optional:
propose a caption that describes the new picture, and pass `--prompt ""` if there is none.
Look at the file before applying it.

```bash
python tools/imagegen/imagegen.py apply --entity "data/universes/<Universe>/<Entity>" --index N --file "<file>" --text "<caption>" --prompt "<prompt>"
```

This converts to JPEG, writes `data/artwork/<universe-slug>/<slug>.jpg`, rewrites the image
block in every info.yaml that used the old source, keeps the tags, bumps `changed`, moves the metadata of replaced own artwork to
`data/artwork/<universe-slug>/unused.yaml`, and deletes the old proxy copy if nothing references it any more.

## Step 3b: skip

```bash
python tools/imagegen/imagegen.py remove --entity "data/universes/<Universe>/<Entity>" --index N --everywhere
```

If it was the tile image, the first remaining image becomes the tile. Say so, and say when an
entity has no image left.

## Step 4: next

Report what changed in one or two lines, then present the next image (step 2).

## Finish

At the end of a session, run `inventory` again, update the status and the open list in
`data/image-replacement.md`, and report how many were replaced, dropped and are still open.
