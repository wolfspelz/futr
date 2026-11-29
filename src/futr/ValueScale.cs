namespace futr;

/// <summary>
/// An axis for a set of values of one metric: linear or logarithmic, with tick marks.
/// Used by the scale chart on the metric page and by the comparison bars.
/// </summary>
public class ValueScale
{
    public record Tick(double Value, double Position, string Label);

    public bool IsLog { get; private set; }
    public double Min { get; private set; }
    public double Max { get; private set; }
    public bool HasZeroStop { get; private set; }
    public List<Tick> Ticks { get; } = new();

    /// <summary>Share of the axis reserved for values of zero or below on a logarithmic axis.</summary>
    private const double ZeroStop = 0.06;

    public static ValueScale For(IEnumerable<double> values, Metric? metric = null)
    {
        var list = values.ToList();
        var scale = new ValueScale();
        if (list.Count == 0) {
            scale.Min = 0;
            scale.Max = 1;
            return scale;
        }

        var range = ValueFormat.ParseRange(metric?.Range);
        var min = list.Min();
        var max = list.Max();
        var positive = list.Where(v => v > 0).ToList();

        if (range != null && min >= range.Value.Min && max <= range.Value.Max) {
            scale.Min = range.Value.Min;
            scale.Max = range.Value.Max;
            scale.LinearTicks(metric);
        } else if (!ValueFormat.IsYear(metric) && positive.Count > 0 && max / positive.Min() > 100) {
            scale.IsLog = true;
            scale.HasZeroStop = min <= 0;
            scale.Min = Math.Pow(10, Math.Floor(Math.Log10(positive.Min())));
            scale.Max = Math.Pow(10, Math.Ceiling(Math.Log10(max)));
            if (scale.Max <= scale.Min) {
                scale.Max = scale.Min * 10;
            }
            scale.LogTicks(metric);
        } else {
            var step = NiceStep(max - min);
            scale.Min = ValueFormat.IsYear(metric) || min < 0 ? Math.Floor(min / step) * step : 0;
            scale.Max = Math.Ceiling(max / step) * step;
            if (scale.Max <= scale.Min) {
                scale.Max = scale.Min + step;
            }
            scale.LinearTicks(metric);
        }
        return scale;
    }

    /// <summary>Position on the axis in percent.</summary>
    public double Position(double value)
    {
        double pos;
        if (IsLog) {
            var start = HasZeroStop ? ZeroStop : 0;
            if (value <= 0) {
                return 0;
            }
            var a = Math.Log10(Min);
            var b = Math.Log10(Max);
            pos = start + (Math.Log10(value) - a) / (b - a) * (1 - start);
        } else {
            pos = (value - Min) / (Max - Min);
        }
        return Math.Round(Math.Clamp(pos, 0, 1) * 100, 2);
    }

    private void LogTicks(Metric? metric)
    {
        var a = (int)Math.Round(Math.Log10(Min));
        var b = (int)Math.Round(Math.Log10(Max));
        var step = Math.Max(1, (int)Math.Ceiling((b - a) / 8.0));
        if (HasZeroStop) {
            Ticks.Add(new Tick(0, 0, "0"));
        }
        for (var e = a; e <= b; e += step) {
            var v = Math.Pow(10, e);
            Ticks.Add(new Tick(v, Position(v), ValueFormat.Readable(v)));
        }
    }

    private void LinearTicks(Metric? metric)
    {
        // a ladder like Techlevel 1-15 shows every step
        var step = ValueFormat.IsLadder(metric) && Max - Min <= 20 ? 1 : NiceStep(Max - Min);
        var first = Math.Ceiling(Min / step) * step;
        if (first > Min) {
            Ticks.Add(new Tick(Min, 0, ValueFormat.Display(ValueFormat.Raw(Min), metric)));
            if (first - Min < step * 0.6) {
                // too close to the start of the axis, the labels would touch
                first += step;
            }
        }
        for (var v = first; v <= Max + step / 1000; v += step) {
            var rounded = Math.Round(v, 6);
            var raw = rounded.ToString("0.######", CultureInfo.InvariantCulture);
            Ticks.Add(new Tick(rounded, Position(rounded), ValueFormat.Display(raw, metric)));
        }
    }

    /// <summary>A step of 1, 2 or 5 times a power of ten that gives about five to ten ticks.</summary>
    private static double NiceStep(double span)
    {
        if (span <= 0) {
            return 1;
        }
        var raw = span / 8;
        var magnitude = Math.Pow(10, Math.Floor(Math.Log10(raw)));
        var normalized = raw / magnitude;
        var nice = normalized <= 1 ? 1 : normalized <= 2 ? 2 : normalized <= 5 ? 5 : 10;
        return nice * magnitude;
    }
}
