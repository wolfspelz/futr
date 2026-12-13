# Metrics

Metrics define values and ranges of values, which are the main content of this project.

Each Metric is a folder containing:

- a descriptive file (YAML): index.yaml
- a readme (Markdown): readme.md
- optionally additional files like images used by the readme
- optionally symbols: one SVG drawing per level, named by the level without the metric name (`05.svg`, `monarchy.svg`)

# File Format 

info.yaml:

|Property|Value|Description|
|-------|--------|-------|
| type |  metric              |  file type  |
| title |  Kardashev Rating   |   title/name to appear on a future web site |
| tags |  [featured, new]           |  tags control how this metric is listed/highlighted, etc.  |
| dataType |  number          |   most values will be numbers, but there might be other value sets |
| unit |  Kardashev           |  the unit of measure (in this case: one Kardashev level  |
| range |  0-3                |  number range  |
| symbols |  see below         |  which drawing in the folder stands for which value  |

# Symbols

Every metric has symbols. A new metric gets its drawings and its `symbols` section when it is created, not later.

- Number metrics: one drawing per level (5 to 11 levels), plus `levels` with the value each drawing starts at. Date metrics use the time axis of First FTL Date with the same 11 thresholds and their own pictogram on top.
- Text metrics: one drawing per kind of value, plus `words` with the patterns, and a last entry without `match` for the rest.
- Style: `viewBox="0 0 56 56"`, `fill="none" stroke="currentColor" stroke-width="1.4"`, round caps and joins, a `<title>` that names metric and level. Filled areas use `fill="currentColor"` with `fill-opacity` 0.25 or 0.5. No fixed colors, so the drawings follow the theme.
- After adding or changing drawings, look at them on the metric page.

The drawings in a metric folder are shown for the values of the metric (on civilization pages, in tables, on the metric tiles).
The `symbols` section of info.yaml says which drawing stands for which value. Symbol names are file names without `.svg`.

```yaml
symbols:
  typical: "05"                       # stands for the metric as such, e.g. on its tile
  round: true                         # optional: round the value to a whole number first
  rows: false                         # optional: never the symbol of a civilization in tables
  tooltip: "{name} ({value})"         # optional: how a value reads in tooltips, see below
  levels:                             # numbers: each entry from its value on up to the next one, in rising order
    - { from: 0, symbol: "00" }       # an entry without from covers everything below the next one
    - { from: 1e4, symbol: "01" }
    - { from: 1e6, symbol: "02", name: "Large" }  # optional name of the level, used by tooltip
  words:                              # texts: the first pattern found in the value (regular expression, any case)
    - { match: 'monarch|kingdom', symbol: monarchy }
    - { symbol: other }               # an entry without match takes the rest
```

`tooltip` is the pattern for the tooltips of a value: `{name}` is the name of its level, `{value}` the readable value.
Domain 12 with `"{name} ({value})"` reads "Interstellar Empire (12)". Without `tooltip`, or for a level without a name,
tooltips show the raw value.

Values below the first `from` get no symbol. The site serves the drawings at `/metrics/<metric>/<symbol>.svg`.

# Examples

- Population
- Population (Humans)
- Population (Aliens)
- Population (Uploads)
- Population (Cyborgs)
- Planets
- Habitats
- Average planetary population
- Major planets
- Less populated planets
- Capital ships
- Average kW per person
- Merchant ships
- Merchant shipping volume [Lj * t] ?
- Raw materials mining/consumption [t]
- Energy consumption
- Energy consumption without space travel
- Star systems
- Dyson spheres
- Banks orbitals
- Ringworlds
- Scientists
- Zoos
- Artists
- Kardashev rating
- Information processing capacity
- Information storage capacity
- Interstellar information bandwidth
- Total interstellar information volume
- Barrow "anti-Kardashev" scale
- Technological level
- Temporal stability
- Moh's scale
- Travel speed
- Typical travel times between population centers
- Travel times to the fringes of known space
- Life expectancy

any other ideas? tell us!
