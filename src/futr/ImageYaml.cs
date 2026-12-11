using System.Text.RegularExpressions;

namespace futr;

/// <summary>
/// Text-level editing of the images: list of an info.yaml file.
/// Everything outside the images: section stays byte for byte, so comments, quoting and order survive.
/// </summary>
public static class ImageYaml
{
    public const string MainTag = "main";
    public const int DefaultIndent = 2;

    public class Block
    {
        public string Src = "";
        public int Indent;                      // column of the leading "-"
        public List<string> Lines = new();      // without newline characters

        public Block Clone() => new() { Src = Src, Indent = Indent, Lines = new List<string>(Lines) };
    }

    public class Section
    {
        public int Start = -1;                  // line index of "images:", -1 if the file has none
        public int End = -1;                    // line index after the last body line
        public int Indent = DefaultIndent;      // column of the item "-"
        public List<string> Prefix = new();     // comment lines before the first item
        public List<Block> Blocks = new();
    }

    private static readonly Regex HeaderRx = new(@"^images:\s*(\[\s*\])?\s*(#.*)?$");
    private static readonly Regex SrcRx = new(@"^\s*(-\s+)?src:\s*(.*)$");
    private static readonly Regex TagsRx = new(@"^(\s*(?:-\s+)?)tags:\s*\[(.*)\]\s*$");

    public static List<string> SplitLines(string text, out string newline)
    {
        newline = text.Contains("\r\n") ? "\r\n" : "\n";
        return text.Replace("\r\n", "\n").Split('\n').ToList();
    }

    public static Section Parse(List<string> lines)
    {
        var section = new Section();
        for (var i = 0; i < lines.Count; i++) {
            if (HeaderRx.IsMatch(lines[i])) {
                section.Start = i;
                break;
            }
        }
        if (section.Start < 0) {
            return section;
        }

        var last = section.Start;
        if (!HeaderRx.Match(lines[section.Start]).Groups[1].Success) {
            for (var j = section.Start + 1; j < lines.Count; j++) {
                var line = lines[j];
                if (line.Trim() == "") {
                    continue;
                }
                if (line.StartsWith(' ') || line.StartsWith('\t') || line.StartsWith('-')) {
                    last = j;
                    continue;
                }
                break;
            }
        }
        section.End = last + 1;

        var itemIndent = -1;
        Block? current = null;
        for (var j = section.Start + 1; j < section.End; j++) {
            var line = lines[j];
            var trimmed = line.TrimStart();
            var indent = line.Length - trimmed.Length;
            if (itemIndent < 0 && trimmed.StartsWith('-')) {
                itemIndent = indent;
            }
            if (itemIndent >= 0 && indent == itemIndent && trimmed.StartsWith('-')) {
                current = new Block { Indent = itemIndent };
                section.Blocks.Add(current);
            }
            if (current == null) {
                section.Prefix.Add(line);
            } else {
                current.Lines.Add(line);
            }
        }
        if (itemIndent >= 0) {
            section.Indent = itemIndent;
        }
        foreach (var block in section.Blocks) {
            while (block.Lines.Count > 1 && block.Lines[^1].Trim() == "") {
                block.Lines.RemoveAt(block.Lines.Count - 1);
            }
            block.Src = ReadSrc(block);
        }
        return section;
    }

    public static Section Parse(string text) => Parse(SplitLines(text, out _));

    public static string ReadSrc(Block block)
    {
        foreach (var line in block.Lines) {
            var m = SrcRx.Match(line);
            if (m.Success) {
                return Unquote(m.Groups[2].Value);
            }
        }
        if (IsPlain(block)) {
            return Unquote(block.Lines[0].TrimStart().Substring(1));
        }
        return "";
    }

    // A plain list entry: "- /path/image.jpg" instead of a mapping with src:
    private static bool IsPlain(Block block)
    {
        if (block.Lines.Count != 1) {
            return false;
        }
        var rest = block.Lines[0].TrimStart().Substring(1).Trim();
        return rest != "" && !Regex.IsMatch(rest, @"^[A-Za-z_][\w-]*:(\s|$)");
    }

    /// <summary>Value of a scalar key of the block, e.g. text, or "" if missing.</summary>
    public static string ReadField(Block block, string key)
    {
        var rx = new Regex(@"^\s*(-\s+)?" + Regex.Escape(key) + @":\s*(.*)$");
        foreach (var line in block.Lines) {
            var m = rx.Match(line);
            if (m.Success) {
                var value = Unquote(m.Groups[2].Value);
                return m.Groups[2].Value.TrimStart().StartsWith('"') ? value.Replace("\\\"", "\"").Replace("\\\\", "\\") : value;
            }
        }
        return "";
    }

