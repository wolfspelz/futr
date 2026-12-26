namespace futr.Models;

public class Power : BaseModel
{
    public Universe Universe { get; set; }

    //public string Type { get; set; } = "";

    public override BaseModel? Parent => Universe;

    public Power(string id, Universe universe) : base(id)
    {
        Universe = universe;
    }

    public new JsonPath.Node fromYaml(string yaml)
    {
        var node = base.fromYaml(yaml);

        if (Editors.Count == 0) {
            Editors = Universe.Editors;
        }

        //Type = node["type"].AsString.Trim();

        return node;
    }
}
