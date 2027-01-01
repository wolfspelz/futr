# Automatic posting

Three times a day a run posts the next post of the plan on every active network. A human asked for this on 2026-12-22.
For now the run is an agent in a T3 Code thread that works in the internal browser (`preview_*` tools), where a human
has logged in on Reddit, Facebook, Pinterest and Instagram. It only runs while that thread is open. A server comes later.

- Networks and slots: `posting.yaml` (active: Reddit, Facebook page, Pinterest, Instagram; slots 9, 12 and 18 o'clock, each at a random minute).
- Facebook groups of other people that get posts of one universe: `groups` in `posting.yaml` (section Facebook groups).
- What goes out: `posting.py next`. What went out: `published.yaml`, written by `posting.py done`.
- Three scheduled tasks of T3 Code start the runs ("FUTR posting: morning", "noon", "evening"). A fourth one
  ("FUTR posting: times for tomorrow") moves them every evening to new random minutes from `posting.py times`.

## A run

1. `python -B tools/social/social.py --count 60` builds the plan new (one to two minutes). Stop if it fails.
2. `python -B tools/social/posting.py next --slot <slot>` gives the next post of each network.
   - `slot_done: true`: this slot has posted today. Stop, post nothing.
   - `slot_skipped: true`: this slot is left out (`skip` in `posting.yaml`). Stop, post nothing, report it in one sentence.
   - `held_back`: the post has no question or its picture has no description. Do not post it and nothing after it
     on that network. Say so in the report: a human has to write and approve them.
   - `nothing`: the plan is used up for this network.
3. Post on one network after the other: Reddit, Facebook, Pinterest, Instagram. Use exactly the texts, title, flair, board,
   link and picture that `next` gives. Change nothing, shorten nothing, add nothing.
   Only our own generated images are posted, never external ones, not even with a permission for the website
   (Image Rights in `CLAUDE.md`). `social.py` takes no others into the plan. This also holds for posts outside the plan.
   Then the groups that `next` gives under `groups` (section Facebook groups): look whether a pending group let us in,
   and post what is given for a group.
4. Right after each post: read it back on the site, take its link, and write it down with
   `python -B tools/social/posting.py done "<key>" <network> <url> --by "<model and version> in the T3 Code browser, scheduled run on the request of a human" --note "<board or subreddit and flair, labels set, anything that differs>"`.
   Do this before the next network, so that nothing is posted twice.
5. `python -B tools/social/posting.py finish --slot <slot>`, also when a network failed.
6. Commit and push what the run wrote down (section Commit and push), also when a network failed, if anything changed.
7. Close the browser tabs that the run opened. Report in German, short: what was posted where, with links, what failed
   and what a human has to do, and the commit.

## Commit and push

A run commits and pushes its own records, without a human asking for it in that turn. A human decided this on 2026-12-24,
as the one exception to the rule of the project that nothing is committed automatically. The same holds for a post that
a human asks for outside a run (a test post, an extra post in a group).

- Only these files, named by their path: `tools/social/published.yaml`, and `tools/social/posting.yaml` when the run
  changed it (`since` of a group). `git add` with exactly these paths, never `git add -A` or `git commit -a`.
  Everything else in the working tree stays as it is, also other changes in `tools/social/`.
- Before the commit look at `git diff` of the two files: it must hold only what this run wrote. If it holds more
  (the work of a human or of another thread), commit nothing and report.
- Message, one line: `Social: post <number> published (<slot> of <date>)`, for an extra post
  `Social: post <number> published in <group> (extra)`. No attribution lines.
- `git push` to the branch that is checked out. Never force. If the push is rejected, or the branch is not `main`,
  or other commits than this one are ahead of the remote: leave the commit local and report. A human pushes then.
- Nothing to commit (slot done or skipped, nothing went out): no commit.

## Rules

- **Never post twice.** If it is unclear whether a post went out (timeout, error after the click on Post), look at
  the subreddit, the page or the board first. If it is there, write it down. Only if it is not there, try once more.
- **At most two tries per network and run.** Then leave this network for this run and report. The next slot takes the same post again.
- **A human does logins**, with one exception (decided by a human on 2026-12-22): the accounts whose entry in the
  accounts file says that automatic posting runs may log in with it (Facebook second account, which exists only to
  post on the page, Pinterest, Instagram, Reddit). If one of these sites asks for a login, the run may log the account in, with the credentials
  from `C:\Google Drive\Live\futr-accounts.md` (outside the repository; for the time being there, later on
  `S:\futr-accounts.md`). At most one login try per network and run.
  Read the file only when a login is asked, never print, quote or store its content anywhere (report, memory,
  `published.yaml`, this file), and never log in with another account than the ones the file allows for the run.
  If the file or the entry is missing or empty, or the site asks for a code, a captcha or a confirmation of the device, or
  shows a warning about the account: stop on that network and report. For all other accounts a human logs in.
- **Only our own accounts:** r/FUTRspace, the Facebook page (not the personal profile) and the Pinterest
  account `futrspace` and the Instagram account `futrspace`, and the Facebook groups under `groups` in `posting.yaml`,
  which a human named. Nothing else is posted, edited or answered. Comments of people are answered by a human.
- Open the browser visibly (`preview_open` with `open: true`, `reuseExistingTab: false`) and pass the `tabId` of the run's own tab.
- Clicks with `preview_act`, not with JavaScript: menus of Reddit do not open on a JavaScript click.
  Wait inside `preview_evaluate` (`new Promise(r => setTimeout(...))`), at most 10 seconds per call.
  Do not rely on coordinates from an earlier run.
- The sites change. If a step below does not fit any more, look at the page (screenshot, DOM), find the new way,
  and write it down here.

## Other communities

- **Perry Rhodan Visuell** (Facebook group, https://www.facebook.com/groups/1530105853956113/, entry in `communities.yaml`):
  the picture posts of the universe Perry Rhodan from the plan, which are German, are also posted in this group.
  Only picture posts, no statistics, polls or other formats, because it is a group about pictures.
  A human decided this on 2026-12-23.
- This holds for this group only. Every other group gets its own rules when it is added (`universes` and `types`
  in `posting.yaml`), and may get other formats beside picture posts.
- A post is made new in the group and is not shared from the page with "Share to a group": in the feed of
  Perry Rhodan Visuell all posts seen on 2026-12-23 were picture posts of their own by members, and a shared post
  is a card that points to our page. "Share to a group" exists on the posts of the page, it lists only groups the page is in.
- It is part of the automatic run since 2026-12-23, on the request of a human: section Facebook groups.

## Reddit (r/FUTRspace)

Account u/NordenEsstisch. Pictures are image posts with the text below, statistics and polls are text posts.
Every post needs its flair (`Picture`, `Datapoint`, `Poll`).

1. Open `https://www.reddit.com/r/FUTRspace/submit/?type=IMAGE` for a picture, `?type=TEXT` otherwise.
2. Type the title into the textbox "Title". Right after the page opened the typing can get lost without an error:
   check the title on the form before Post and type it again if it is empty.
3. Picture: `preview_act` upload with locator `xpath=//input[@type='file']` (the file input outside the shadow DOM) and the
   path of the picture. The picture must be visible in the form some seconds later. **Upload only once**: a second upload
   makes a gallery of two pictures. Do not use the file input inside `r-post-media-input`: it takes the file but the form
   stays empty.
4. Body: click `role=button[name="More options"]`, then "Switch to Markdown" (by a screenshot and its position, the text
   matches two elements), click `role=textbox[name="Body text (optional)"]`, type the text.
   The text is Markdown and keeps its blank lines when typed into the Markdown editor.
5. "Add flair and tags", select the flair ("View all" shows the ones that are hidden), "Add".
6. Check title, picture, text and flair on the form, then "Post".
7. After Post the page goes to the feed of the subreddit, not to the post: waiting for `/comments/` in the address times out.
   Read the new post in the feed (`https://www.reddit.com/r/FUTRspace/new/`): title, flair, text, picture, and its link.

Reddit's JSON addresses are blocked, read the DOM (`shreddit-post`, `[slot="text-body"]`). Much of the page is in
shadow DOM: `document.body.innerText` misses it, walk the `shadowRoot`s or use a screenshot.
The flair is `role=radio[name="<flair>"]` after `role=button[name="View all"]`, then `role=button[name="Add"]`.
Worked in full on 2026-12-22 for a picture and on 2026-12-20 for a text post.

## Facebook (page FUTR: Civilizations Measured)

Worked once, on 2026-12-21.

1. Open `https://www.facebook.com/futrspace`. The heading "Manage Page" shows that the browser acts as the page.
   - Logged out (the page shows "Log In"): open `https://www.facebook.com/login`. If it offers a remembered profile,
     click "Use another profile". Type into `input[name=email]` and `input[name=pass]`, press Enter (see the rule on logins).
     Worked on 2026-12-22 with the second account.
   - Logged in as a person (a bar "Switch into FUTR: Civilizations measured's Page", no "What's on your mind?"):
     click "Switch Now". The button "What's on your mind?" is further down, scroll.
2. Click `role=button[name="What's on your mind?"]` (not "Photo/video", that opens something else).
   The composer is `[role=dialog][aria-label="Create post"]`. A dialog "Notifications" is always in the DOM as well,
   so every locator needs the `aria-label`, and `>> nth=0` because the composer exists twice.
3. Check that the text of the composer starts with "Create post" and the name of the page ("FUTR: Civilizations measured",
   online still with a small m). If it shows a person, stop.
4. Picture: `preview_act` upload with locator `[role=dialog][aria-label="Create post"] input[type=file] >> nth=0`.
   Then the dialog has an `img` with a `blob:` source and a button "Remove post attachment".
5. Text: click `[role=dialog][aria-label="Create post"] [role=textbox] >> nth=0`, then paste by an event
   (`preview_act` type loses the blank lines):

   ```js
   (()=>{const t=document.querySelector('[role=dialog][aria-label="Create post"] [role=textbox]');const text=`<TEXT>`;const dt=new DataTransfer();dt.setData('text/plain',text);t.dispatchEvent(new ClipboardEvent('paste',{clipboardData:dt,bubbles:true,cancelable:true}));return new Promise(r=>setTimeout(()=>r({len:t.innerText.length,start:t.innerText.slice(0,200)}),1500))})()
   ```

   Escape backticks, `${` and backslashes of the text. Check that the paragraphs are there (blank lines in `innerText`).
6. AI label, for pictures whose credit says "generated": click `[aria-label="AI label off"]` in the composer,
   then the switch `[role=switch][aria-label="Add AI label"]`, then `role=button[name="Got it"]`. The button reads "AI label on" then.
7. `[role=button][aria-label="Next"]` in the composer. The view "Post settings" must show the whole text, "Public" and "Publish now".
8. `[role=dialog]:has-text("Post settings") [role=button][aria-label="Post"] >> visible=true >> nth=0`. On 2026-12-27
   `[role=dialog][aria-label="Create post"] [role=button][aria-label="Post"] >> nth=0` hit a hidden copy of the composer:
   no error, but nothing was published. If a dialog offers a "Call Now" button some seconds later: "Not now".
   If a dialog "Hosting an event?" comes up (seen on 2026-12-29 for a statistic): click "Publish Original Post", not "Continue".
9. The link: open `https://www.facebook.com/futrspace` again, scroll a bit, find the post by its first words and take the
   photo link above it (`https://www.facebook.com/photo/?fbid=...`, without what follows `&`). The text must be there exactly once.

## Facebook groups

Groups of other people that also get posts of the plan, posted as the page. They are under `groups` in `posting.yaml`,
each with the universes whose posts go there and, with `types`, the types of posts (Perry Rhodan Visuell: pictures only).
A human names the groups and decides their rules, a run adds none. A post is made new in the group, never shared from the page.
A group gets one post a day (decided by a human on 2026-12-23): the first post of its universes and types that the page gets on
that day. Posts of earlier days are not made up for. More than one a day only when a human asks in that turn for a
certain post in the group: post it as below and write it down with `done --extra`, so that it does not count as the post of the day.
`next` gives for each group, under `groups`, one of these:

- `pending`: our request to take part is not through yet (`since` is empty in `posting.yaml`). Open the `url` of the
  group, wait 5 seconds and read the text of the page.
  - "Your request to participate is pending approval": still pending. Post nothing there, say so in the report.
  - The notice is gone and the page shows "Joined": the group let us in. Write today's date into `since` of the group in
    `posting.yaml`, run `next --slot <slot>` again and go on with what it gives for the group. Say it in the report.
  - Anything else (no "Joined", "Join group", a notice that the request was declined, a login page): post nothing, report what the page shows.

  "Write something..." is no sign: the group shows it while the request is pending, too.
- `key`, `text`, `picture`: post this in the group, after the page. With `after`, the post is the one the page gets in
  this run: post it in the group only when `done` has written it for the page, otherwise leave it, the next run gives it again.
  Without `after` it is a post that went out on the page today and is missing in the group (a run failed there).
- `nothing`: no post for this group in this run, or the group has its post of today.

Worked once, on 2026-12-24 (a test post a human asked for).

1. Open the `url` of the group, wait 5 seconds. Look again that the pending notice is not there.
2. Click `role=button[name="Write something..."]`. The composer is a `[role=dialog]` without an `aria-label` here
   (the one labelled "Create post" is empty), so take the dialog that has the textbox: `[role=dialog]:has([role=textbox])`.
   Its text must start with "Create post", the name of the page ("FUTR: Civilizations measured") and "Public group".
   If it shows a person, stop.
3. Picture: `preview_act` upload with locator `[role=dialog]:has([role=textbox]) input[type=file] >> nth=0`.
4. Text: click `[role=dialog]:has([role=textbox]) [role=textbox] >> nth=0`, then paste by an event as on the page,
   on the textbox of that dialog. Use exactly the `text` that `next` gives for the group. `innerText` shows five
   newlines for a blank line here, so compare the number of `p` in the textbox (paragraphs plus blank lines) and look at a screenshot.
5. AI label as on the page: `[aria-label="AI label off"] >> nth=0`, the switch, "Got it". The composer reads "AI label on".
6. There is no "Next" and no view "Post settings": click `[role=dialog]:has([role=textbox]) [role=button][aria-label="Post"] >> nth=0`.
   The post was online at once on 2026-12-24. If the group holds a post back for its admins ("pending", "will be reviewed"),
   that counts as posted: do not post it again.
7. Read it back: after 9 seconds the group shows the post on top, with the name of the page and "AI content"; its first
   words must be there exactly once. The link of the post is in the photo link, `set=gm.<id>`:
   `https://www.facebook.com/groups/<group>/posts/<id>/`. Open it and check the text. Write it down with
   `posting.py done "<key>" <network of the group> <url> --by ... --note ...`. `network` is given by `next`
   (`facebook-<key of the group>`). If the post waits for the admins and has no link yet, give the address of the group as the link
   and say so in the note.
8. At most two tries per group and run, as for a network. If the group removed a post or shows a warning about our
   posts, post nothing more there and report: a human decides how to go on.

## Pinterest (futrspace)

Worked once, on 2026-12-21. The `id` and `data-test-id` attributes are the reliable handles.

1. Open `https://de.pinterest.com/pin-creation-tool/`. The page needs up to 20 seconds until the form is there:
   wait for `#storyboard-upload-input` before the upload, and check for "Pin drafts (1)" after it.
2. Picture: `preview_act` upload with locator `#storyboard-upload-input`.
3. Title: `preview_act` type into `#storyboard-selector-title` with `clear: true`.
4. Description: click `[aria-label="Describe your Pin"]`, then paste by an event as on Facebook, with this selector.
5. Link: type into `#WebsiteField` with `clear: true`.
6. Board: click `[data-test-id="board-dropdown-select-button"]`. Existing board: click `[data-test-id="board-row-<name>"]`.
   New board (one per universe): `[data-test-id="create-board-button"]`, type the name into `#boardEditName`, leave
   `#secret` unchecked, click `[role=dialog] button:has-text("Create")`. Check that the dropdown shows the board.
7. AI labels, for pictures whose credit says "generated": check `input[id^="pin-draft-ai-disclosure"]:not([id$="synthetic-performer"])`,
   and `input[id$="synthetic-performer"]` as well if the picture shows people.
8. Check title, description, link, board and labels, then click `[data-test-id="storyboard-creation-nav-done"] button` ("Publish").
   The form is empty again afterwards, there is no message.
9. The link: open the board (`https://de.pinterest.com/futrspace/<board name in lower case with hyphens>/`) and take the
   newest `a[href*="/pin/"]` of our pin (it has an `/analytics` link next to it). Ignore links with `epik=`, they are ads.
   Write it down as `https://www.pinterest.com/pin/<id>/`.

Statistics and polls go to the board of their universe, too. The alt text of a pin has not been set so far
(the field is under "More options", not tried).

## Instagram (futrspace)

In the automatic runs since 2026-12-22, on the request of a human. Worked twice by hand on 2026-12-22, for pictures. Statistics and polls are posted the same way, with the picture that `next` gives: Instagram has no polls in posts, the options are in the picture and the text. Not tried yet for them.

1. Open `https://www.instagram.com/futrspace/`. The profile must show "Edit profile" (then the browser is logged in as `futrspace`, not as a person).
2. Click `svg[aria-label="Post"] >> nth=0`. The dialog "Create new post" opens.
3. Picture: `preview_act` upload with locator `[role=dialog] input[type=file]`. The dialog is called "Crop" then.
4. Click `[role=dialog] svg[aria-label="Select crop"]`, then the text "Original", so that the picture is not cut square. Then "Next" twice (crop, filters).
5. Text: click `[role=dialog] [role=textbox][aria-label="Add a caption..."]`, then paste by an event as on Facebook, with this selector. The counter ("935/2,200") must show the length of the text.
6. AI label, for pictures whose credit says "generated": `document.querySelector('[role=dialog] input[aria-label="Add AI label"]').click()` in `preview_evaluate` (a click with `preview_act` times out, something covers the switch), then check `.checked`.
7. Alt text: click the text "Accessibility", type the caption into `[role=dialog] input[placeholder="Alt text"]`.
8. Click the text "Share" in the dialog. Some seconds later a dialog "Post shared" says "Your post has been shared."
9. The link: open the profile again and take the first `a[href*="/p/"]`. Write it down as `https://www.instagram.com/p/<id>/`.
