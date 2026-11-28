---
name: myimages
description: Replace copyrighted images with generated first-party artwork, one image at a time, with the user approving every prompt and picture
---

# Replace images with generated artwork

Interactive loop that replaces images from sources that do not allow copying with
images generated through the OpenAI Images API. The user approves every prompt and
every picture. Tool: `tools/imagegen/imagegen.py` (run from the repo root).

## Rules

- Never commit. Never run `/mypublish`. The user asks for both.
- Never print, log or echo the API key. The tool reads it from `OPENAI_API_KEY_FILE`
  (`S:\keys\openai-futr-key.txt`; if missing, list `S:\keys` for the exact name).
- Replace only images whose policy is `replace`. Never touch `keep`. Settle `ask` with the user first.
- One API call per round. Do not generate variants on your own; the user decides when to retry.
- Budget: two rounds per image, then apply the better one or `remove` it. Say so when the budget is used.
- Attribution is fixed by the tool: author "Heiner Wolf (generated with ChatGPT)", CC BY-SA 4.0. Do not change it.
- The proxy folder stays a mirror of external URLs. Generated images go to `data/artwork/`.

## How prompts work (read this first)

The image model knows nothing about any universe. In ChatGPT a chat model translates
"Manticoran warship" into geometry before the image model sees it; in this loop that
translation is yours. Every universe gets a glossary `data/universes/<Universe>/artstyle.md`
with literal shapes, proportions, colours and uniforms. If it does not exist yet, write it
with the user before the first image of that universe, from their own successful prompts
where available.

- Generate fresh by default: text only, no reference image (`--no-original`). Every round
  is a new generation from a revised prompt, never an edit of the previous candidate.
  Edits inherit the previous candidate's mistakes; a reference image overrides the text.
- Use a reference only when the user wants a specific picture's style, then as the single
  `--ref` with a short prompt. Never send the copyrighted original as reference.
- Subject first: the main object large and in front, described with glossary words.
  Context second: where, when, faction, what happens. Style line last, from the glossary.
- Quality `high` is the default. Small background objects lose their shape at `medium`.

## Manual path (current default)

The user generates images in ChatGPT and hands over the file, entity, index, caption
and prompt. Then skip steps 2 and 3 and run `apply` (step 4) with `--file` pointing at
that file; the prompt stored in the yaml is the one the user typed in ChatGPT. Use
`--insert --tags "[main]"` to add rather than replace, `remove` to drop an image.
Open `data/image-replacement.md` for the list of entity and index values.

## Step 1: inventory

Read `data/image-replacement.md` first: it records the host decisions, what was done and the lessons. Update its status section at the end of a session.

```bash
python tools/imagegen/imagegen.py inventory --policy all
```

If the output lists undecided hosts, ask the user per host, at most four hosts per
question, showing the image count and the suggested policy. Record each answer:

```bash
python tools/imagegen/imagegen.py source --host HOST --policy keep|replace --reason "..."
```

Then run `inventory` (default: replace list) to get the work queue. Work in this order:
hotlinked external hosts first, proxied copies second, grouped by universe.

## Step 2: draft the prompt

For the next entity on the list, read `artstyle.md` of its universe, the entity readme
and the old caption, and look at the original image once to learn what it depicted
(Read the proxy file or fetch the URL into the scratchpad). Then write a prompt that
depicts the same subject or role (tile, fleet, place, people) as an original scene:

- subject sentence with the glossary geometry pasted in, large and in front;
- context sentence: universe, era, faction, what is happening;
- the glossary style line; no text, no logos, no likeness of a real person, no cover layout.

Show the user: entity, index, old caption and source host, the draft prompt, the size the
tool will pick (matches the original aspect) and the quality. Wait for approval or edits.
Do not call the API before the user says go.

## Step 3: generate and show

```bash
python tools/imagegen/imagegen.py generate --entity "data/universes/<Universe>/<Entity>" --index N --no-original --prompt "..."
```

The tool prints the path under `data/inbox/`. Show that image to the user (Read it so it
renders inline, or SendUserFile). Ask: ok, or what to change.

- Change requested: revise the prompt (usually: make the missed detail the subject,
  spell out its geometry), show it, generate fresh again. Only when the user says
  "like this, but ..." add `--ref <previous png>` as the single reference.
- Ok: continue with step 4.

## Step 4: apply

```bash
python tools/imagegen/imagegen.py apply --entity "<same>" --index N --file data/inbox/<file>.png --text "<caption>" --prompt "<final prompt>"
```

The tool converts to JPEG quality 80, writes `data/artwork/<universe-slug>/<slug>.jpg`,
rewrites the image block (src, text, link, author, license, legal, prompt, kept tags) in
this entity and in every other info.yaml that used the same old src, bumps `changed`, and
removes the old proxy copy if nothing references it any more. Show the user the lines
it printed and `git diff --stat`. Then take the next entity.

## Step 5: finish

At the end of a session: run `inventory` again, report how many images were replaced
and how many remain, and remind that nothing is committed. Leave `data/inbox/` as is;
it is gitignored.
