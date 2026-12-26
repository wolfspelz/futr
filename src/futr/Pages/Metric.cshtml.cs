using Microsoft.AspNetCore.Mvc;

namespace futr.Pages;

public class MetricModel : FutrPageModel
{
    /// <summary>One civilization on the scale chart. Dots that would overlap are stacked, five high, then the next column to the right,
    /// as long as there is room before the next value. Then the stacks grow higher.</summary>
    public record Dot(Civilization Civilization, Datapoint Datapoint, double Left, int Level, string Text, bool Reality);

    /// <summary>Width of one column of dots on the scale chart in percent of the axis.</summary>
    private const double BinWidth = 1.25;

    /// <summary>Dots per column. More dots of the same value go to the columns on the right while there is room.</summary>
    private const int StackHeight = 5;

    public string Id { get; private set; } = "";
    public Models.Metric Item { get; private set; } = new Metric("");
    public List<Models.Metric> List { get; private set; } = new();
    public Dictionary<string, int> UseCounts { get; private set; } = new();

    public List<(Civilization Civilization, Datapoint Datapoint)> Values { get; private set; } = new();
    public ValueScale? Scale { get; private set; }
    public List<Dot> Dots { get; private set; } = new();
    public int Levels { get; private set; }

    public MetricModel(FutrApp app) : base(app, nameof(MetricModel)) { }

    public IActionResult OnGet(string? id)
    {
        if (id == null) {
            List = App.Data.GetMetrics();
            UseCounts = Ui.ListedCivilizations(App.Data)
                .SelectMany(c => c.Datapoints.Keys)
                .GroupBy(k => k)
                .ToDictionary(g => g.Key, g => g.Count());
        } else {
            Id = id;
            var metric = App.Data.GetMetric(id);
            if (metric == null) {
                return NotFound();
            }
            Item = metric;
            BuildValues(metric);
        }

        return Page();
    }

    private void BuildValues(Metric metric)
    {
        Values = Ui.ListedCivilizations(App.Data)
            .Where(c => c.Datapoints.ContainsKey(metric.SeoName))
            .Select(c => (c, c.Datapoints[metric.SeoName]))
            .ToList();

        if (!ValueFormat.IsNumeric(metric)) {
            return;
        }

        var numbers = new List<(Civilization Civ, Datapoint Dp, double Value)>();
        foreach (var (civ, dp) in Values) {
            if (ValueFormat.TryParse(dp.Value, out var v)) {
                numbers.Add((civ, dp, v));
            }
        }
        if (numbers.Count < 2) {
            return;
        }

        Scale = ValueScale.For(numbers.Select(n => n.Value), metric);
        // dots of the same column of the axis form a group. A group fills columns from its own one to the right,
        // five high, up to the column of the next group. If they do not fit, the stack grows higher.
        var lastColumn = (int)Math.Floor(100 / BinWidth);
        var groups = numbers
            .OrderBy(n => n.Value).ThenBy(n => n.Civ.Title)
            .GroupBy(n => Math.Clamp((int)Math.Round(Scale.Position(n.Value) / BinWidth), 0, lastColumn))
            .ToList();
        for (var g = 0; g < groups.Count; g++) {
            var bin = groups[g].Key;
            var room = (g + 1 < groups.Count ? groups[g + 1].Key : lastColumn + 1) - bin;
            var dots = groups[g].ToList();
            var height = Math.Max(StackHeight, (int)Math.Ceiling(dots.Count / (double)room));
            for (var i = 0; i < dots.Count; i++) {
                var n = dots[i];
                Dots.Add(new Dot(n.Civ, n.Dp, (bin + i / height) * BinWidth, i % height, ValueFormat.LevelText(n.Dp.Value, metric) ?? ValueFormat.Display(n.Dp.Value, metric, n.Civ.Universe.Calendar), n.Civ.Universe.Id == Ui.RealityUniverse));
            }
            Levels = Math.Max(Levels, Math.Min(height, dots.Count));
        }
    }
}
