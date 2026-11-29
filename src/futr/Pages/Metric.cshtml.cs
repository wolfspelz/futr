using Microsoft.AspNetCore.Mvc;

namespace futr.Pages;

public class MetricModel : FutrPageModel
{
    /// <summary>One civilization on the scale chart. Dots that would overlap are stacked.</summary>
    public record Dot(Civilization Civilization, double Left, int Level, string Text, bool Reality);

    /// <summary>Width of one stack on the scale chart in percent of the axis.</summary>
    private const double BinWidth = 1.25;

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
        var stacks = new Dictionary<int, int>();
        foreach (var n in numbers.OrderBy(n => n.Value).ThenBy(n => n.Civ.Title)) {
            var bin = (int)Math.Round(Scale.Position(n.Value) / BinWidth);
            stacks.TryGetValue(bin, out var level);
            stacks[bin] = level + 1;
            Dots.Add(new Dot(n.Civ, Math.Min(100, bin * BinWidth), level, ValueFormat.Display(n.Dp.Value, metric), n.Civ.Universe.Id == Ui.RealityUniverse));
        }
        Levels = stacks.Values.Max();
    }
}
