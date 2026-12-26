using System.Text;
using System.Text.RegularExpressions;
using futr.Models;

namespace futr;

/// <summary>
/// The editorial decisions on entries that are researched but not verified yet: approve, reject, restore (localhost only).
/// Works on the info.yaml text, so only the lines verifiedBy, rejectedBy and rejectedReason change.
/// A decision is not a change of the content, changed stays as it is.
/// </summary>
public class Review
{
    public const string VerifiedByKey = "verifiedBy";
    public const string RejectedByKey = "rejectedBy";
    public const string RejectedReasonKey = "rejectedReason";

    // The review lines stand in this order. A new line goes behind the last one of those before it.
    private static readonly string[] KeyOrder = { "editors", "researchedBy", VerifiedByKey, RejectedByKey, RejectedReasonKey };

    // GitHub user names: letters, digits and single hyphens, at most 39 characters
    private static readonly Regex NameRx = new(@"^[A-Za-z0-9](?:-?[A-Za-z0-9]){0,38}$");

    private static readonly object SaveLock = new();

    private readonly FutrData _data;

    /// <param name="data">A state of the data with all entries (FutrApp.Full).</param>
    public Review(FutrData data)
    {
        _data = data;
    }

    public record Result(string Error = "")
    {
        public bool Ok => Error == "";
    }

    /// <summary>Review writes to /data, so it only answers on localhost, like the Image Sorter.</summary>
    public static bool IsAllowed(HttpContext? context) => context != null && ImageSorter.IsAllowed(context);

    public static bool IsValidName(string? name) => name != null && NameRx.IsMatch(name);

    /// <summary>Names an entry for the requests of the editorial menu: kind and the folder names down to it.</summary>
    public static string Key(BaseModel model)
    {
        return model switch {
            Datapoint d => $"d|{d.Civilization.Universe.Id}|{d.Civilization.Id}|{d.Id}",
            Civilization c => $"c|{c.Universe.Id}|{c.Id}",
            Power p => $"p|{p.Universe.Id}|{p.Id}",
            Universe u => $"u|{u.Id}",
            _ => "",
        };
    }

    public static string KindName(BaseModel model)
    {
        return model switch {
            Datapoint => "Datenpunkt",
            Civilization => "Zivilisation",
            Power => "Power",
            Universe => "Universum",
            _ => "",
        };
    }

    public BaseModel? Find(string? key)
    {
        var parts = (key ?? "").Split('|');
        var universe = parts.Length > 1 ? _data.GetUniverse(parts[1]) : null;
        if (universe == null) {
            return null;
        }
        switch (parts[0]) {
            case "u" when parts.Length == 2:
                return universe;
            case "p" when parts.Length == 3:
                return universe.Powers.GetValueOrDefault(parts[2]);
            case "c" when parts.Length == 3:
                return universe.Civilizations.GetValueOrDefault(parts[2]);
            case "d" when parts.Length == 4:
                return universe.Civilizations.GetValueOrDefault(parts[2])?.Datapoints.GetValueOrDefault(parts[3]);
        }
        return null;
    }

    /// <summary>The info.yaml of an entry. The folder names come from the loaded data, not from the request.</summary>
    public string InfoFile(BaseModel model)
    {
        var universes = Path.Combine(_data.FolderPath, _data.UniversesSubfolder);
        var folder = model switch {
            Datapoint d => Path.Combine(universes, d.Civilization.Universe.Id ?? "", d.Civilization.Id ?? "", d.Id ?? ""),
            Civilization c => Path.Combine(universes, c.Universe.Id ?? "", c.Id ?? ""),
            Power p => Path.Combine(universes, p.Universe.Id ?? "", _data.PowersSubfolder, p.Id ?? ""),
            _ => Path.Combine(universes, model.Id ?? ""),
        };
        return _data.FindCaseInsensitiveFile(Path.Combine(folder, _data.YamlInfoFileName));
    }

