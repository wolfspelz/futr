using System.Text.Json;

namespace futr.Pages
{
    public class IndexModel : FutrPageModel
    {
        public const int NewCivilizationsMax = 20;
        public const int NewCivilizationsVisible = 8;
        public const int NewUniversesMax = 10;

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

        // name on the wish list => universe id, once it exists
        public static readonly (string Name, string? UniverseId)[] WantedUniverses = {
            ("Star Wars", "Star Wars"),
            ("Star Trek", "Star Trek"),
            ("Babylon 5", "Babylon 5"),
            ("Dune", "Dune"),
            ("Perryversum", "Perry Rhodan"),
            ("The Culture (Banks)", "The Culture"),
            ("Known Space (Niven)", "Known Space"),
            ("Honorverse", "Honorverse"),
            ("The Verse (Firefly)", "Firefly"),
            ("Eve Online", "Eve Online"),
            ("Alliance–Union (C. J. Cherryh)", "Alliance-Union"),
            ("Technic Civilization (Poul Anderson)", "Technic Civilization"),
            ("Zones of Thought (Vernor Vinge)", "Zones of Thought"),
            ("TRAVELLER", "Traveller"),
            ("PANEC", "PANEC"),
            ("Galactic Developments", "Galactic Developments"),
        };

        public List<Universe> Universes { get; private set; } = new();
        public List<Civilization> Civilizations { get; private set; } = new();
        public List<Metric> Metrics { get; private set; } = new();
        public List<Civilization> NewCivilizations { get; private set; } = new();
        public List<Universe> NewUniverses { get; private set; } = new();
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