    /// <summary>Double quoted YAML scalar on one line.</summary>
    public static string Quote(string value)
    {
        var v = string.Join(" ", value.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));
        return "\"" + v.Replace("\\", "\\\\").Replace("\"", "\\\"") + "\"";
    }

    private static string Unquote(string value)
    {
        var v = value.Trim();
        if (v.Length >= 2 && ((v[0] == '"' && v[^1] == '"') || (v[0] == '\'' && v[^1] == '\''))) {
            v = v.Substring(1, v.Length - 2);
        }
        return v;
    }

    private static int KeyIndent(Block block)
    {
        var first = block.Lines[0];
        var dash = first.IndexOf('-');
        var after = first.Substring(dash + 1);
        var rest = after.TrimStart();
        if (rest != "") {
            return dash + 1 + (after.Length - rest.Length);
        }
        if (block.Lines.Count > 1) {
            var next = block.Lines[1];
            return next.Length - next.TrimStart().Length;
        }
        return dash + 2;
    }

    public static Block Reindent(Block block, int indent)
    {
        var delta = indent - block.Indent;
        var result = block.Clone();
        result.Indent = indent;
        if (delta == 0) {
            return result;
        }
        for (var i = 0; i < result.Lines.Count; i++) {
            var line = result.Lines[i];
            if (line.Trim() == "") {
                continue;
            }
            if (delta > 0) {
                result.Lines[i] = new string(' ', delta) + line;
            } else {
                var lead = line.Length - line.TrimStart(' ').Length;
                result.Lines[i] = line.Substring(Math.Min(lead, -delta));
            }
        }
        return result;
    }

    public static Block SetMain(Block block, bool main)
    {
        var result = block.Clone();
        if (main && IsPlain(result)) {
            var line = result.Lines[0];
            var dash = line.IndexOf('-');
            result.Lines[0] = line.Substring(0, dash) + "- src: " + line.Substring(dash + 1).Trim();
        }

        var tagLine = -1;
        Match? m = null;
        for (var i = 0; i < result.Lines.Count; i++) {
            var mm = TagsRx.Match(result.Lines[i]);
            if (mm.Success) {
                tagLine = i;
                m = mm;
                break;
            }
        }

        var tags = m == null ? new List<string>() : m.Groups[2].Value.Split(',').Select(t => Unquote(t)).Where(t => t != "").ToList();
        var hasMain = tags.Contains(MainTag);
        if (main == hasMain) {
            return result;
        }

        if (main) {
            tags.Insert(0, MainTag);
        } else {
            tags.RemoveAll(t => t == MainTag);
        }

        if (tagLine < 0) {
            result.Lines.Add(new string(' ', KeyIndent(result)) + "tags: [" + MainTag + "]");
        } else if (tags.Count == 0 && !m!.Groups[1].Value.Contains('-')) {
            result.Lines.RemoveAt(tagLine);
        } else {
            result.Lines[tagLine] = m!.Groups[1].Value + "tags: [" + string.Join(", ", tags) + "]";
        }
        return result;
    }

    /// <summary>
    /// Replaces the images: list with the given blocks. The first block becomes the main image,
    /// unless firstIsMain is false, then no block is main. An empty list removes the section,
    /// unless keepEmpty is true, then it becomes "images: []".
    /// Returns the text unchanged if nothing differs, otherwise with the changed date set to today.
    /// </summary>
    public static string SetImages(string text, IList<Block> blocks, string today, bool firstIsMain = true, bool keepEmpty = false)
    {
        var lines = SplitLines(text, out var newline);
        var section = Parse(lines);

        var body = new List<string>();
        for (var i = 0; i < blocks.Count; i++) {
            var block = SetMain(Reindent(blocks[i], section.Indent), firstIsMain && i == 0);
            body.AddRange(block.Lines);
        }

        var result = new List<string>(lines);
        if (section.Start >= 0) {
            result.RemoveRange(section.Start, section.End - section.Start);
            if (blocks.Count > 0) {
                var header = HeaderRx.Match(lines[section.Start]).Groups[1].Success ? "images:" : lines[section.Start];
                result.InsertRange(section.Start, new[] { header }.Concat(section.Prefix).Concat(body));
            } else if (keepEmpty) {
                result.Insert(section.Start, "images: []");
            }
        } else if (blocks.Count > 0) {
            result.InsertRange(InsertPosition(lines), new[] { "images:" }.Concat(body));
        }

        var newText = string.Join(newline, result);
        if (newText == text) {
            return text;
        }
        return string.Join(newline, BumpChanged(result, today));
    }

    private static int InsertPosition(List<string> lines)
    {
        var after = -1;
        foreach (var key in new[] { "title:", "created:", "changed:", "order:", "date:", "power:", "tags:" }) {
            var i = lines.FindIndex(l => l.StartsWith(key));
            if (i > after) {
                after = i;
            }
        }
        return after + 1;
    }

    public static List<string> BumpChanged(List<string> lines, string today)
    {
        var result = new List<string>(lines);
        var i = result.FindIndex(l => l.StartsWith("changed:"));
        if (i >= 0) {
            result[i] = "changed: " + today;
            return result;
        }
        var c = result.FindIndex(l => l.StartsWith("created:"));
        if (c >= 0) {
            result.Insert(c + 1, "changed: " + today);
        }
        return result;
    }
}
