using futr.Models;

namespace futr.Test;

[TestClass]
public class ValueFormatTest
{
    private static Metric Metric(string id, string type = "number", string unit = "", string range = "")
    {
        return new Metric(id) { Type = type, Unit = unit, Range = range };
    }

    [TestMethod]
    [TestCategory("futr.Format")]
    public void TryParse_accepts_the_notations_used_in_the_data()
    {
        Assert.IsTrue(ValueFormat.TryParse("3.2e9", out var a));
        Assert.AreEqual(3.2e9, a);
        Assert.IsTrue(ValueFormat.TryParse("6,967,435,000,000", out var b));
        Assert.AreEqual(6967435000000d, b);
        Assert.IsTrue(ValueFormat.TryParse(" 1621 ", out var c));
        Assert.AreEqual(1621d, c);
        Assert.IsFalse(ValueFormat.TryParse("Constitutional Monarchy", out _));
        Assert.IsFalse(ValueFormat.TryParse("", out _));
        Assert.IsFalse(ValueFormat.TryParse(null, out _));
    }

    [TestMethod]
    [TestCategory("futr.Format")]
    public void Readable_names_large_numbers()
    {
        Assert.AreEqual("0.73", ValueFormat.Readable(0.73));
        Assert.AreEqual("150", ValueFormat.Readable(150));
        Assert.AreEqual("1" + ValueFormat.ThinSpace + "621", ValueFormat.Readable(1621));
        Assert.AreEqual("20 million", ValueFormat.Readable(2e7));
        Assert.AreEqual("3.2 billion", ValueFormat.Readable(3.2e9));
        Assert.AreEqual("6.97 trillion", ValueFormat.Readable(6967435000000d));
        Assert.AreEqual("3.9 × 10¹⁷", ValueFormat.Readable(3.9e17));
        Assert.AreEqual("10¹⁶", ValueFormat.Readable(1e16));
        Assert.AreEqual(ValueFormat.Minus + "50" + ValueFormat.ThinSpace + "000", ValueFormat.Readable(-50000));
    }

    [TestMethod]
    [TestCategory("futr.Format")]
    public void Display_respects_the_metric()
    {
        Assert.AreEqual("Constitutional Monarchy", ValueFormat.Display("Constitutional Monarchy", Metric("Government", type: "text")));
        Assert.AreEqual("1e9", ValueFormat.Display("1e9", Metric("Tech Summary", type: "text")), "text metrics are never reformatted");
        Assert.AreEqual("TL 9", ValueFormat.Display("9", Metric("Techlevel", unit: "TL", range: "1-15")));
        Assert.AreEqual("2063", ValueFormat.Display("2063", Metric("First FTL", unit: "Year")), "years are not grouped");
        Assert.AreEqual("3.2 billion", ValueFormat.Display("3.2e9", Metric("Population", unit: "People")));
        Assert.AreEqual("about a dozen", ValueFormat.Display("about a dozen", Metric("Planets", unit: "Planets")), "unparseable values stay as they are");
    }

    [TestMethod]
    [TestCategory("futr.Format")]
    public void Tolerance_is_given_in_the_scale_of_the_value()
    {
        Assert.AreEqual("+0.3 / " + ValueFormat.Minus + "0.4", ValueFormat.Tolerance("3.2e9", "2.8e9", "3.5e9"));
        Assert.AreEqual("+79 / " + ValueFormat.Minus + "121", ValueFormat.Tolerance("1621", "1500", "1700"));
        Assert.AreEqual("", ValueFormat.Tolerance("1621", "", ""));
        Assert.AreEqual("", ValueFormat.Tolerance("many", "1", "2"));
    }

    [TestMethod]
    [TestCategory("futr.Format")]
    public void Ranges_and_ladders()
    {
        Assert.AreEqual((1d, 20d), ValueFormat.ParseRange("1-20"));
        Assert.AreEqual((0d, 3d), ValueFormat.ParseRange("0-3"));
        Assert.IsNull(ValueFormat.ParseRange(""));
        Assert.IsNull(ValueFormat.ParseRange("many"));
        Assert.IsTrue(ValueFormat.IsLadder(Metric("Domain", range: "1-20")));
        Assert.IsFalse(ValueFormat.IsLadder(Metric("Kardashev", range: "0-3")));
        Assert.IsFalse(ValueFormat.IsLadder(Metric("Population")));
    }

