using futr.Models;

namespace futr;

public class FutrData
{
    public IDataProvider DataProvider = new TabConvertingFileDataProvider();
    public IDataStructureProvider StructureProvider = new FileStructureProvider();
    public ICallbackLogger Log = new NullCallbackLogger();
    public string FolderPath = ".";
    public string MetricsSubfolder = "metrics";
    public string UniversesSubfolder = "universes";
    public string PowersSubfolder = "_powers";
    public string ArtworkSubfolder = "_artwork";
    public string YamlInfoFileName = "info.yaml";
    public string ReadmeFileName = "readme.md";
    public string WantedFileName = "wanted.yaml";

    public Dictionary<string, Metric> Metrics = new();
    public Dictionary<string, Universe> Universes = new();
    public Dictionary<string, Civilization> Civilizations = new();
    public Dictionary<string, Power> Powers = new();
    public List<WantedUniverse> WantedUniverses = new();

    /// <summary>Which part of the entries stays after loading. Without a view everything stays, rejected entries too
    /// (tools like the Image Sorter and the Incoming page need every file).</summary>
    public DataView? View;

    public FutrData()
    {
    }

    public FutrData(DataView? view)
    {
        View = view;
    }

    public void Load(string folderPath)
    {
        Log.Info($"{folderPath}");
        FolderPath = folderPath;

        LoadMetrics(Path.Combine(folderPath, MetricsSubfolder));
        LoadUniverses(Path.Combine(folderPath, UniversesSubfolder));
        LoadWantedUniverses(Path.Combine(folderPath, UniversesSubfolder, WantedFileName));

        ApplyView();
        ExtractCivilizations();
        ExtractPowers();
        LinkCivilizationsToPowers();

        CheckUsedMetrics();
    }

    public void Unload()
    {
        Log.Info("");

        Metrics = new();
        Universes = new();
        Civilizations = new();
        Powers = new();
        WantedUniverses = new();
    }

    public void Reload()
    {
        Unload();
        Load(FolderPath);
    }

    /// <summary>Removes the entries that do not belong to the view. Rejected entries go in every view.
    /// Verified keeps what is verified up to the universe. Unverified keeps the datapoints, civilizations, powers
    /// and universes that are not verified, and verified ones above them only as the way to them.</summary>
    private void ApplyView()
    {
        if (View == null) {
            return;
        }
        var view = View.Value;

        foreach (var (universeId, universe) in Universes.ToList()) {
            foreach (var (civilizationId, civilization) in universe.Civilizations.ToList()) {
                foreach (var (datapointId, datapoint) in civilization.Datapoints.ToList()) {
                    if (datapoint.IsRejected || view == DataView.Verified && !datapoint.IsVerified || view == DataView.Unverified && datapoint.IsVerified) {
                        civilization.Datapoints.Remove(datapointId);
                    }
                }
                if (civilization.IsRejected || view == DataView.Verified && !civilization.IsVerified || view == DataView.Unverified && civilization.IsVerified && civilization.Datapoints.Count == 0) {
                    universe.Civilizations.Remove(civilizationId);
                }
            }
            foreach (var (powerId, power) in universe.Powers.ToList()) {
                var hasCivilizations = universe.Civilizations.Values.Any(c => c.PowerId == powerId);
                if (power.IsRejected || view == DataView.Verified && !power.IsVerified || view == DataView.Unverified && power.IsVerified && !hasCivilizations) {
                    universe.Powers.Remove(powerId);
                }
            }
            if (universe.IsRejected || view == DataView.Verified && !universe.IsVerified || view == DataView.Unverified && universe.IsVerified && universe.Civilizations.Count == 0 && universe.Powers.Count == 0) {
                Universes.Remove(universeId);
            }
        }
    }

    private void CheckUsedMetrics()
    {
        foreach (var universe in Universes.Values) {
            foreach (var civilization in universe.Civilizations.Values) {
                foreach(var (datapointId, datapoint) in civilization.Datapoints) {
                    if (!Metrics.ContainsKey(datapoint.Metric)) {
                        Log.Warning($"Metric {datapoint.Metric} is used by {civilization.SeoName} but does not exist.");
                    }
                }
            }
        }
    }

    private void ExtractCivilizations()
    {
        foreach (var universe in Universes.Values) {
            foreach (var civilization in universe.Civilizations.Values) {
                Civilizations.Add(civilization.SeoName, civilization);
            }
        }
    }

    private void ExtractPowers()
    {
        foreach (var universe in Universes.Values) {
            foreach (var power in universe.Powers.Values) {
                Powers.Add(power.SeoName, power);
            }
        }
    }

    private void LinkCivilizationsToPowers()
    {
        foreach (var universe in Universes.Values) {
            foreach (var civilization in universe.Civilizations.Values) {
                if (!string.IsNullOrEmpty(civilization.PowerId) && universe.Powers.TryGetValue(civilization.PowerId, out var power)) {
                    civilization.Power = power;
                }
            }
        }
    }

