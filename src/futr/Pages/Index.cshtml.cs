using System.Text.Json;

namespace futr.Pages
{
    public class IndexModel : FutrPageModel
    {
        public const int NewCivilizationsMax = 20;
        public const int NewCivilizationsVisible = 8;
        public const int NewUniversesMax = 10;
        public const int NewMetricsVisible = 10;

        // key in the plot data => metric id
        private static readonly (string Key, string Metric)[] PlotMetrics = {
            ("pop", "Population"),
            ("k", "Kardashev"),
            ("tl", "Techlevel"),
            ("dom", "Domain"),
            ("reach", "Reach"),
            ("pl", "Planets"),
            ("ships", "Warships"),
        };

        public List<Universe> Universes { get; private set; } = new();
        public List<Civilization> Civilizations { get; private set; } = new();
        public List<Metric> Metrics { get; private set; } = new();
        public List<Civilization> NewCivilizations { get; private set; } = new();
        public List<Universe> NewUniverses { get; private set; } = new();
        /// <summary>All listed metrics, the new ones first: those with the tag "new" by order and date,
        /// then the others by date. The page shows the first NewMetricsVisible, the rest on demand.</summary>
        public List<Metric> NewMetrics { get; private set; } = new();
        public int PowerCount { get; private set; }
        public int DatapointCount { get; private set; }
        public string PlotData { get; private set; } = "{}";

        public IndexModel(FutrApp app) : base(app, "Index")
        {
        }

        public void OnGet()
        {
            Universes = Ui.ListedUniverses(App.Data);
            Civilizations = Ui.ListedCivilizations(App.Data);
            Metrics = Ui.ListedMetrics(App.Data);
            PowerCount = Universes.Sum(u => u.Powers.Count);
            DatapointCount = Civilizations.Sum(c => c.Datapoints.Count);

            NewCivilizations = Civilizations
                .Where(c => c.Tags.Contains(Ui.NewTag))
                .OrderByDescending(c => c.Created)
                .ThenBy(c => c.Title)
                .Take(NewCivilizationsMax)
                .ToList();

            NewUniverses = Universes
                .Where(u => u.Tags.Contains(Ui.NewTag))
                .OrderByDescending(u => u.Created)
                .ThenBy(u => u.Title)
                .Take(NewUniversesMax)
                .ToList();

            NewMetrics = Metrics
                .OrderByDescending(m => m.Tags.Contains(Ui.NewTag))
                .ThenBy(m => m.Tags.Contains(Ui.NewTag) ? m.Order : 0.0)
                .ThenByDescending(m => m.Created)
                .ThenBy(m => m.Title)
                .ToList();

            PlotData = BuildPlotData();
        }

        private string BuildPlotData()
        {
            var universes = Universes
                .Where(u => u.Civilizations.Count > 0)
                .Select(u => new Dictionary<string, object?> {
                    ["id"] = u.SeoName,
                    ["name"] = u.Title,
                    ["acid"] = u.Id == Ui.RealityUniverse,
                });

            var civs = Civilizations.Select(c => {
                var civ = new Dictionary<string, object?> {
                    ["u"] = c.Universe.SeoName,
                    ["name"] = c.Title,
                    ["href"] = Ui.CivilizationUrl(c),
                };
                // tooltip texts of metrics with named levels: Domain 12 is "Interstellar Empire (12)"
                var names = new Dictionary<string, string>();
                foreach (var (key, metric) in PlotMetrics) {
                    civ[key] = c.Datapoints.TryGetValue(metric, out var dp) ? ValueFormat.Parse(dp.Value) : null;
                    var name = dp == null ? null : ValueFormat.LevelText(dp.Value, App.Data.GetMetric(metric));
                    if (name != null) {
                        names[key] = name;
                    }
                }
                if (names.Count > 0) {
                    civ["names"] = names;
                }
                return civ;
            });

            return JsonSerializer.Serialize(new { universes, civs });
        }
    }
}
