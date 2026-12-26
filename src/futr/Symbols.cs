namespace futr;

/// <summary>Picks the drawings of the metrics: one for a metric as such and one for a value of a metric.
/// The drawings lie in the metric folders (data/metrics/&lt;metric&gt;/&lt;symbol&gt;.svg), the symbols section
/// of the info.yaml there says which one stands for which value (see SymbolTable).</summary>
public static class Symbols
{
    /// <summary>For metrics without drawings of their own.</summary>
    public const string Fallback = "/images/metric.svg";

    /// <summary>A metric with the drawing for the value a civilization has in it.</summary>
    public record Pick(string MetricId, string Url, string Title);

    /// <summary>Address of a drawing in a metric folder, served by MetricFileController.</summary>
    public static string Url(Metric metric, string symbol)
    {
        return "/metrics/" + Uri.EscapeDataString(metric.Id) + "/" + Uri.EscapeDataString(symbol) + ".svg";
    }

    /// <summary>The drawing that stands for a metric, e.g. on its tile. A plain gauge if it has none.</summary>
    public static string ForMetric(Metric metric)
    {
        return metric.Symbols.Typical != "" ? Url(metric, metric.Symbols.Typical) : Fallback;
    }

    /// <summary>All drawings of a metric in the order of its symbols table, each with the values it stands for.</summary>
    public static List<(string Url, string Label)> AllOf(Metric metric)
    {
        var result = new List<(string Url, string Label)>();
        var levels = metric.Symbols.Levels;
        for (var i = 0; i < levels.Count; i++) {
            var from = levels[i].From;
            var next = i + 1 < levels.Count ? levels[i + 1].From : null;
            var label = from != null && ValueFormat.LevelText(ValueFormat.Raw(from.Value), metric) is string text ? text
                : from != null ? "from " + ValueFormat.Readable(from.Value)
                : next != null ? "below " + ValueFormat.Readable(next.Value)
                : "any value";
            result.Add((Url(metric, levels[i].Symbol), label));
        }
        foreach (var word in metric.Symbols.Words) {
            var label = word.Match == null ? "anything else" : "text with " + word.Match.ToString().Replace(@"\b", "").Replace("|", ", ");
            result.Add((Url(metric, word.Symbol), label));
        }
        return result.GroupBy(s => s.Url).Select(g => (g.Key, string.Join("; ", g.Select(s => s.Label)))).ToList();
    }

    /// <summary>The drawing for one value of a metric, null if there is none for it.</summary>
    public static string? ForValue(FutrData data, string metricId, string? value)
    {
        var metric = data.GetMetric(metricId);
        var symbol = metric?.Symbols.Find(value);
        return symbol == null ? null : Url(metric!, symbol);
    }

    /// <summary>The symbols of all civilizations of one state of the data, one table per view of the data. A reload creates
    /// new civilization objects, so a civilization that is not in the table means the data changed and the table is built again.</summary>
    private static readonly System.Runtime.CompilerServices.ConditionalWeakTable<FutrData, Dictionary<Civilization, Pick?>> _assigned = new();

    /// <summary>The symbol of a civilization in table rows. It is the same for every visitor and on every page
    /// as long as the data stays the same.</summary>
    public static Pick? ForCivilization(FutrData data, Civilization civilization)
    {
        if (!_assigned.TryGetValue(data, out var assigned) || !assigned.TryGetValue(civilization, out var pick)) {
            assigned = Assign(data, data.Universes.Values.SelectMany(u => u.Civilizations.Values).Append(civilization).Distinct());
            _assigned.AddOrUpdate(data, assigned);
            pick = assigned[civilization];
        }
        return pick;
    }

    /// <summary>Gives every civilization one of its metrics. Each civilization has its own fixed order of preference
    /// (see Preferences). They choose one after the other, the oldest entry first, and take the first symbol that
    /// no one has taken yet. If all of theirs are taken, the least used one. A new civilization chooses last
    /// and does not change the symbols of the others.</summary>
    public static Dictionary<Civilization, Pick?> Assign(FutrData data, IEnumerable<Civilization> civilizations)
    {
        var result = new Dictionary<Civilization, Pick?>();
        var used = new Dictionary<string, int>();
        foreach (var civ in civilizations.OrderBy(c => c.Created).ThenBy(c => Key(c), StringComparer.Ordinal)) {
            var picks = Preferences(data, civ);
            var pick = picks.FirstOrDefault(p => !used.ContainsKey(p.Url))
                ?? picks.OrderBy(p => used[p.Url]).FirstOrDefault();
            if (pick != null) {
                used[pick.Url] = used.GetValueOrDefault(pick.Url) + 1;
            }
            result[civ] = pick;
        }
        return result;
    }

    /// <summary>The metrics of a civilization that have a drawing, in the order of a hash of civilization and metric.
    /// Every civilization gets a different order. A metric that is added or removed leaves the order of the others alone.</summary>
    public static List<Pick> Preferences(FutrData data, Civilization civilization)
    {
        var key = Key(civilization);
        return civilization.Datapoints
            .Where(kv => data.GetMetric(kv.Key)?.Symbols.Rows ?? false)
            .Select(kv => (Id: kv.Key, Text: ValueFormat.Hover(kv.Value.Value, data.GetMetric(kv.Key)), Url: ForValue(data, kv.Key, kv.Value.Value)))
            .Where(p => p.Url != null)
            .OrderBy(p => Hash(key + "|" + p.Id))
            .ThenBy(p => p.Id, StringComparer.Ordinal)
            .Select(p => new Pick(p.Id, p.Url!, p.Id + ": " + (p.Text.Length > 80 ? p.Text[..80] + "\u2026" : p.Text)))
            .ToList();
    }

    private static string Key(Civilization civilization) => civilization.Universe.Id + "/" + civilization.Id;

    /// <summary>FNV-1a. string.GetHashCode differs from run to run.</summary>
    private static uint Hash(string text)
    {
        var hash = 2166136261;
        foreach (var c in text) {
            hash = (hash ^ c) * 16777619;
        }
        return hash;
    }
}