    private void LoadMetrics(string folderPath)
    {
        Log.Info($"{folderPath}");

        var folders = StructureProvider.EnumerateFolders(folderPath);
        foreach (var path in folders) {
            string metricId = Path.GetFileName(path).Trim();
            var metric = LoadMetric(folderPath, metricId);
            metric.SeoName = metricId;
            Metrics.Add(metricId, metric);
        }
    }

    private Metric LoadMetric(string folderPath, string metricId)
    {
        Log.Info($"{folderPath}/{metricId}");

        var metric = new Metric(metricId);

        var infoPath = FindCaseInsensitiveFile(Path.Combine(folderPath, metricId, YamlInfoFileName));
        if (DataProvider.HasData(infoPath)) {
            var infoData = DataProvider.GetData(infoPath);
            metric.fromYaml(infoData);
        } else {
            Log.Warning($"Metric {metricId} does not have an info.yaml file.");
        }

        var readmePath = FindCaseInsensitiveFile(Path.Combine(folderPath, metricId, ReadmeFileName));
        if (DataProvider.HasData(readmePath)) {
            var readmeData = DataProvider.GetData(readmePath);
            metric.Readme = readmeData;
        }

        return metric;
    }

    private void LoadUniverses(string folderPath)
    {
        Log.Info($"{folderPath}");

        var folders = StructureProvider.EnumerateFolders(folderPath);
        foreach (var path in folders) {
            var universeId = Path.GetFileName(path).Trim();
            var universe = LoadUniverse(folderPath, universeId);
            universe.SeoName = universeId;
            Universes.Add(universeId, universe);
        }
    }

    private void LoadWantedUniverses(string filePath)
    {
        Log.Info($"{filePath}");

        var path = FindCaseInsensitiveFile(filePath);
        if (!DataProvider.HasData(path)) {
            Log.Warning($"{WantedFileName} not found.");
            return;
        }

        try {
            WantedUniverses = WantedUniverse.ListFromYaml(DataProvider.GetData(path));
        } catch (Exception ex) {
            Log.Error($"{WantedFileName}: {ex.Message}");
        }
    }

    private Universe LoadUniverse(string folderPath, string universeId)
    {
        Log.Info($"{folderPath}/{universeId}");
        var universe = new Universe(universeId);

        var infoPath = FindCaseInsensitiveFile(Path.Combine(folderPath, universeId, YamlInfoFileName));
        if (DataProvider.HasData(infoPath)) {
            var infoData = DataProvider.GetData(infoPath);
            universe.fromYaml(infoData);
        } else {
            Log.Warning($"Universe {universeId} does not have an info.yaml file.");
        }

        var readmePath = FindCaseInsensitiveFile(Path.Combine(folderPath, universeId, ReadmeFileName));
        if (DataProvider.HasData(readmePath)) {
            var readmeData = DataProvider.GetData(readmePath);
            universe.Readme = readmeData;
        }

        var universeFolderPath = Path.Combine(folderPath, universeId);
        var universeSubFolders = StructureProvider.EnumerateFolders(universeFolderPath);
        foreach (var universeSubPath in universeSubFolders) {
            var civilizationId = Path.GetFileName(universeSubPath).Trim();
            if (civilizationId.StartsWith("_")) {
                continue;
            }

            var civilization = LoadCivilization(universe, universeFolderPath, civilizationId);
            if (civilization != null) {
                civilization.SeoName = $"{universeId} {civilizationId}";
                universe.Civilizations.Add(civilizationId, civilization);
            }
        }

        var powerFolderPath = Path.Combine(universeFolderPath, PowersSubfolder);
        var powerSubFolders = StructureProvider.EnumerateFolders(powerFolderPath);
        foreach (var powerSubPath in powerSubFolders) {
            var powerId = Path.GetFileName(powerSubPath).Trim();
            var power = LoadPower(universe, powerFolderPath, powerId);
            if (power != null) {
                power.SeoName = $"{universeId} {powerId}";
                universe.Powers.Add(powerId, power);
            }
        }

        return universe;
    }

    private Power LoadPower(Universe universe, string folderPath, string powerId)
    {
        Log.Info($"{folderPath}/{powerId}");
        var power = new Power(powerId, universe);

        var infoPath = FindCaseInsensitiveFile(Path.Combine(folderPath, powerId, YamlInfoFileName));
        if (DataProvider.HasData(infoPath)) {
            var infoData = DataProvider.GetData(infoPath);
            power.fromYaml(infoData);
        } else {
            Log.Warning($"Power {powerId} does not have an info.yaml file.");
        }

        var readmePath = FindCaseInsensitiveFile(Path.Combine(folderPath, powerId, ReadmeFileName));
        if (DataProvider.HasData(readmePath)) {
            var readmeData = DataProvider.GetData(readmePath);
            power.Readme = readmeData;
        }

        return power;
    }