    [TestMethod]
    [TestCategory("futr.Format")]
    public void UnitSuffix_does_not_repeat_the_metric_name()
    {
        Assert.AreEqual("People", ValueFormat.UnitSuffix(Metric("Population", unit: "People")));
        Assert.AreEqual("", ValueFormat.UnitSuffix(Metric("Planets", unit: "Planets")));
        Assert.AreEqual("", ValueFormat.UnitSuffix(Metric("Techlevel", unit: "TL")));
        Assert.AreEqual("", ValueFormat.UnitSuffix(Metric("First FTL", unit: "Year")));
    }

    [TestMethod]
    [TestCategory("futr.Format")]
    public void DateText_keeps_years_and_names_deep_time()
    {
        Assert.AreEqual("2373", ValueFormat.DateText("2373"));
        Assert.AreEqual("1903 PD", ValueFormat.DateText("1903 PD"));
        Assert.AreEqual(ValueFormat.Minus + "50000", ValueFormat.DateText("-50000"));
        Assert.AreEqual(ValueFormat.Minus + "1.2 million", ValueFormat.DateText("-1.2e6"));
        Assert.AreEqual("", ValueFormat.DateText(null));
    }

    [TestMethod]
    [TestCategory("futr.Format")]
    public void Years_are_named_in_the_calendar_of_the_universe()
    {
        var sp = ValueFormat.NoBreakSpace;
        var starWars = new YearCalendar { Before = "BBY", After = "ABY" };
        var reality = new YearCalendar { Before = "BCE", Zero = false };
        var honorverse = new YearCalendar { After = "PD" };
        var year = Metric("Founding Date", unit: "Year");

        Assert.AreEqual("19" + sp + "BBY", ValueFormat.DateText("-19", starWars));
        Assert.AreEqual("0" + sp + "ABY", ValueFormat.DateText("0", starWars));
        Assert.AreEqual("4" + sp + "ABY", ValueFormat.DateText("4", starWars));
        Assert.AreEqual("9991" + sp + "BBY", ValueFormat.Display("-9991", year, starWars));
        Assert.AreEqual("2000" + sp + "BCE", ValueFormat.DateText("-2000", reality));
        Assert.AreEqual("1.2 million" + sp + "BCE", ValueFormat.DateText("-1.2e6", reality));
        Assert.AreEqual("1850", ValueFormat.DateText("1850", reality), "no label after 0");
        Assert.AreEqual("1903" + sp + "PD", ValueFormat.DateText("1903", honorverse));
        Assert.AreEqual(ValueFormat.Minus + "141" + sp + "PD", ValueFormat.Display("-141", year, honorverse), "no label before 0");
        Assert.AreEqual(ValueFormat.Minus + "19", ValueFormat.DateText("-19", new YearCalendar()), "no calendar");
        Assert.AreEqual("25" + ValueFormat.ThinSpace + "000", ValueFormat.Display("25000", Metric("Civilization Age", unit: "Years"), starWars), "durations are not dates");
    }

    [TestMethod]
    [TestCategory("futr.Format")]
    public void Calendar_is_read_from_the_universe()
    {
        var universe = new Universe("Test");
        universe.fromYaml("title: Test\ncalendar: { before: BBY, after: ABY, zero: false }   # comment\n");
        Assert.AreEqual("BBY", universe.Calendar.Before);
        Assert.AreEqual("ABY", universe.Calendar.After);
        Assert.IsFalse(universe.Calendar.Zero);
        Assert.AreEqual("", new Universe("Plain").Calendar.Before);
    }

    [TestMethod]
    [TestCategory("futr.Format")]
    public void Position_is_logarithmic_for_wide_ranges()
    {
        Assert.AreEqual(50, ValueFormat.Position(15, 10, 20));
        Assert.AreEqual(50, ValueFormat.Position(1e6, 1e3, 1e9));
        Assert.AreEqual(0, ValueFormat.Position(1, 10, 20), "clamped");
        Assert.AreEqual(100, ValueFormat.Position(99, 10, 20), "clamped");
    }

    [TestMethod]
    [TestCategory("futr.Format")]
    public void Scale_uses_the_metric_range_and_shows_every_ladder_step()
    {
        var scale = ValueScale.For(new[] { 1d, 9d, 14d }, Metric("Techlevel", unit: "TL", range: "1-15"));

        Assert.IsFalse(scale.IsLog);
        Assert.AreEqual(1, scale.Min);
        Assert.AreEqual(15, scale.Max);
        Assert.AreEqual(15, scale.Ticks.Count);
        Assert.AreEqual("TL 1", scale.Ticks.First().Label);
        Assert.AreEqual("TL 15", scale.Ticks.Last().Label);
        Assert.AreEqual(0, scale.Position(1));
        Assert.AreEqual(100, scale.Position(15));
    }

