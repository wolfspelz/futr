using System.Text.RegularExpressions;

namespace futr.Models;

public class Metric : BaseModel
{
    public string Type { get; set; } = "";
    public string Unit { get; set; } = "";
    public string Range { get; set; } = "";

    /// <summary>Which drawing in the metric folder stands for which value, from the symbols section of info.yaml.</summary>
    public SymbolTable Symbols { get; set; } = new();

    public Metric(string id) : base(id)
    {
    }

    public new JsonPath.Node fromYaml(string yaml)
    {
        var node = base.fromYaml(yaml);

        Type = node["type"].AsString.Trim();
        Unit = node["unit"].AsString.Trim();
        Range = node["range"].AsString.Trim();
        Symbols = SymbolTable.FromYaml(node["symbols"]);

        return node;
    }
}

/// <summary>
/// The symbols section of a metric:
/// typical: the drawing that stands for the metric as such.
/// levels: numbers, each entry from its value on up to the next one (entries in rising order, an entry without from covers everything below).
/// A level may have a name ("Interstellar Empire").
/// tooltip: how a value reads in tooltips, a pattern with {name} (name of the level) and {value} (the readable value),
/// e.g. "{name} ({value})" for "Interstellar Empire (12)". Without it tooltips show the raw value.
/// words: texts, the first entry whose pattern is found in the value (an entry without match takes the rest).
/// round: round numbers to whole ones first. rows: false keeps the metric out of the choice for civilizations in tables.
/// </summary>
public class SymbolTable
{
    public record Level(double? From, string Symbol, string Name = "");
    public record Word(Regex? Match, string Symbol);

    public string Typical { get; set; } = "";
    public bool Round { get; set; }
    public bool Rows { get; set; } = true;
    public string Tooltip { get; set; } = "";
    public List<Level> Levels { get; set; } = new();
    public List<Word> Words { get; set; } = new();

    public static SymbolTable FromYaml(JsonPath.Node node)
    {
        var table = new SymbolTable();
        if (!node.IsDictionary) {
            return table;
        }
        table.Typical = node["typical"].AsString.Trim();
        table.Round = node["round"].AsString.Trim().Equals("true", StringComparison.OrdinalIgnoreCase);
        table.Rows = !node["rows"].AsString.Trim().Equals("false", StringComparison.OrdinalIgnoreCase);
        table.Tooltip = node["tooltip"].AsString.Trim();
        foreach (var level in node["levels"].AsList) {
            var symbol = level["symbol"].AsString.Trim();
            if (symbol != "") {
                table.Levels.Add(new Level(ValueFormat.Parse(level["from"].AsString), symbol, level["name"].AsString.Trim()));
            }
        }
        foreach (var word in node["words"].AsList) {
            var symbol = word["symbol"].AsString.Trim();
            var match = word["match"].AsString;
            if (symbol != "") {
                table.Words.Add(new Word(match == "" ? null : new Regex(match, RegexOptions.IgnoreCase), symbol));
            }
        }
        return table;
    }

    /// <summary>The drawing for a value, null if the table has none for it.</summary>
    public string? Find(string? raw)
    {
        if (string.IsNullOrWhiteSpace(raw)) {
            return null;
        }
        if (Words.Count > 0) {
            return Words.FirstOrDefault(w => w.Match == null || w.Match.IsMatch(raw))?.Symbol;
        }
        return FindLevel(raw)?.Symbol;
    }

    /// <summary>The name of the level a value lies in, null if the level has none or the value is no number of the table.</summary>
    public string? Name(string? raw)
    {
        var name = FindLevel(raw)?.Name;
        return string.IsNullOrEmpty(name) ? null : name;
    }

    private Level? FindLevel(string? raw)
    {
        if (Levels.Count == 0 || !ValueFormat.TryParse(raw, out var value)) {
            return null;
        }
        if (Round) {
            value = Math.Round(value, MidpointRounding.AwayFromZero);
        }
        Level? found = null;
        foreach (var level in Levels) {
            if (level.From == null || value >= level.From) {
                found = level;
            }
        }
        return found;
    }
}
