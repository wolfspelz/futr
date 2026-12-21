# Automatic posting

Three times a day a run posts the next post of the plan on every active network. A human asked for this on 2026-12-22.
For now the run is an agent in a T3 Code thread that works in the internal browser (`preview_*` tools), where a human
has logged in on Reddit, Facebook and Pinterest. It only runs while that thread is open. A server comes later.

- Networks and slots: `posting.yaml` (active: Reddit, Facebook page, Pinterest; slots 9, 12 and 18 o'clock, each at a random minute).
- What goes out: `posting.py next`. What went out: `published.yaml`, written by `posting.py done`.
- Three scheduled tasks of T3 Code start the runs ("FUTR posting: morning", "noon", "evening"). A fourth one
  ("FUTR posting: times for tomorrow") moves them every evening to new random minutes from `posting.py times`.

## A run

1. `python -B tools/social/social.py --count 60` builds the plan new (one to two minutes). Stop if it fails.
2. `python -B tools/social/posting.py next --slot <slot>` gives the next post of each network.
   - `slot_done: true`: this slot has posted today. Stop, post nothing.
   - `held_back`: the post has no question or its picture has no description. Do not post it and nothing after it
     on that network. Say so in the report: a human has to write and approve them.
   - `nothing`: the plan is used up for this network.
3. Post on one network after the other: Reddit, Facebook, Pinterest. Use exactly the texts, title, flair, board,
   link and picture that `next` gives. Change nothing, shorten nothing, add nothing.
4. Right after each post: read it back on the site, take its link, and write it down with
   `python -B tools/social/posting.py done "<key>" <network> <url> --by "<model and version> in the T3 Code browser, scheduled run on the request of a human" --note "<board or subreddit and flair, labels set, anything that differs>"`.
   Do this before the next network, so that nothing is posted twice.
5. `python -B tools/social/posting.py finish --slot <slot>`, also when a network failed.
6. Close the browser tabs that the run opened. Report in German, short: what was posted where, with links, what failed
   and what a human has to do. Do not commit.

## Rules

- **Never post twice.** If it is unclear whether a post went out (timeout, error after the click on Post), look at
  the subreddit, the page or the board first. If it is there, write it down. Only if it is not there, try once more.
- **At most two tries per network and run.** Then leave this network for this run and report. The next slot takes the same post again.
- **A human does logins.** If a site asks for a login, a password, a code or a captcha, or shows a warning about the
  account, stop on that network and report. Never type credentials.
- **Only our own accounts:** r/FUTRspace, the Facebook page (not the group, not the personal profile) and the Pinterest
  account `futrspace`. Nothing else is posted, edited or answered. Comments of people are answered by a human.
- Open the browser visibly (`preview_open` with `open: true`, `reuseExistingTab: false`) and pass the `tabId` of the run's own tab.
- Clicks with `preview_act`, not with JavaScript: menus of Reddit do not open on a JavaScript click.
  Wait inside `preview_evaluate` (`new Promise(r => setTimeout(...))`), at most 10 seconds per call.
  Do not rely on coordinates from an earlier run.
- The sites change. If a step below does not fit any more, look at the page (screenshot, DOM), find the new way,
  and write it down here.

## Reddit (r/FUTRspace)

Account u/NordenEsstisch. Pictures are image posts with the text below, statistics and polls are text posts.
Every post needs its flair (`Picture`, `Datapoint`, `Poll`).

1. Open `https://www.reddit.com/r/FUTRspace/submit/?type=IMAGE` for a picture, `?type=TEXT` otherwise.
2. Type the title into the textbox "Title".
3. Picture: `preview_act` upload with locator `r-post-media-input input[type=file] >> nth=0` and the path of the picture.
   The preview needs some seconds to appear. Wait for it (an `img` with a `blob:` source) and **upload only once**:
   a second upload makes a gallery of two pictures.
4. Body: "..." (More options) of the editor, "Switch to Markdown", click the textarea, type the text.
   The text is Markdown and keeps its blank lines when typed into the Markdown editor.
5. "Add flair and tags", select the flair ("View all" shows the ones that are hidden), "Add".
6. Check title, picture, text and flair on the form, then "Post".
7. After Post the page goes to the feed of the subreddit, not to the post: waiting for `/comments/` in the address times out.
   Read the new post in the feed (`https://www.reddit.com/r/FUTRspace/new/`): title, flair, text, picture, and its link.

Reddit's JSON addresses are blocked, read the DOM (`shreddit-post`, `[slot="text-body"]`). Much of the page is in
shadow DOM: `document.body.innerText` misses it, walk the `shadowRoot`s or use a screenshot.
Tested on 2026-12-22 up to step 3 for a picture (not posted) and on 2026-12-20 in full for a text post.

## Facebook (page FUTR: Civilizations Measured)

Worked once, on 2026-12-21.

1. Open `https://www.facebook.com/futrspace`. The heading "Manage Page" shows that the browser acts as the page.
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
8. `[role=button][aria-label="Post"]` in the composer. If a dialog offers a "Call Now" button some seconds later: "Not now".
9. The link: open `https://www.facebook.com/futrspace` again, scroll a bit, find the post by its first words and take the
   photo link above it (`https://www.facebook.com/photo/?fbid=...`, without what follows `&`). The text must be there exactly once.

## Pinterest (futrspace)

Worked once, on 2026-12-21. The `id` and `data-test-id` attributes are the reliable handles.

1. Open `https://de.pinterest.com/pin-creation-tool/`.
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
