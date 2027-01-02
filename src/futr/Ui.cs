using System.Text.RegularExpressions;

namespace futr;

/// <summary>Small display helpers shared by the pages.</summary>
public static class Ui
{
    public const string GitHubRepo = "https://github.com/wolfspelz/futr";
    public const string GitHubData = GitHubRepo + "/tree/main/data";
    public const string Discord = "https://discordapp.com/channels/1136704642986811423/1153448297915220058";
    public const string DefaultTile = "/images/universe-default-tile.jpg";
    public const string IndexTag = "index";
    public const string NewTag = "new";

    /// <summary>Featured: these universes are shown on the start page.</summary>
    public const string FeaturedTag = "featured";

    /// <summary>The real world is the control sample and gets its own colour in charts.</summary>
    public const string RealityUniverse = "Reality";

    public record Confidence(string Label, string Css, int Meter);

    public static Confidence ConfidenceInfo(Datapoint.ConfidenceLevel level)
    {
        return level switch {
            Datapoint.ConfidenceLevel.Canon => new Confidence("Canon", "canon", 6),
            Datapoint.ConfidenceLevel.SemiCanon => new Confidence("Semi-canon", "semicanon", 5),
            Datapoint.ConfidenceLevel.Calculated => new Confidence("Calculated", "calculated", 4),
            Datapoint.ConfidenceLevel.InformedGuess => new Confidence("Informed guess", "informedguess", 3),
            Datapoint.ConfidenceLevel.CalculatedGuess => new Confidence("Calculated guess", "calculatedguess", 2),
            Datapoint.ConfidenceLevel.WildGuess => new Confidence("Wild guess", "wildguess", 1),
            _ => new Confidence("Unknown", "unknown", 0),
        };
    }

    public static string Date(DateTime date)
    {
        return date == DateTime.MinValue ? "—" : date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
    }

    public static string Plural(int count, string singular, string? plural = null)
    {
        return count + " " + (count == 1 ? singular : plural ?? singular + "s");
    }

    /// <summary>Tooltip with the full credit of an image, as required by the image rights rules.</summary>
    public static string ImageTitle(ImageModel? image)
    {
        if (image == null) {
            return "";
        }
        var lines = new List<string> { image.Text, "" };
        if (!string.IsNullOrEmpty(image.Description)) {
            lines.Add(image.Description);
            lines.Add("");
        }
        if (image.Link != "") {
            lines.Add("Source: " + image.Link);
        }
        lines.Add(ImageCredits(image));
        return string.Join("\n", lines).Trim();
    }

    /// <summary>Author, license, legal note and permission of an image, one per line.</summary>
    public static string ImageCredits(ImageModel? image)
    {
        if (image == null) {
            return "";
        }
        var lines = new List<string>();
        void Add(string label, string value)
        {
            if (!string.IsNullOrEmpty(value)) {
                lines.Add(label + ": " + value);
            }
        }
        Add("Author", image.Author);
        Add("License", image.License);
        Add("Legal", image.Legal);
        Add("Permission", image.Permission);
        return string.Join("\n", lines);
    }

    /// <summary>"en.wikipedia.org" for a link, empty for local or broken links.</summary>
    public static string Host(string? url)
    {
        if (Uri.TryCreate(url, UriKind.Absolute, out var uri) && uri.Host != "") {
            return uri.Host.StartsWith("www.") ? uri.Host[4..] : uri.Host;
        }
        return "";
    }

    /// <summary>
    /// Splits a readme into the part that is always visible and the part that folds away.
    /// The lead is the first paragraph (a heading takes the paragraph after it along).
    /// </summary>
    public static (string Lead, string More) SplitReadme(string? markdown)
    {
        var text = (markdown ?? "").Replace("\r\n", "\n").Trim();
        if (text == "") {
            return ("", "");
        }
        var blocks = Regex.Split(text, @"\n\s*\n");
        var take = blocks[0].TrimStart().StartsWith("#") && blocks.Length > 1 ? 2 : 1;
        var lead = string.Join("\n\n", blocks.Take(take));
        var rest = string.Join("\n\n", blocks.Skip(take));
        return (lead, rest.Trim());
    }

