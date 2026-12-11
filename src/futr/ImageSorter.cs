using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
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
    public const string UnusedKey = "unused";

    // All own images of a universe live in data/artwork/<slug>. Their metadata is either in the info.yaml of an area
    // (universe, power, civilization) or, for images no area uses, in data/artwork/<slug>/unused.yaml. The site does not read it.
    public const string UnusedFileName = "unused.yaml";

    // Same values as tools/imagegen/imagegen.py
    private const string ArtworkAuthor = "Heiner Wolf (generated with ChatGPT)";
    private const string ArtworkLicense = "CC BY-SA 4.0";
    private const string ArtworkLegal = "https://creativecommons.org/licenses/by-sa/4.0/";
    private static readonly string[] ImageExtensions = { ".jpg", ".jpeg", ".png", ".webp", ".gif" };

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

    // First-party artwork of a universe lives in data/artwork/<slug of the universe id>, served at /artwork/<slug>/
    public static string Slugify(string text)
    {
        var s = Regex.Replace(text.ToLowerInvariant(), "[^a-z0-9]+", "-").Trim('-');
        return s == "" ? "image" : s;
    }
    private string ArtworkFolder => Path.Combine(_data.FolderPath, "artwork", Slugify(_universe.Id ?? ""));
    private string ArtworkUrl => "/artwork/" + Slugify(_universe.Id ?? "") + "/";
    private string UnusedFile => Path.Combine(ArtworkFolder, UnusedFileName);
    private bool IsOwnArtwork(string src) => src.StartsWith(ArtworkUrl, StringComparison.OrdinalIgnoreCase);
    private bool ArtworkExists(string src) => System.IO.File.Exists(Path.Combine(ArtworkFolder, src[ArtworkUrl.Length..]));

    private string UnusedHeader =>
        $"# Unused images of the universe {_universe.Id}: in no info.yaml of the universe, its powers or civilizations.\n" +
        "# Kept by the Image Sorter and tools/imagegen/imagegen.py. The site does not read this file.\n" +
        "images:\n";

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

    private static string ReadFile(string file) => System.IO.File.Exists(file) ? System.IO.File.ReadAllText(file) : "";

    /// <summary>The Unbenutzt area: images that no area uses, so they can be dragged back into one.</summary>
    public Area GetUnusedArea()
    {
        var sections = GetAreas().ToDictionary(a => a.Key, a => ImageYaml.Parse(ReadFile(a.File)));
        var blocks = UnusedBlocks(sections, ImageYaml.Parse(ReadFile(UnusedFile)), UsedElsewhere());
        return new Area {
            Key = UnusedKey, Kind = "Unbenutzt", Title = "Bilder, die kein Bereich verwendet", Entity = _universe, File = UnusedFile,
            Images = blocks.Select(b => new ImageModel { Src = b.Src, Text = ImageYaml.ReadField(b, "text") }).ToList(),
        };
    }

    // Images of the other universes
    private HashSet<string> UsedElsewhere()
    {
        var used = new HashSet<string>();
        foreach (var universe in _data.GetUniverses().Where(u => u != _universe)) {
            var entities = new List<BaseModel> { universe }.Concat(universe.Powers.Values).Concat(universe.Civilizations.Values);
            used.UnionWith(entities.SelectMany(e => e.Images).Select(i => i.Src));
        }
        return used;
    }

    // Entries of unused.yaml that nothing uses, then artwork files of the universe that are neither used nor in unused.yaml
    private List<ImageYaml.Block> UnusedBlocks(Dictionary<string, ImageYaml.Section> sections, ImageYaml.Section saved, HashSet<string> usedElsewhere)
    {
        var used = sections.Values.SelectMany(s => s.Blocks).Select(b => b.Src).Concat(usedElsewhere).ToHashSet();
        var result = saved.Blocks
            .Where(b => b.Src != "" && !used.Contains(b.Src) && (!IsOwnArtwork(b.Src) || ArtworkExists(b.Src)))
            .GroupBy(b => b.Src).Select(g => g.First())
            .ToList();
        var known = saved.Blocks.Select(b => b.Src).Concat(used).ToHashSet();
        return result.Concat(MissingArtwork(known)).ToList();
    }

    // Blocks for the artwork files of the universe that are not in the given set
    private List<ImageYaml.Block> MissingArtwork(HashSet<string> known)
    {
        var result = new List<ImageYaml.Block>();
        if (!Directory.Exists(ArtworkFolder)) {
            return result;
        }
        var files = Directory.GetFiles(ArtworkFolder)
            .Where(f => ImageExtensions.Contains(Path.GetExtension(f).ToLowerInvariant()))
            .OrderBy(f => f, StringComparer.OrdinalIgnoreCase);
        Dictionary<string, string>? prompts = null;
        foreach (var file in files) {
            var src = ArtworkUrl + Path.GetFileName(file);
            if (!known.Contains(src)) {
                prompts ??= LoggedPrompts();
                result.Add(ArtworkBlock(src, prompts.GetValueOrDefault(src, "")));
            }
        }
        return result;
    }

    // An image block for an artwork file without one: caption from the file name, prompt from the image generation log
    private static ImageYaml.Block ArtworkBlock(string src, string prompt)
    {
        var name = Path.GetFileNameWithoutExtension(src).Replace('-', ' ').Replace('_', ' ');
        var text = (name.Length > 0 ? char.ToUpperInvariant(name[0]) + name[1..] : src) + " - illustration";
        var lines = new List<string> {
            "  - src: " + src,
            "    text: " + ImageYaml.Quote(text),
            "    link: " + src,
            "    author: " + ArtworkAuthor,
            "    license: " + ArtworkLicense,
            "    legal: " + ImageYaml.Quote(ArtworkLegal),
        };
        if (prompt != "") {
            lines.Add("    prompt: " + ImageYaml.Quote(prompt));
        }
        return new ImageYaml.Block { Src = src, Indent = 2, Lines = lines };
    }

    // new_src -> prompt from data/image-generation.log, the last entry wins
    private Dictionary<string, string> LoggedPrompts()
    {
        var result = new Dictionary<string, string>();
        var log = Path.Combine(_data.FolderPath, "image-generation.log");
        if (!System.IO.File.Exists(log)) {
            return result;
        }
        foreach (var line in System.IO.File.ReadLines(log)) {
            try {
                using var doc = JsonDocument.Parse(line);
                var root = doc.RootElement;
                if (root.TryGetProperty("new_src", out var src) && src.ValueKind == JsonValueKind.String
                    && root.TryGetProperty("prompt", out var prompt) && prompt.ValueKind == JsonValueKind.String
                    && prompt.GetString() is { Length: > 0 } p) {
                    result[src.GetString() ?? ""] = p;
                }
            } catch (JsonException) {
            }
        }
        return result;
    }

    /// <summary>Fingerprint of all info.yaml files of the universe entities, to detect edits made since the page was loaded.</summary>
    public string Version()
    {
        using var sha = SHA256.Create();
        var sb = new StringBuilder();
        foreach (var area in GetAreas()) {
            sb.Append(area.Key).Append('\n');
            sb.Append(ReadFile(area.File)).Append('\n');
        }
        sb.Append(UnusedKey).Append('\n').Append(ReadFile(UnusedFile)).Append('\n');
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
                var text = ReadFile(area.File);
                texts[area.Key] = text;
                sections[area.Key] = ImageYaml.Parse(text);
                foreach (var block in sections[area.Key].Blocks) {
                    if (block.Src != "" && !pool.ContainsKey(block.Src)) {
                        pool[block.Src] = block;
                    }
                }
            }
            var before = sections.Values.SelectMany(s => s.Blocks).Select(b => b.Src).Where(s => s != "").ToHashSet();
            var unusedText = ReadFile(UnusedFile);
            var unusedSection = ImageYaml.Parse(unusedText);
            var usedElsewhere = UsedElsewhere();
            var unusedBefore = UnusedBlocks(sections, unusedSection, usedElsewhere);
            foreach (var block in unusedSection.Blocks.Concat(unusedBefore)) {
                if (block.Src != "") {
                    pool.TryAdd(block.Src, block);
                }
            }

            foreach (var (key, srcs) in target) {
                if (!areas.ContainsKey(key) && key != UnusedKey) {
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
                if (key == UnusedKey) {
                    continue;
                }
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
                result.Changed.Add(RepoPath(file));
            }

            // unused.yaml: images that left all areas take their latest metadata there, artwork files without metadata
            // get an entry, images an area uses again leave it. The order of the Unbenutzt area does not matter.
            var after = sections.Values.SelectMany(s => s.Blocks).Select(b => b.Src).ToHashSet();
            result.Orphaned = before.Where(s => !after.Contains(s)).ToList();
            var unusedList = unusedSection.Blocks.Where(b => b.Src != "").GroupBy(b => b.Src).Select(g => g.First()).ToList();
            void Upsert(ImageYaml.Block block, bool replace)
            {
                var i = unusedList.FindIndex(b => b.Src == block.Src);
                if (i < 0) {
                    unusedList.Add(block);
                } else if (replace) {
                    unusedList[i] = block;
                }
            }
            foreach (var src in result.Orphaned) {
                Upsert(pool[src], replace: true);
            }
            foreach (var block in unusedBefore) {
                Upsert(block, replace: false);
            }
            unusedList.RemoveAll(b => after.Contains(b.Src) || usedElsewhere.Contains(b.Src));
            unusedList = unusedList.OrderBy(b => b.Src, StringComparer.OrdinalIgnoreCase).ToList();

            // An empty list stays as "images: []"; the file is only created when there is something to keep
            var newUnused = unusedText == "" && unusedList.Count == 0
                ? ""
                : ImageYaml.SetImages(unusedText != "" ? unusedText : UnusedHeader, unusedList, today, firstIsMain: false, keepEmpty: true);
            if (newUnused != unusedText) {
                Directory.CreateDirectory(ArtworkFolder);
                System.IO.File.WriteAllText(UnusedFile, newUnused, new UTF8Encoding(false));
                result.Changed.Add(RepoPath(UnusedFile));
            }
            return result;
        }
    }

    private string RepoPath(string file) => Path.GetRelativePath(Path.GetFullPath(Path.Combine(_data.FolderPath, "..")), Path.GetFullPath(file)).Replace('\\', '/');

    private static bool HasBom(string file)
    {
        using var stream = System.IO.File.OpenRead(file);
        var buffer = new byte[3];
        return stream.Read(buffer, 0, 3) == 3 && buffer[0] == 0xEF && buffer[1] == 0xBB && buffer[2] == 0xBF;
    }
}