    /// <summary>The entry is verified: verifiedBy: name.</summary>
    public Result Approve(string? key, string? name)
    {
        return Change(key, name, (model, text) => model.VerifiedBy != "" ? null
            : SetKey(SetKey(SetKey(text, RejectedByKey, null), RejectedReasonKey, null), VerifiedByKey, name));
    }

    /// <summary>The entry is turned down: rejectedBy: name and the reason, if one is given. The file stays.</summary>
    public Result Reject(string? key, string? name, string? reason)
    {
        reason = Regex.Replace(reason ?? "", @"\s+", " ").Trim();
        return Change(key, name, (model, text) => model.VerifiedBy != "" ? null
            : SetKey(SetKey(text, RejectedByKey, name), RejectedReasonKey, reason == "" ? null : ImageYaml.Quote(reason)));
    }

    /// <summary>A rejected entry waits for a decision again.</summary>
    public Result Restore(string? key)
    {
        return Change(key, null, (model, text) => SetKey(SetKey(text, RejectedByKey, null), RejectedReasonKey, null));
    }

    private Result Change(string? key, string? name, Func<BaseModel, string, string?> change)
    {
        if (name != null && !IsValidName(name)) {
            return new Result("Der Name fehlt oder ist kein GitHub-Name.");
        }
        var model = Find(key);
        if (model == null) {
            return new Result("Den Eintrag gibt es nicht.");
        }
        lock (SaveLock) {
            var file = InfoFile(model);
            if (!File.Exists(file)) {
                return new Result("Der Eintrag hat keine info.yaml.");
            }
            var bytes = File.ReadAllBytes(file);
            var bom = bytes.Length >= 3 && bytes[0] == 0xEF && bytes[1] == 0xBB && bytes[2] == 0xBF;
            var text = new UTF8Encoding(false).GetString(bytes, bom ? 3 : 0, bytes.Length - (bom ? 3 : 0));
            var changed = change(model, text);
            if (changed == null) {
                return new Result("Der Eintrag ist schon verifiziert.");
            }
            if (changed != text) {
                File.WriteAllText(file, changed, new UTF8Encoding(bom));
            }
        }
        return new Result();
    }

    /// <summary>Sets a top level key of a YAML text to a value, or removes it (value null). The rest of the text stays as it is.</summary>
    public static string SetKey(string text, string key, string? value)
    {
        var lines = ImageYaml.SplitLines(text, out var newline);
        var (start, end) = FindKey(lines, key);
        if (start >= 0) {
            lines.RemoveRange(start, end - start);
            if (value != null) {
                lines.Insert(start, key + ": " + value);
            }
        } else if (value != null) {
            var at = -1;
            foreach (var before in KeyOrder.TakeWhile(k => k != key)) {
                var (_, anchorEnd) = FindKey(lines, before);
                if (anchorEnd >= 0) {
                    at = anchorEnd;
                }
            }
            if (at < 0) {
                // at the end, before the empty lines that close the file
                at = lines.Count;
                while (at > 0 && lines[at - 1].Trim() == "") {
                    at--;
                }
                if (at == lines.Count) {
                    lines.Add("");
                }
            }
            lines.Insert(at, key + ": " + value);
        }
        return string.Join(newline, lines);
    }

    // The lines of a top level key: its own line and the indented lines and list items that belong to it
    private static (int Start, int End) FindKey(List<string> lines, string key)
    {
        var rx = new Regex("^" + Regex.Escape(key) + @"\s*:", RegexOptions.IgnoreCase);
        for (var i = 0; i < lines.Count; i++) {
            if (!rx.IsMatch(lines[i])) {
                continue;
            }
            var end = i + 1;
            while (end < lines.Count && (lines[end].StartsWith(' ') || lines[end].StartsWith('\t') || lines[end].StartsWith('-'))) {
                end++;
            }
            return (i, end);
        }
        return (-1, -1);
    }
}
