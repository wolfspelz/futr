using futr.Models;
using System.Globalization;
using System.IO;
using System.Reflection;

namespace futr.Test;

/// <summary>The symbols section of the metric info.yaml files picks the drawing for a value.</summary>
[TestClass]
public class SymbolTableTest
{
    private static string MetricsFolder => Path.GetFullPath(Path.Combine(
        Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location)!, "..", "..", "..", "..", "..", "data", "metrics"));

    private static Metric Load(string id)
    {
        var metric = new Metric(id);
        metric.fromYaml(File.ReadAllText(Path.Combine(MetricsFolder, id, "info.yaml")));
        return metric;
    }

    [TestMethod]
    [TestCategory("futr.Symbols")]
    public void Levels_take_the_last_entry_the_value_reaches()
    {
        var population = Load("Population").Symbols;
        Assert.AreEqual("05", population.Typical);
        Assert.AreEqual("00", population.Find("5000"));
        Assert.AreEqual("01", population.Find("10000"));
        Assert.AreEqual("03", population.Find("8e9"));
        Assert.AreEqual("04", population.Find("1e10"));
        Assert.AreEqual("10", population.Find("1e30"));
        Assert.IsNull(population.Find("-1"));
        Assert.IsNull(population.Find(""));
    }

    [TestMethod]
    [TestCategory("futr.Symbols")]
    public void Fractions_in_the_yaml_do_not_depend_on_the_culture()
    {
        var culture = CultureInfo.CurrentCulture;
        try {
            CultureInfo.CurrentCulture = new CultureInfo("de-DE");
            var kardashev = Load("Kardashev").Symbols;
            Assert.AreEqual("00", kardashev.Find("0.1"));
            Assert.AreEqual("05", kardashev.Find("0.5"));
            Assert.AreEqual("15", kardashev.Find("1.4"));
            Assert.AreEqual("30", kardashev.Find("3"));
        } finally {
            CultureInfo.CurrentCulture = culture;
        }
    }

    [TestMethod]
    [TestCategory("futr.Symbols")]
    public void Round_and_words()
    {
        var techlevel = Load("Techlevel").Symbols;
        Assert.AreEqual("08", techlevel.Find("7.5"));
        Assert.AreEqual("15", techlevel.Find("20"));

        var government = Load("Government").Symbols;
        Assert.AreEqual("democracy", government.Find("Parliamentary Democracy"));
        Assert.AreEqual("ai", government.Find("AI Minds"));
        Assert.AreEqual("other", government.Find("Something else"));
        Assert.IsFalse(Load("Tech Summary").Symbols.Rows);
        Assert.AreEqual("summary", Load("Tech Summary").Symbols.Find("Warp drive"));
    }

    [TestMethod]
    [TestCategory("futr.Symbols")]
    public void Levels_with_a_name_give_it_to_the_tooltip()
    {
        var domain = Load("Domain");
        Assert.AreEqual("Interstellar Empire", domain.Symbols.Name("12"));
        Assert.AreEqual("Interstellar Empire", domain.Symbols.Name("12.4"));
        Assert.IsNull(domain.Symbols.Name("0"));
        Assert.IsNull(domain.Symbols.Name(""));

        // the tooltip pattern of the info.yaml puts name and number together
        Assert.AreEqual("{name} ({value})", domain.Symbols.Tooltip);
        Assert.AreEqual("Individual (1)", ValueFormat.Hover("1", domain));
        Assert.AreEqual("Absolute (20)", ValueFormat.Hover("20", Load("Reach")));
        Assert.AreEqual("FTL (TL 9)", ValueFormat.Hover("9", Load("Techlevel")));
        Assert.AreEqual("Nanotech (TL 7.5)", ValueFormat.Hover("7.5", Load("Techlevel")));
        Assert.AreEqual("0", ValueFormat.Hover("0", domain));

        // without a pattern the tooltip keeps the raw value, even if the levels have names
        var plain = Load("Domain");
        plain.Symbols.Tooltip = "";
        Assert.AreEqual("12", ValueFormat.Hover("12", plain));
        Assert.IsNull(ValueFormat.LevelText("12", plain));

        // metrics without level names keep the raw value
        Assert.IsNull(Load("Population").Symbols.Name("8e9"));
        Assert.AreEqual("8e9", ValueFormat.Hover(" 8e9 ", Load("Population")));
        Assert.AreEqual("8e9", ValueFormat.Hover("8e9", null));
    }

    [TestMethod]
    [TestCategory("futr.Symbols")]
    public void Every_level_of_a_ladder_with_names_has_one()
    {
        foreach (var id in new[] { "Domain", "Reach", "Techlevel" }) {
            var metric = Load(id);
            var range = ValueFormat.ParseRange(metric.Range)!.Value;
            Assert.AreEqual((int)range.Max, metric.Symbols.Levels.Count, id);
            Assert.IsTrue(metric.Symbols.Levels.All(l => l.Name != ""), id);
            Assert.AreEqual("{name} ({value})", metric.Symbols.Tooltip, id);
        }
    }

    [TestMethod]
    [TestCategory("futr.Symbols")]
    public void Every_symbol_of_a_table_is_a_file_in_the_metric_folder()
    {
        foreach (var folder in Directory.GetDirectories(MetricsFolder)) {
            var id = Path.GetFileName(folder);
            var table = Load(id).Symbols;
            var names = table.Levels.Select(l => l.Symbol).Concat(table.Words.Select(w => w.Symbol)).Append(table.Typical).Where(n => n != "");
            foreach (var name in names) {
                Assert.IsTrue(File.Exists(Path.Combine(folder, name + ".svg")), $"{id}/{name}.svg");
            }
        }
    }
}
