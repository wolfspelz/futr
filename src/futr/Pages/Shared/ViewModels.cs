namespace futr.Pages.Shared;

/// <summary>One step of the breadcrumb. The last step has no link.</summary>
public record Crumb(string Text, string? Href = null);

/// <summary>An image with its figure number.</summary>
public record FigureModel(ImageModel Image, int Number, bool Main = false);

/// <summary>A heading with a list of links or references.</summary>
public record LinkListModel(string Heading, IEnumerable<(string Text, string Link)> Items);

/// <summary>The zone with the full description of an entry and its links.</summary>
public record DescriptionModel(BaseModel Item, string Text, char ZoneNo)
{
    public bool HasContent => Text != "" || Item.Links.Count > 0 || Item.References.Count > 0;
}

/// <summary>Grid of universe tiles with filter and sort.</summary>
/// <summary>Toolbar: filter and sort buttons above the tiles.</summary>
public record TilesModel(IEnumerable<Universe> Universes, string Id = "tiles", bool Toolbar = true);

/// <summary>One datapoint card on the civilization page.</summary>
public record DatapointModel(Datapoint Datapoint, Metric? Metric, int Number, YearCalendar? Calendar = null);

/// <summary>Mark and editorial menu of one entry (universe, power, civilization, datapoint). Compact: a "?" instead of the word, for table cells.</summary>
public record EditorialModel(BaseModel Item, bool Compact = false)
{
    public string Title => Item is Datapoint d ? d.Civilization.Title + " · " + d.Metric : Item.Title ?? "";
}

/// <summary>Table of civilizations with one column per metric.</summary>
public class CivTableModel
{
    public IEnumerable<Civilization> Civilizations { get; set; } = Array.Empty<Civilization>();
    public string[] Metrics { get; set; } = Array.Empty<string>();
    public bool ShowUniverse { get; set; }
    public bool ShowPower { get; set; }
    public bool ShowLatestToggle { get; set; }
    public string Id { get; set; } = "civrows";
    public string Noun { get; set; } = "civilization";
}

/// <summary>The title block at the foot of every page.</summary>
public class TitleBlockModel
{
    public string Title { get; set; } = "";
    public DateTime Created { get; set; } = DateTime.MinValue;
    public DateTime Changed { get; set; } = DateTime.MinValue;
    public string DataUrl { get; set; } = Ui.GitHubData;

    /// <summary>The commits that touched the data folder of this page.</summary>
    public string HistoryUrl => Ui.HistoryUrl(DataUrl);

    public static TitleBlockModel For(BaseModel model, string dataUrl, string? title = null)
    {
        return new TitleBlockModel {
            Title = title ?? model.Title ?? "",
            Created = model.Created,
            Changed = model.Changed,
            DataUrl = dataUrl,
        };
    }

    /// <summary>For pages that list many items: the first entry and the latest change.</summary>
    public static TitleBlockModel For(string title, IEnumerable<BaseModel> models, string dataUrl)
    {
        var list = models.ToList();
        var created = list.Select(m => m.Created).Where(d => d != DateTime.MinValue).ToList();
        var changed = list.Select(m => m.Changed).Where(d => d != DateTime.MinValue).ToList();
        return new TitleBlockModel {
            Title = title,
            Created = created.Count > 0 ? created.Min() : DateTime.MinValue,
            Changed = changed.Count > 0 ? changed.Max() : DateTime.MinValue,
            DataUrl = dataUrl,
        };
    }
}
