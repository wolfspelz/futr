namespace futr.Models;

/// <summary>
/// How the years of a universe are labelled, from the calendar section of the universe info.yaml.
/// Dates stay signed numbers in the data, the calendar only names them:
/// before: label of negative years ("BBY", "BCE"), after: label of year 0 and later ("ABY", "PD"),
/// zero: whether a year 0 exists (BBY/ABY yes, BCE/CE no). Without labels years show as plain numbers.
/// </summary>
public class YearCalendar
{
    public string Before { get; set; } = "";
    public string After { get; set; } = "";
    public bool Zero { get; set; } = true;

    public static YearCalendar FromYaml(JsonPath.Node node)
    {
        var calendar = new YearCalendar();
        if (!node.IsDictionary) {
            return calendar;
        }
        calendar.Before = node["before"].AsString.Trim();
        calendar.After = node["after"].AsString.Trim();
        calendar.Zero = !node["zero"].AsString.Trim().Equals("false", StringComparison.OrdinalIgnoreCase);
        return calendar;
    }
}
