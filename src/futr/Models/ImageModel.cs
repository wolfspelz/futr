namespace futr.Models;

public class ImageModel
{
    public string Src { get; internal set; } = "";
    public string Text { get; internal set; } = "";
    /// <summary>What the picture shows, more than the caption. May have several lines and paragraphs.</summary>
    public string Description { get; internal set; } = "";
    public string Link { get; internal set; } = "";
    public string Author { get; internal set; } = "";
    public string License { get; internal set; } = "";
    public string Legal { get; internal set; } = "";
    public string Permission { get; internal set; } = "";
    public string Prompt { get; internal set; } = "";
    public List<string> Tags { get; internal set; } = new();
}
