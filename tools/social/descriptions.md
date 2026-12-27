# Rules for the descriptions of pictures in social media posts

A picture post has the question, the caption, the line of the civilization and the description of the picture.
The description is the `description` of the image block in the info.yaml (see `.claude/rules/content.md`, Image Descriptions).
New pictures get it when they are generated. Older pictures have none.

## When

1. **As soon as a picture is planned for publication, it needs a description.** Planned means: it is in `order.yaml` (first), or in
   the part of the plan of `social.py` that is prepared for posting. `social.py` warns about planned pictures without a description
   and lists them in `output/social-preview/missing-descriptions.txt`.
2. An agent writes the missing descriptions as drafts. A human reviews every post before it is published and revises the description.
   No picture is posted with a description that no human has read.

## How

3. **Look at the picture first**, then read its caption, its prompt and the page of the entity it belongs to.
4. **Research the scene.** The page of the civilization often does not cover what the picture shows (a place, a ship, a people, an event).
   Then research it again: the wikis of the universe and other sources, with web search, and with the browser where a site blocks.
   The goal is a description that tells a fan something true and specific about the scene.
   **The bar is high** (decided by a human on 2026-12-27): every description starts with thorough research and a brainstorming,
   never with what the page of the civilization or general knowledge already says. Read the primary sources where they can be
   reached (novel chapters, sourcebooks, author infodumps, wiki pages and their sources), collect specific facts that a fan may not
   know (a scene from a book that matches the picture, a number, a rule, a custom, a name, an event), then brainstorm several
   angles and choose the one that makes the scene interesting. A text that only repeats well-known facts is not finished.
5. **Describe the scene in the lore**: where and when it is, who and what is in the picture, what happens, why it matters in this universe.
   Not the picture as a picture: no style, light, camera, no "generated", "reconstruction" or "free interpretation".
6. **Only what is true.** Every fact needs a source or our own data. Say nothing about details the picture shows but the lore does not
   know (we do not invent names, numbers or events for them). The lore is true: no criticism, no jokes at the cost of the universe.
7. **Short.** One to three paragraphs, 200 to 800 characters in all. The first sentence must stand alone, networks cut the rest.
   Language of the caption.
8. **Present tense.** The picture is now. What happens in the scene, and what follows from it, is told in the present tense,
   also when the date lies in the past of the universe or of the reader: "Goratschin zerstört die Relaisstation ... das Schiff hebt ab",
   "In 2161 the Andorian Empire joins Earth, Vulcan and Tellar", not "hat zerstört", "ist abgehoben", "joined".
   Past tense only for what lies before the scene (how the ship was built, when the city was founded).
9. **Tie the picture to the lore.** Say where in the lore the things are that one sees (Mount Royal above the old town, the new city
   with its glass towers across the bay), and end, where there is one, with what the scene means for the civilization
   (the small Solar Fleet gets one of the largest known warships).
10. Do not repeat the caption, and do not ask a question: the question comes from `questions.yaml` and follows right after the
    description. A picture post reads: caption, civilization and universe, description, question, then image credit, link and tags.
    Ideally the end of the description leads to the question (its last sentence names what the question asks about).

## Where

11. Write it with `python tools/image-mgmt/image-mgmt.py describe --src "<file name>" --description-file "<file>"`. It goes into every
   info.yaml that uses the picture, so the site and the posts have the same text.
12. `descriptions.yaml` is only for the exception: a post that should carry another text than the site, or none.
