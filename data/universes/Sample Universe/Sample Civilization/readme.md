A civilization is a fraction of a Universe. It may be the entire galaxy or just a single species in a certain year.

A civilization contains datapoints each with their own description.

Each civilization is a folder with:
- descriptions:
    - info.yaml
    - readme.md
- datapoints folders


The name of the folder becomes the name of the civilization.

Write something about the civilization.

# info.yaml

Minimalistic:
```
date: {Year}
```

Full:
```
date: {Year in CE}
power: {Power name}
title: {Name to overrride the folder name}
tags: {List of tags (new: appear in what's new, index: appear in index, e.g. [new, index]}
order: {Numerical order controlling the position lists, float, 0 is default, -1000.0 mean show early in lists, 1000.0 means show late}
editors: {list of github handles, e.g. [wolfspelz]}
links:
    - link: {Page URL}
      text: {Link text}
    - link: {Page URL}
      text: {Link text}
images:
    - src: {Image URL}
      text: {Image caption}
      link: {Image source page and link target}
      author: {Creator/artist name}
      license: {Short license identifier, e.g. CC BY-SA 4.0}
      legal: {Full license text or URL}
      tags: [main]  # "main" = primary/tile image for lists
    - src: {Image URL}
      text: {Image caption}
      link: {Image source page and link target}
summary: |
    Short description beside the main image, 50 to 90 words in 1 to 4 short paragraphs.
    The first sentence also works alone.
readme: |
    Readme text in case there is no readme.md file.
    More readme text. This is a YAML multiline text.
```

See other civilizations for examples.
