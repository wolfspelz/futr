using Microsoft.AspNetCore.Mvc;

namespace futr.Pages;

public class CivilizationModel : FutrPageModel
{
    /// <summary>Columns of the list of all civilizations.</summary>
    public static readonly string[] ListMetrics = { "Population", "Planets", "Kardashev", "Techlevel", "Domain", "Reach" };

    public const int MaxSiblings = 4;
    public const int MaxCompareMetrics = 8;

    public record CompareBar(Civilization Civilization, bool Me, double Width, string Text, string Hover);
    public record CompareRow(string MetricId, bool IsLog, List<CompareBar> Bars);

    public Models.Civilization? Item { get; private set; }
    public List<Models.Civilization> List { get; private set; } = new();
    public List<Models.Civilization> Siblings { get; private set; } = new();
    public List<CompareRow> Comparison { get; private set; } = new();

    public CivilizationModel(FutrApp app) : base(app, nameof(CivilizationModel)) { }

    public IActionResult OnGet(string? id)
    {
        if (id == null) {
            List = Ui.ListedCivilizations(App.Data);
        } else {
            var item = App.Data.GetCivilization(id);
            if (item == null) {
                return NotFound();
            }
            Item = item;
            BuildComparison(item);
        }

        return Page();
    }

    /// <summary>Compares the civilization with its nearest neighbours in time from the same universe.</summary>
    private void BuildComparison(Civilization me)
    {
        Siblings = me.Universe.Civilizations.Values
            .Where(c => c != me)
            .OrderBy(c => me.Year == long.MinValue || c.Year == long.MinValue ? double.MaxValue : Math.Abs((double)c.Year - me.Year))
            .ThenBy(c => c.Title)
            .Take(MaxSiblings)
            .ToList();
        if (Siblings.Count == 0) {
            return;
        }

        var metricIds = me.Universe.ShowcaseMetrics.Length > 0 ? me.Universe.ShowcaseMetrics : me.Datapoints.Keys.ToArray();
        foreach (var metricId in metricIds) {
            var metric = App.Data.GetMetric(metricId);
            if (!ValueFormat.IsNumeric(metric) || ValueFormat.IsYear(metric)) {
                continue;
            }

            var values = new List<(Civilization Civ, double Value, string Raw)>();
            foreach (var civ in new[] { me }.Concat(Siblings)) {
                if (civ.Datapoints.TryGetValue(metricId, out var dp) && ValueFormat.TryParse(dp.Value, out var v)) {
                    values.Add((civ, v, dp.Value));
                }
            }
            if (values.Count < 2 || values[0].Civ != me) {
                continue;
            }

            var scale = ValueScale.For(values.Select(x => x.Value), metric);
            var bars = values
                .Select(x => new CompareBar(x.Civ, x.Civ == me, scale.Position(x.Value), ValueFormat.Display(x.Raw, metric), ValueFormat.Hover(x.Raw, metric)))
                .ToList();
            Comparison.Add(new CompareRow(metricId, scale.IsLog, bars));
            if (Comparison.Count >= MaxCompareMetrics) {
                break;
            }
        }
    }
}
