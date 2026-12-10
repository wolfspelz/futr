using System.Security.Cryptography;
using System.Text;
using futr.Models;

namespace futr;

/// <summary>
/// Moves, copies and reorders images between the universe, its powers and its civilizations (dev only).
/// Works on the info.yaml text through ImageYaml, so only the images: sections change.
/// </summary>
public class ImageSorter
{
    public const string UniverseKey = "universe";
    public const string PowerPrefix = "power:";
    public const string CivPrefix = "civ:";

    private static readonly object SaveLock = new();

    /// <summary>The sorter writes to /data, so it only answers on localhost: host name and client address must both be local.</summary>
    public static bool IsAllowed(HttpContext context)
    {
        var host = context.Request.Host.Host.ToLowerInvariant();
        var localHost = host == "localhost" || host == "127.0.0.1" || host == "[::1]" || host == "::1";
        var remote = context.Connection.RemoteIpAddress;
        var localClient = remote == null || System.Net.IPAddress.IsLoopback(remote);
        return localHost && localClient;
    }

    public class Area
    {
        public string Key = "";
        public string Kind = "";            // Universe, Power, Civilization
        public string Title = "";
        public BaseModel Entity = null!;
        public string File = "";
        public List<ImageModel> Images = new();
    }

    public class SaveResult
    {
        public string Error = "";
        public bool Conflict;
        public List<string> Changed = new();
        public List<string> Orphaned = new();
    }

    private readonly FutrData _data;
    private readonly Universe _universe;

    public ImageSorter(FutrData data, Universe universe)
    {
        _data = data;
        _universe = universe;
    }

    private string UniverseFolder => Path.Combine(_data.FolderPath, _data.UniversesSubfolder, _universe.Id ?? "");

    private string InfoFile(params string[] segments)
    {
        return _data.FindCaseInsensitiveFile(Path.Combine(new[] { UniverseFolder }.Concat(segments).Append(_data.YamlInfoFileName).ToArray()));
    }

    public List<Power> Powers => _universe.Powers.Values.OrderBy(x => x.Order).ThenBy(x => x.Title).ToList();
    public List<Civilization> Civilizations => _universe.Civilizations.Values.OrderBy(x => x.Year).ThenBy(x => x.Title).ToList();

    public List<Area> GetAreas()
    {
        var areas = new List<Area> {
            MakeArea(UniverseKey, "Universe", _universe, InfoFile())
        };
        foreach (var power in Powers) {
            areas.Add(MakeArea(PowerPrefix + power.Id, "Power", power, InfoFile(_data.PowersSubfolder, power.Id ?? "")));
        }
        foreach (var civ in Civilizations) {
            areas.Add(MakeArea(CivPrefix + civ.Id, "Civilization", civ, InfoFile(civ.Id ?? "")));
        }
        return areas;
    }

    private static Area MakeArea(string key, string kind, BaseModel entity, string file)
    {
        // The sorter shows the main image first, as the site does
        var images = new List<ImageModel>();
        if (entity.Tile != null) {
            images.Add(entity.Tile);
        }
        foreach (var image in entity.Images) {
            if (!images.Any(i => i.Src == image.Src)) {
                images.Add(image);
            }
        }
        return new Area { Key = key, Kind = kind, Title = entity.Title ?? entity.Id ?? "", Entity = entity, File = file, Images = images };
    }

    /// <summary>Fingerprint of all info.yaml files of the universe entities, to detect edits made since the page was loaded.</summary>
    public string Version()
    {
        using var sha = SHA256.Create();
        var sb = new StringBuilder();
        foreach (var area in GetAreas()) {
            sb.Append(area.Key).Append('\n');
            sb.Append(System.IO.File.Exists(area.File) ? System.IO.File.ReadAllText(area.File) : "").Append('\n');
        }
        return Convert.ToHexString(sha.ComputeHash(Encoding.UTF8.GetBytes(sb.ToString())));
    }

    /// <summary>Sets the image lists of the given areas. Areas not mentioned stay as they are.</summary>
    public SaveResult Save(string version, Dictionary<string, List<string>> target, string today)
    {
        lock (SaveLock) {
            var result = new SaveResult();
            if (version != Version()) {
                result.Conflict = true;
                result.Error = "Die Daten wurden seit dem Laden geändert. Bitte Seite neu laden.";
                return result;
            }

            var areas = GetAreas().ToDictionary(a => a.Key);
            var texts = new Dictionary<string, string>();
            var sections = new Dictionary<string, ImageYaml.Section>();
            var pool = new Dictionary<string, ImageYaml.Block>();
            foreach (var area in areas.Values) {
                var text = System.IO.File.Exists(area.File) ? System.IO.File.ReadAllText(area.File) : "";
                texts[area.Key] = text;
                sections[area.Key] = ImageYaml.Parse(text);
                foreach (var block in sections[area.Key].Blocks) {
                    if (block.Src != "" && !pool.ContainsKey(block.Src)) {
                        pool[block.Src] = block;
                    }
                }
            }
            var before = sections.Values.SelectMany(s => s.Blocks).Select(b => b.Src).Where(s => s != "").ToHashSet();

            foreach (var (key, srcs) in target) {
                if (!areas.ContainsKey(key)) {
                    result.Error = $"Unbekannter Bereich: {key}";
                    return result;
                }
                foreach (var src in srcs) {
                    if (!pool.ContainsKey(src)) {
                        result.Error = $"Bild gehört nicht zu diesem Universe: {src}";
                        return result;
                    }
                }
            }

            var newTexts = new Dictionary<string, string>();
            foreach (var (key, srcs) in target) {
                var own = sections[key].Blocks;
                var blocks = srcs.Distinct()
                    .Select(src => own.FirstOrDefault(b => b.Src == src) ?? pool[src])
                    .ToList();
                var newText = ImageYaml.SetImages(texts[key], blocks, today);
                if (newText != texts[key]) {
                    newTexts[key] = newText;
                    sections[key] = ImageYaml.Parse(newText);
                }
            }

            foreach (var (key, text) in newTexts) {
                var file = areas[key].File;
                var bom = System.IO.File.Exists(file) && HasBom(file);
                System.IO.File.WriteAllText(file, text, new UTF8Encoding(bom));
                result.Changed.Add(Path.GetRelativePath(Path.GetFullPath(Path.Combine(_data.FolderPath, "..")), Path.GetFullPath(file)).Replace('\\', '/'));
            }

            var after = sections.Values.SelectMany(s => s.Blocks).Select(b => b.Src).ToHashSet();
            result.Orphaned = before.Where(s => !after.Contains(s)).ToList();
            return result;
        }
    }

    private static bool HasBom(string file)
    {
        using var stream = System.IO.File.OpenRead(file);
        var buffer = new byte[3];
        return stream.Read(buffer, 0, 3) == 3 && buffer[0] == 0xEF && buffer[1] == 0xBB && buffer[2] == 0xBF;
    }
}