    private Civilization LoadCivilization(Universe universe, string folderPath, string civilizationId)
    {
        Log.Info($"{folderPath}/{civilizationId}");
        var civilization = new Civilization(civilizationId, universe);

        var civilizationInfoPath = FindCaseInsensitiveFile(Path.Combine(folderPath, civilizationId, YamlInfoFileName));
        if (DataProvider.HasData(civilizationInfoPath)) {
            var civilizationInfoData = DataProvider.GetData(civilizationInfoPath);
            civilization.fromYaml(civilizationInfoData);
        } else {
            Log.Warning($"Civilization {civilizationId} does not have an info.yaml file. Ignoring.");
        }

        var civilizationReadmePath = FindCaseInsensitiveFile(Path.Combine(folderPath, civilizationId, ReadmeFileName));
        if (DataProvider.HasData(civilizationReadmePath)) {
            var civilizationReadmeData = DataProvider.GetData(civilizationReadmePath);
            civilization.Readme = civilizationReadmeData;
        }

        {
            var civilizationFolderPath = Path.Combine(folderPath, civilizationId);
            var civilizationSubFolders = StructureProvider.EnumerateFolders(civilizationFolderPath);
            foreach (var civilizationSubPath in civilizationSubFolders) {
                var datapointId = Path.GetFileName(civilizationSubPath).Trim();
                if (datapointId.StartsWith("_")) {
                    continue;
                }

                var datapoint = LoadDatapoint(civilization, civilizationFolderPath, datapointId);
                if (datapoint != null) {
                    datapoint.SeoName = $"{universe.Id} {civilizationId} {datapointId}";
                    civilization.Datapoints.Add(datapointId, datapoint);
                }
            }

        }

        return civilization;
    }

    private Datapoint LoadDatapoint(Civilization civilization, string folderPath, string datapointId)
    {
        Log.Info($"{folderPath}/{datapointId}");
        var datapoint = new Datapoint(datapointId, civilization);

        var infoPath = FindCaseInsensitiveFile(Path.Combine(folderPath, datapointId, YamlInfoFileName));
        if (DataProvider.HasData(infoPath)) {
            var infoData = DataProvider.GetData(infoPath);
            datapoint.fromYaml(infoData);
        } else {
            Log.Warning($"Datapoint {datapointId} does not have an info.yaml file.");
        }

        var readmePath = FindCaseInsensitiveFile(Path.Combine(folderPath, datapointId, ReadmeFileName));
        if (DataProvider.HasData(readmePath)) {
            var readmeData = DataProvider.GetData(readmePath);
            datapoint.Readme = readmeData;
        }

        return datapoint;
    }

    public string FindCaseInsensitiveFile(string path)
    {
        string? directory = Path.GetDirectoryName(path);
        if (!string.IsNullOrEmpty(directory)) {
            string lowerFilename = Path.GetFileName(path).ToLower();

            foreach (string filePath in StructureProvider.EnumerateFiles(directory)) {
                var fileName = System.IO.Path.GetFileName(filePath);
                if (fileName.ToLower() == lowerFilename) {
                    return Path.Combine(directory, fileName);
                }
            }
        }

        return path;
    }

    public Metric? GetMetric(string id)
    {
        if (Metrics.ContainsKey(id)) {
            return Metrics[id];
        }
        return null;
    }

    public Universe? GetUniverse(string id)
    {
        if (Universes.ContainsKey(id)) {
            return Universes[id];
        }
        return null;
    }

    // First-party artwork of a universe lives in data/universes/<universe>/_artwork, served at /universes/<slug>/artwork/
    public static string Slugify(string text)
    {
        var s = System.Text.RegularExpressions.Regex.Replace(text.ToLowerInvariant(), "[^a-z0-9]+", "-").Trim('-');
        return s == "" ? "image" : s;
    }

    public string ArtworkFolder(Universe universe) => Path.Combine(FolderPath, UniversesSubfolder, universe.Id ?? "", ArtworkSubfolder);

    public static string ArtworkUrl(Universe universe) => "/universes/" + Slugify(universe.Id ?? "") + "/artwork/";

    public Universe? GetUniverseBySlug(string slug)
    {
        return Universes.Values.FirstOrDefault(u => Slugify(u.Id ?? "") == slug.ToLowerInvariant());
    }

    public Power? GetPower(string id)
    {
        if (Powers.ContainsKey(id)) {
            return Powers[id];
        }
        return null;
    }

    public Civilization? GetCivilization(string id)
    {
        if (Civilizations.ContainsKey(id)) {
            return Civilizations[id];
        }
        return null;
    }

    public List<Metric> GetMetrics()
    {
        var result = new List<Metric>();

        foreach (var metric in Metrics.Values) {
            result.Add(metric);
        }

        return result;
    }

    public List<Universe> GetUniverses()
    {
        var result = new List<Universe>();

        foreach (var universe in Universes.Values) {
            result.Add(universe);
        }

        return result;
    }

}
