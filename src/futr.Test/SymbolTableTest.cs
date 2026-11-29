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
