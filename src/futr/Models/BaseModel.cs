using System.Security.Cryptography.Xml;

namespace futr.Models;

public class BaseModel
{
    public const string TagSeparator = ",";

    public string? Id { get; set; }
    public string? Title { get; set; }
    public DateTime Created { get; set; } = DateTime.MinValue;
    public DateTime Changed { get; set; } = DateTime.MinValue;
    public List<string> Tags = new();
    public double Order { get; set; } = 0.0;
    public ImageModel? Tile { get; set; }
    /// <summary>The short description beside the main image. The readme is the full one, further down the page.</summary>
    public string Summary { get; set; } = "";
    public string Readme { get; set; } = "";
    public List<string> Icons = new();
    public List<ImageModel> Images = new();
    public List<LinkModel> Links = new();
    public List<ReferenceModel> References = new();
    public List<string> Editors = new();
    /// <summary>Who checked the entry. Only entries with it are published, see DataView.</summary>
    public string VerifiedBy { get; set; } = "";
    /// <summary>Who researched the entry, a human or an agent with model and version.</summary>
    public string ResearchedBy { get; set; } = "";
    /// <summary>Who turned the entry down. Rejected entries are in no view, only on the Incoming page.</summary>
    public string RejectedBy { get; set; } = "";
    public string RejectedReason { get; set; } = "";
    public string Error { get; set; } = "";
    public string SeoName { get; set; } = "";

    protected JsonPath.Node? node { get; set; }

    /// <summary>The entry this one hangs under: the civilization of a datapoint, the universe of a civilization or power.</summary>
    public virtual BaseModel? Parent => null;

    /// <summary>Rejected itself or below something rejected.</summary>
    public bool IsRejected => RejectedBy != "" || (Parent?.IsRejected ?? false);

    /// <summary>Verified itself and everything above it. A datapoint of an unverified civilization is not verified.</summary>
    public bool IsVerified => !IsRejected && VerifiedBy != "" && (Parent?.IsVerified ?? true);

    /// <summary>The entry itself still waits for a decision, whatever the entries above it say.</summary>
    public bool IsOpen => VerifiedBy == "" && RejectedBy == "";

    // A name or a list of names
    private static string Names(JsonPath.Node node)
    {
        return node.IsList ? string.Join(", ", node.AsList.Select(n => n.AsString.Trim()).Where(s => s != "")) : node.AsString.Trim();
    }

    public BaseModel(string id)
    {
        Id = id;
        Title = id;
    }

    // Data files use both "link" and "src" for the address of a link or reference
    private static string LinkOrSrc(JsonPath.Node node)
    {
        var link = node["link"].AsString;
        return link != "" ? link : node["src"].AsString;
    }

    public JsonPath.Node fromYaml(string yaml)
    {
        var node = Node.FromYaml(yaml, new YamlDeserializer.Options { LowerCaseDictKeys = true });

        var title = node["title"].AsString.Trim();
        if (title != "") {
            Title = title;
        }

        Tags = node["tags"].AsList.Select(n => n.AsString.Trim()).ToList();

        var created = node["created"].AsString.Trim();
        if (created != "" && DateTime.TryParse(created, out var createdDate)) {
            Created = createdDate;
        }

        var changed = node["changed"].AsString.Trim();
        if (changed != "" && DateTime.TryParse(changed, out var changedDate)) {
            Changed = changedDate;
        }

        var order = node["order"].AsString.Trim();
        if (order != "") {
            Order = node["order"].AsFloat;
        }

        Summary = node["summary"].AsString.Trim();
        Readme = node["readme"].AsString;
        Icons = node["icons"].AsList.Select(n => n.AsString).ToList();
        Editors = node["editors"].AsList.Select(n => n.AsString).ToList();
        VerifiedBy = Names(node["verifiedby"]);
        ResearchedBy = Names(node["researchedby"]);
        RejectedBy = Names(node["rejectedby"]);
        RejectedReason = node["rejectedreason"].AsString.Trim();

        {
            var imageList = node["images"].AsList;
            foreach (var imageNode in imageList) {
                var image = new ImageModel();
                if (imageNode.IsDictionary) {
                    image.Src = imageNode["src"].AsString;
                    image.Text = imageNode["text"].AsString;
                    image.Description = imageNode["description"].AsString.Trim();
                    image.Link = imageNode["link"].AsString;
                    image.Author = imageNode["author"].AsString;
                    image.License = imageNode["license"].AsString;
                    image.Legal = imageNode["legal"].AsString;
                    image.Permission = imageNode["permission"].AsString;
                    image.Prompt = imageNode["prompt"].AsString;
                    image.Tags = imageNode["tags"].AsList.Select(n => n.AsString).ToList();
                } else {
                    image.Src = imageNode.AsString;
                }
                if (image.Link == "") {
                    image.Link = image.Src;
                }
                Images.Add(image);
                if (image.Tags.Contains("main")) {
                    Tile = image;
                }
            }
            if (Tile == null && Images.Count > 0) {
                Tile = Images[0];
            }
        }

        {
            var linkList = node["links"].AsList;
            foreach (var imageNode in linkList) {
                var link = new LinkModel();
                if (imageNode.IsDictionary) {
                    link.Link = LinkOrSrc(imageNode);
                    link.Text = imageNode["text"].AsString;
                } else {
                    link.Link = imageNode.AsString;
                    link.Text = link.Link;
                }
                Links.Add(link);
            }
        }

        {
            var referenceList = node["references"].AsList;
            foreach (var referenceNode in referenceList) {
                var reference = new ReferenceModel();
                if (referenceNode.IsDictionary) {
                    reference.Link = LinkOrSrc(referenceNode);
                    reference.Text = referenceNode["text"].AsString;
                } else {
                    reference.Link = referenceNode.AsString;
                    reference.Text = reference.Link;
                }
                References.Add(reference);
            }
        }

        return node;
    }
}
