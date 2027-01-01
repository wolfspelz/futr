# Our own accounts on the social media channels

Drafts of names, texts and pictures for our own accounts. Our subreddit is in `subreddit.md`.
Set up so far: r/FUTRspace, the Facebook page and the Facebook group (see Status). The descriptions follow the section Describing FUTR in `CLAUDE.md`. The texts were written by an agent (Claude Fable 5.2) and are not approved yet.

## Status

| Channel | Account | Set up |
|---|---|---|
| Reddit | [r/FUTRspace](https://www.reddit.com/r/FUTRspace/) | 2026-12-20, by a human |
| Facebook page | [facebook.com/futrspace](https://www.facebook.com/futrspace/) (id 61597565924729) | 2026-12-21, by an agent (Claude Fable 5.2) in the browser of a human |
| Facebook group | [facebook.com/groups/futrspace](https://www.facebook.com/groups/futrspace/) (id 42020024034263439) | 2026-12-21, same way. The page is its admin |
| Instagram | [instagram.com/futrspace](https://www.instagram.com/futrspace/) | Signed up by a human on 2026-12-21. Instagram suspended the account right away, the appeal was granted on 2026-12-22. Filled in on 2026-12-22 by an agent (Claude Fable 5.2) in the browser of a human |
| Threads | | not yet, needs the Instagram account |
| Pinterest | [pinterest.com/futrspace](https://www.pinterest.com/futrspace/) | 2026-12-21, business account signed up by a human, filled in by an agent (Claude Fable 5.2) in the browser of a human |

What the Facebook page has: name, bio, category Science Website, page type Business, website, profile picture, cover, user name.
What the Facebook group has: name, description, public, cover, address, the six rules.
What the Instagram account has: name `FUTR`, bio, profile picture, creator account (chosen by a human), category Science Website, shown on the profile. Not yet: the link to futr.space (Instagram lets you edit links only in the mobile app). The first two posts of the plan went out on 2026-12-22 (`published.yaml`); Instagram is in the automatic posting since 2026-12-22 (`posting.yaml`). Not connected to the Facebook page, on purpose (decided by a human on 2026-12-22).
What the Pinterest account has: name, user name, about, website, link to our imprint (futr.space/Imprint), profile picture, cover, the empty public board "Civilizations compared".
The website futr.space is claimed (2026-12-21, by the tag `p:domain_verify` in `_Layout.cshtml`, which has to stay there). The Pinterest tracking tag that Pinterest offers after that is not installed.
Not done on Facebook: nobody invited, no post in the group, no imprint under "Privacy and legal info" of the page. The page is still called "FUTR: Civilizations measured" online (small m), the rename to "Measured" is postponed.

## Posts

What has been published, and where, is in `published.yaml` (one entry per post and network, with date, link and who posted). `social.py` reads it and marks these posts in the preview.
Since 2026-12-22 an agent posts three times a day on Reddit, the Facebook page, Pinterest and Instagram, see `posting.md`.

## Name

`futrspace` on all channels, like r/FUTRspace and our address futr.space.

Looked up on 2026-12-21 in the browser:

| Channel | `futrspace` | Other names |
|---|---|---|
| Instagram | no account under that name | `futr` is taken (FUTR Student Loans), `futr.space` has no account |
| Threads | same name as on Instagram | |
| Facebook | no page and no group at facebook.com/futrspace and /groups/futrspace | |
| Pinterest | no profile at pinterest.com/futrspace | |

"No account" is not the same as "free": a name of a deleted or blocked account stays locked. Only the sign-up form tells.
A new Facebook page gets its name in the address (`@futrspace`) in the page settings, sometimes only after some days.

## Order

1. Instagram account `futrspace` (a human signs up: e-mail, password, code)
2. Facebook page "FUTR", made from the personal profile of a human, then connect the Instagram account to it
3. Threads: log in once with the Instagram account
4. Pinterest business account `futrspace`, then claim futr.space as our website
5. Facebook group, owned by the page, when the page has some posts

## Display name

`FUTR: Civilizations Measured` where there is room (Facebook page, Pinterest), `FUTR` where the name must be short (Instagram, Threads).

## Pictures

Made by `brand/render.sh` from `brand/brand.html`, in `assets/`.

| File | For |
|---|---|
| `social-avatar-1024x1024.png` | profile picture on all channels. The logo stays inside the circle that the channels cut out |
| `social-cover-facebook-page-2048x780.png` | cover of the Facebook page |
| `social-cover-facebook-group-2048x1070.png` | cover of the Facebook group |
| `social-cover-pinterest-1600x900.png` | cover of the Pinterest profile |

The covers have the four fields of the link preview image of the website (`src/futr/wwwroot/images/preview.png`).

Facebook covers, looked up and measured on 2026-12-21:

- The guides name 851 x 315 (page, shown 820 x 312 on desktop and 640 x 360 on a phone, where the sides are cut off) and 1640 x 856 (group, 1.91:1, top and bottom may be cut off). They do not agree on safe zones.
- Facebook keeps an upload up to 2048 px wide, so the covers are 2048 px wide. A PNG stays a PNG on the page, on the group it becomes a JPEG.
- What Facebook shows is smaller than what it keeps: in a 1280 px wide window the cover is 905 px wide and is filled from a copy of 960 px (page) or 720 px (group). On a screen with scaling above 100 % this looks soft whatever we upload. So text and logo are large and the fine things few.

Instagram and Threads have no cover. The chart in the covers is decoration, not real data.

## Instagram

- Name: `FUTR`
- User name: `futrspace`
- Category: Science fiction, or Website
- Link: `https://www.futr.space/`
- Bio (at most 150 characters):

> Numbers and facts about civilizations from fictional universes: population, warships, planets, techlevel.

## Threads

Name, user name, picture and link come from Instagram.

- Bio (at most 150 characters):

> How many warships does the Galactic Empire have? We collect numbers and facts about fictional civilizations and argue about them.

## Facebook page

- Name: `FUTR: Civilizations Measured`
- Category: Science website, or Website
- Website: `https://www.futr.space/`
- Intro (at most 101 characters):

> Numbers and facts about civilizations from fictional universes.

- About: the page has no field for a longer text any more (looked for on 2026-12-21), only the bio. Kept as a draft:

> FUTR stands for Fictional Universe Taxonomy Research. We collect numbers and facts about civilizations from Star Wars,
> Warhammer 40,000, Perry Rhodan, Babylon 5 and other universes: population, warships, planets, level of technology
> and more. Everything is on futr.space.
>
> Some numbers are canon. Many are not, because no book and no film ever mentions them. Then we have to estimate, and
> you may see it differently.
>
> FUTR is a fan project. A human decides what goes on the website, not a poll and not the AI.

## Facebook group

- Name: `FUTR: numbers of fictional civilizations`
- Public, anybody can find it. Posts by members without approval.
- Description:

> How many warships does the Galactic Empire have? How many people live in the Imperium of Man? We collect numbers and facts about
> civilizations from fictional universes, and we argue about them. Home of futr.space.

- State online on 2026-12-21 (read on the group and its About page): name, description and the six rules as written here. Public and visible.
  1 member, the page "FUTR: Civilizations measured" is admin. Facebook counts 5 posts: they are the entries Facebook wrote into the
  feed by itself when cover and description were set. Nobody has written a post in the group yet, the first post of the plan went to the page only.
- Rules: those of `subreddit.md`. Facebook allows ten rules, each with a title and a text.

| Title | Text |
|---|---|
| The lore is true | We discuss what follows from it, not whether a universe is good or makes sense. |
| Sources | A book, an episode, a wiki page or your own calculation. A guess is fine, just call it a guess. |
| Argue about numbers, not about people | No insults, no gatekeeping. |
| Stay inside a universe | This is not a competition between universes. |
| No ads | Links only as source for facts. |
| Mark spoilers | Say which book or episode before you give it away. |

The subreddit had a rule "No pictures" until 2026-12-22. The group never had it.

## Pinterest

- Name: `FUTR: Civilizations Measured`
- User name: `futrspace`
- Website: `https://www.futr.space/` (to claim it, Pinterest gives a meta tag that goes into `_Layout.cshtml`)
- About (at most 500 characters):

> Numbers and facts about civilizations from fictional universes: population, warships, planets, level of technology.
> Star Wars, Warhammer 40,000, Perry Rhodan, Babylon 5 and more, compared in charts on futr.space. A fan project.

- First boards:
  - `Civilizations compared`: our charts
  - one board per universe when there are own generated pictures, never external ones (see Image Rights in `CLAUDE.md`)