    [TestMethod]
    [TestCategory("futr.Format")]
    public void Scale_turns_logarithmic_for_values_far_apart()
    {
        var scale = ValueScale.For(new[] { 18500d, 8.1e9, 3.9e17 }, Metric("Population", unit: "People"));

        Assert.IsTrue(scale.IsLog);
        Assert.AreEqual(1e4, scale.Min);
        Assert.AreEqual(1e18, scale.Max);
        Assert.IsTrue(scale.Position(8.1e9) > scale.Position(18500) && scale.Position(8.1e9) < scale.Position(3.9e17));
        Assert.IsTrue(scale.Ticks.All(t => t.Position >= 0 && t.Position <= 100));
    }

    [TestMethod]
    [TestCategory("futr.Format")]
    public void SplitReadme_separates_the_first_paragraph()
    {
        var (lead, more) = Ui.SplitReadme("First paragraph\nstill first.\n\nSecond paragraph.\n\n- a\n- b");
        Assert.AreEqual("First paragraph\nstill first.", lead);
        Assert.AreEqual("Second paragraph.\n\n- a\n- b", more);

        (lead, more) = Ui.SplitReadme("# Heading\n\nText below.\n\nMore.");
        Assert.AreEqual("# Heading\n\nText below.", lead, "a heading takes the paragraph after it along");
        Assert.AreEqual("More.", more);

        (lead, more) = Ui.SplitReadme("Only one.");
        Assert.AreEqual("Only one.", lead);
        Assert.AreEqual("", more);

        Assert.AreEqual(("", ""), Ui.SplitReadme(null));
    }

    [TestMethod]
    [TestCategory("futr.Format")]
    public void Intro_takes_the_summary_or_the_start_of_the_readme()
    {
        var item = new BaseModel("x") { Readme = "One.\r\n\r\nTwo.\n# Heading\n\nText." };
        Assert.AreEqual(("One.\n\nTwo.", "# Heading\n\nText."), Ui.Intro(item), "up to the first heading");

        item.Summary = "Short *one*.\n\nMore.";
        Assert.AreEqual(("Short *one*.\n\nMore.", "One.\n\nTwo.\n# Heading\n\nText."), Ui.Intro(item), "the readme stays complete");
        Assert.AreEqual("Short one. More.", Ui.MetaDescription(item));

        var paragraph = string.Join(" ", Enumerable.Repeat("word", 60));
        item = new BaseModel("x") { Readme = paragraph + "\n\n" + paragraph };
        Assert.AreEqual((paragraph, paragraph), Ui.Intro(item), "only what fits beside the image");

        item = new BaseModel("x") { Readme = "# Heading\n\nText." };
        Assert.AreEqual(("", "# Heading\n\nText."), Ui.Intro(item));
        Assert.AreEqual(("", ""), Ui.Intro(new BaseModel("x")));
    }

    [TestMethod]
    [TestCategory("futr.Format")]
    public void ConfidenceInfo_covers_every_level()
    {
        foreach (var level in Enum.GetValues<Datapoint.ConfidenceLevel>()) {
            var info = Ui.ConfidenceInfo(level);
            Assert.IsFalse(string.IsNullOrEmpty(info.Label), level.ToString());
            Assert.IsFalse(string.IsNullOrEmpty(info.Css), level.ToString());
            Assert.IsTrue(info.Meter >= 0 && info.Meter <= 6, level.ToString());
        }
        Assert.IsTrue(Ui.ConfidenceInfo(Datapoint.ConfidenceLevel.Canon).Meter > Ui.ConfidenceInfo(Datapoint.ConfidenceLevel.WildGuess).Meter);
    }

    [TestMethod]
    [TestCategory("futr.Models")]
    public void Confidence_semiCanon_is_parsed()
    {
        var universe = new Universe("u");
        var civilization = new Civilization("c", universe);
        var datapoint = new Datapoint("Population", civilization);
        datapoint.fromYaml("value: 30e12\nconfidence: semiCanon\n");

        Assert.AreEqual(Datapoint.ConfidenceLevel.SemiCanon, datapoint.Confidence);
    }

    [TestMethod]
    [TestCategory("futr.Models")]
    public void References_accept_src_as_link()
    {
        var universe = new Universe("u");
        universe.fromYaml("title: U\nreferences:\n    - src: https://example.org/a\n      text: A\n    - link: https://example.org/b\n      text: B\n");

        Assert.AreEqual(2, universe.References.Count);
        Assert.AreEqual("https://example.org/a", universe.References[0].Link);
        Assert.AreEqual("https://example.org/b", universe.References[1].Link);
    }
}
