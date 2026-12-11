using JsonPath;

namespace futr.Models;

// An entry of data/universes/wanted.yaml: a universe we want, with or without data yet
public class WantedUniverse
{
    public string Name { get; set; } = "";
    public string UniverseId { get; set; } = "";
    public string Link { get; set; } = "";
    public bool Show { get; set; } = false; // chip on the home page

    public static List<WantedUniverse> ListFromYaml(string yaml)
    {
        var node = Node.FromYaml(yaml, new YamlDeserializer.Options { LowerCaseDictKeys = true });
        return node["universes"].AsList
            .Where(n => n.IsDictionary)
            .Select(n => new WantedUniverse {
                Name = n["name"].AsString.Trim(),
                UniverseId = n["universe"].AsString.Trim(),
                Link = n["link"].AsString.Trim(),
                Show = n["show"].AsString.Trim().Equals("true", StringComparison.OrdinalIgnoreCase),
            })
            .Where(w => w.Name != "")
            .ToList();
    }
}
