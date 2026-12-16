using System.Text;

namespace futr;

/// <summary>
/// Turns raw datapoint values ("3.2e9", "6,967,435,000,000", "1621") into readable text
/// and positions them on scales. Raw values stay untouched in the data, this is display only.
/// </summary>
public static class ValueFormat
{
    public const string ThinSpace = " ";
    public const string Minus = "−";
    public const string NoBreakSpace = " ";
    private const string Superscripts = "⁰¹²³⁴⁵⁶⁷⁸⁹";
    private static readonly string[] Names = { "", "", "million", "billion", "trillion" };

    public static bool TryParse(string? raw, out double value)
    {
        value = 0;
        if (string.IsNullOrWhiteSpace(raw)) {
            return false;
        }
        var s = raw.Trim().Replace(",", "").Replace("_", "").Replace(" ", "").Replace(ThinSpace, "");
        return double.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out value)
            && !double.IsNaN(value) && !double.IsInfinity(value);
    }

    public static double? Parse(string? raw)
    {
        return TryParse(raw, out var v) ? v : null;
    }

    public static bool IsNumeric(Metric? metric)
    {
        return metric == null || !string.Equals(metric.Type, "text", StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>The power of ten a readable number is expressed in: 9 for "3.2 billion", 17 for "3.9 × 10¹⁷", 0 for plain numbers.</summary>
    public static int ScaleExponent(double value)
    {
        var abs = Math.Abs(value);
        if (abs < 1e6) {
            return 0;
        }
        if (abs < 1e15) {
            return (int)Math.Floor(Math.Log10(abs) / 3) * 3;
        }
        return (int)Math.Floor(Math.Log10(abs));
    }

    /// <summary>"3.2 billion", "1 621", "0.73", "3.9 × 10¹⁷".</summary>
    public static string Readable(double value)
    {
        var abs = Math.Abs(value);
        var sign = value < 0 ? Minus : "";

        if (abs < 1000) {
            return sign + abs.ToString("0.###", CultureInfo.InvariantCulture);
        }
        if (abs < 1e6) {
            return sign + Grouped(Math.Round(abs));
        }

        var exp = ScaleExponent(abs);
        var mantissa = abs / Math.Pow(10, exp);
        if (abs < 1e15) {
            // rounding may push 999.6 million up to 1000 million
            if (Math.Round(mantissa, 2) >= 1000 && exp < 12) {
                exp += 3;
                mantissa = abs / Math.Pow(10, exp);
            }
            return sign + Mantissa(mantissa) + " " + Names[exp / 3];
        }

        if (Math.Round(mantissa, 2) >= 10) {
            exp += 1;
            mantissa = abs / Math.Pow(10, exp);
        }
        var digits = Mantissa(mantissa);
        return sign + (digits == "1" ? "" : digits + " × ") + "10" + Superscript(exp);
    }

    /// <summary>Readable value of a datapoint for a given metric. Text metrics and unparseable values come back unchanged.
    /// Years (metrics with unit Year) are named in the calendar of the universe: "9991 BBY".</summary>
    public static string Display(string? raw, Metric? metric, YearCalendar? calendar = null)
    {
        raw = (raw ?? "").Trim();
        if (!IsNumeric(metric) || !TryParse(raw, out var value)) {
            return raw;
        }
        if (IsYear(metric)) {
            return YearText(value, calendar);
        }
        var text = Readable(value);
        return IsPrefixUnit(metric) ? metric!.Unit + " " + text : text;
    }

    /// <summary>Tooltip of a value. Metrics with a tooltip pattern and named levels show both:
    /// "Interstellar Empire (12)" for Domain 12, "FTL (TL 9)" for Techlevel 9. All others show the raw value.</summary>
    public static string Hover(string? raw, Metric? metric)
    {
        return LevelText(raw, metric) ?? (raw ?? "").Trim();
    }

    /// <summary>A value written in the tooltip pattern of its metric (symbols.tooltip in info.yaml).
    /// Null if the metric has no pattern or the value lies in no named level.</summary>
    public static string? LevelText(string? raw, Metric? metric)
    {
        var pattern = metric?.Symbols.Tooltip;
        var name = metric?.Symbols.Name(raw);
        if (string.IsNullOrEmpty(pattern) || name == null) {
            return null;
        }
        return pattern.Replace("{name}", name).Replace("{value}", Display(raw, metric));
    }

    /// <summary>Date of a civilization in the calendar of its universe. Plain years stay as they are, "-1.2e6" becomes "−1.2 million",
    /// "-19" becomes "19 BBY" with a calendar that names years before 0 "BBY", text like "1903 PD" is untouched.</summary>
    public static string DateText(string? date, YearCalendar? calendar = null)
    {
        date = (date ?? "").Trim();
        if (!TryParse(date, out var year) || date.Any(char.IsWhiteSpace)) {
            return date;
        }
        return YearText(year, calendar);
    }

    /// <summary>A year in a calendar: "19 BBY", "5 ABY", "2000 BCE", "1903 PD". A calendar without a label for years before 0
    /// writes them with a minus and the label of the later years: "−141 PD". Deep time reads "1.2 million BCE".</summary>
    public static string YearText(double year, YearCalendar? calendar = null)
    {
        var abs = Math.Abs(year);
        var number = abs >= 1e5 ? Readable(abs) : abs.ToString("0.###", CultureInfo.InvariantCulture);
        var before = calendar?.Before ?? "";
        var after = calendar?.After ?? "";
        if (year < 0 && before != "") {
            return number + NoBreakSpace + before;
        }
        var text = (year < 0 ? Minus : "") + number;
        return after == "" ? text : text + NoBreakSpace + after;
    }

    /// <summary>Tolerance from min and max in the scale of the value: "+0.3 / −0.4". Empty if there is nothing to say.</summary>
    public static string Tolerance(string? value, string? min, string? max)
    {
        if (!TryParse(value, out var v)) {
            return "";
        }
        var divisor = Math.Pow(10, ScaleExponent(v));
        var parts = new List<string>();
        if (TryParse(max, out var hi) && hi >= v) {
            parts.Add("+" + Diff((hi - v) / divisor));
        }
        if (TryParse(min, out var lo) && lo <= v) {
            parts.Add(Minus + Diff((v - lo) / divisor));
        }
        return string.Join(" / ", parts);
    }

    /// <summary>Position of a value between min and max in percent (0..100). Logarithmic when the span exceeds two orders of magnitude.</summary>
    public static double Position(double value, double min, double max)
    {
        if (max <= min) {
            return 50;
        }
        double pos;
        if (min > 0 && value > 0 && max / min > 100) {
            pos = (Math.Log10(value) - Math.Log10(min)) / (Math.Log10(max) - Math.Log10(min));
        } else {
            pos = (value - min) / (max - min);
        }
        return Math.Round(Math.Clamp(pos, 0, 1) * 100, 1);
    }

    /// <summary>Lower and upper end of a metric range like "1-20" or "0-3".</summary>
    public static (double Min, double Max)? ParseRange(string? range)
    {
        if (string.IsNullOrWhiteSpace(range)) {
            return null;
        }
        var s = range.Trim().Replace("–", "-");
        // the separator is the first dash that is not a sign or part of an exponent
        for (var i = 1; i < s.Length; i++) {
            if (s[i] != '-' || s[i - 1] == 'e' || s[i - 1] == 'E') {
                continue;
            }
            if (TryParse(s[..i], out var lo) && TryParse(s[(i + 1)..], out var hi) && hi > lo) {
                return (lo, hi);
            }
        }
        return null;
    }

    /// <summary>A ladder is a fixed scale of steps starting at 1, like Techlevel 1-15 or Domain 1-20.</summary>
    public static bool IsLadder(Metric? metric)
    {
        var range = ParseRange(metric?.Range);
        return range != null && range.Value.Min >= 1;
    }

    public static bool IsYear(Metric? metric)
    {
        return string.Equals(metric?.Unit, "Year", StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>Short units that are written in front of the number: "TL 9".</summary>
    public static bool IsPrefixUnit(Metric? metric)
    {
        return string.Equals(metric?.Unit, "TL", StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>Unit text to show after a value, empty when it would only repeat the metric name.</summary>
    public static string UnitSuffix(Metric? metric)
    {
        if (metric == null || string.IsNullOrEmpty(metric.Unit) || IsPrefixUnit(metric) || IsYear(metric)) {
            return "";
        }
        if (string.Equals(metric.Unit, metric.Id, StringComparison.OrdinalIgnoreCase)) {
            return "";
        }
        return metric.Unit;
    }

    public static string RangeText(Metric? metric)
    {
        var range = ParseRange(metric?.Range);
        if (range == null) {
            return metric?.Range ?? "";
        }
        return Readable(range.Value.Min) + "–" + Readable(range.Value.Max);
    }

    public static string Raw(double value)
    {
        return value.ToString("R", CultureInfo.InvariantCulture);
    }

    private static string Mantissa(double m)
    {
        var format = m >= 100 ? "0" : m >= 10 ? "0.#" : "0.##";
        return m.ToString(format, CultureInfo.InvariantCulture);
    }

    private static string Diff(double d)
    {
        if (d >= 1000) {
            return Grouped(Math.Round(d));
        }
        var format = d >= 100 ? "0" : d >= 10 ? "0.#" : d >= 0.1 ? "0.##" : "0.###";
        return d.ToString(format, CultureInfo.InvariantCulture);
    }

    private static string Grouped(double integer)
    {
        var digits = integer.ToString("0", CultureInfo.InvariantCulture);
        var sb = new StringBuilder();
        for (var i = 0; i < digits.Length; i++) {
            if (i > 0 && (digits.Length - i) % 3 == 0) {
                sb.Append(ThinSpace);
            }
            sb.Append(digits[i]);
        }
        return sb.ToString();
    }

    private static string Superscript(int n)
    {
        var sb = new StringBuilder();
        foreach (var c in n.ToString(CultureInfo.InvariantCulture)) {
            sb.Append(c == '-' ? '⁻' : Superscripts[c - '0']);
        }
        return sb.ToString();
    }
}