    /// <summary>Words that fit beside the main image, see .claude/rules/content.md, Short Description.</summary>
    public const int IntroWords = 90;

    /// <summary>
    /// The short description for the top of the page and the full one for further down.
    /// Without a summary the readme is split: the paragraphs before its first heading go to the top,
    /// as many as fit beside the main image, at least one. The rest stays below, nothing is shown twice.
    /// </summary>
    public static (string Summary, string Description) Intro(BaseModel item)
    {
        var text = (item.Readme ?? "").Replace("\r\n", "\n").Trim();
        if (item.Summary != "") {
            return (item.Summary, text);
        }
        var heading = Regex.Match(text, @"^#", RegexOptions.Multiline);
        var head = heading.Success ? text[..heading.Index] : text;
        var end = 0;
        var words = 0;
        foreach (Match block in Regex.Matches(head, @"\S.*?(?=\n\s*\n|\s*\z)", RegexOptions.Singleline)) {
            words += Regex.Matches(block.Value, @"\S+").Count;
            if (end > 0 && words > IntroWords) {
                break;
            }
            end = block.Index + block.Length;
        }
        return (text[..end], text[end..].Trim());
    }

    /// <summary>Short description for search engines and link previews.</summary>
    public static string MetaDescription(BaseModel item)
    {
        var (summary, description) = Intro(item);
        return MarkdownHelper.ToPlainText(summary != "" ? summary : SplitReadme(description).Lead);
    }

    public static string PlainText(string? markdown)
    {
        return (markdown ?? "").Replace("\r", " ").Replace("\n", " ").Trim();
    }

    public static string UniverseUrl(Universe universe) => "/Universe/" + Uri.EscapeDataString(universe.SeoName);
    public static string CivilizationUrl(Civilization civilization) => "/Civilization/" + Uri.EscapeDataString(civilization.SeoName);
    public static string PowerUrl(Power power) => "/Power/" + Uri.EscapeDataString(power.SeoName);
    public static string MetricUrl(string metricId) => "/Metric/" + Uri.EscapeDataString(metricId);

    private static string DataPath(params string?[] segments)
    {
        return GitHubData + "/" + string.Join("/", segments.Select(s => Uri.EscapeDataString(s ?? "")));
    }

    public static string DataUrl(Universe universe) => DataPath("universes", universe.Id);
    public static string DataUrl(Civilization civilization) => DataPath("universes", civilization.Universe.Id, civilization.Id);
    public static string DataUrl(Power power) => DataPath("universes", power.Universe.Id, "_powers", power.Id);
    public static string DataUrl(Metric metric) => DataPath("metrics", metric.Id);

    /// <summary>Entries that are not verified are marked where both kinds stand side by side: in the view All.
    /// In the view Unverified the note at the top of the page says it for all of them.</summary>
    public static bool ShowUnverified(BaseModel item) => FutrApp.CurrentView == DataView.All && !item.IsVerified;

    /// <summary>CSS class for elements that only get a mark, no menu.</summary>
    public static string? UnverifiedCss(BaseModel item) => ShowUnverified(item) ? "unv" : null;

    /// <summary>Universes that are meant to be listed, alphabetically.</summary>
    public static List<Universe> ListedUniverses(FutrData data)
    {
        return data.Universes.Values.Where(u => u.Tags.Contains(IndexTag)).OrderBy(u => u.Title).ToList();
    }

    public static List<Civilization> ListedCivilizations(FutrData data)
    {
        return ListedUniverses(data).SelectMany(u => u.Civilizations.Values.OrderBy(c => c.Year).ThenBy(c => c.Title)).ToList();
    }

    public static List<Metric> ListedMetrics(FutrData data)
    {
        return data.Metrics.Values.Where(m => m.Tags.Contains(IndexTag)).OrderBy(m => m.Order).ThenBy(m => m.Title).ToList();
    }

    /// <summary>GitHub lists the commits of a folder under /commits/ instead of /tree/.</summary>
    public static string HistoryUrl(string dataUrl)
    {
        return dataUrl.Replace(GitHubRepo + "/tree/", GitHubRepo + "/commits/");
    }
}
