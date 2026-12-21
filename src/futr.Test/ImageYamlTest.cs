using futr;

namespace futr.Test;

[TestClass]
public class ImageYamlTest
{
    private const string Today = "2030-01-02";

    private const string Universe = """
        title: Test
        created: 2026-01-01
        changed: 2026-01-01
        tags: [index]
        images:
          - src: /universes/u/artwork/a.jpg
            text: "A - illustration"
            author: X
            tags: [main]
          - src: /universes/u/artwork/b.jpg
            text: B
            prompt: "draw b"
        links:
          # keep this comment
          - link: https://example.com
            text: Example
        readme: |
          Text with images: inside
        """;

    private const string Civ = """
        title: Civ
        created: 2026-01-01
        changed: 2026-01-01
        tags: [index]
        links:
          - link: https://example.com
        """;

    private static List<ImageYaml.Block> Blocks(string text) => ImageYaml.Parse(text).Blocks;

    [TestMethod]
    [TestCategory("futr.ImageYaml")]
    public void Parse_FindsBlocksAndSrc()
    {
        var section = ImageYaml.Parse(Universe);
        Assert.AreEqual(2, section.Blocks.Count);
        Assert.AreEqual("/universes/u/artwork/a.jpg", section.Blocks[0].Src);
        Assert.AreEqual("/universes/u/artwork/b.jpg", section.Blocks[1].Src);
        Assert.AreEqual(2, section.Indent);
        Assert.AreEqual(4, section.Blocks[0].Lines.Count);
    }

    [TestMethod]
    [TestCategory("futr.ImageYaml")]
    public void Reorder_MovesMainToFirst_KeepsRest()
    {
        var blocks = Blocks(Universe);
        var result = ImageYaml.SetImages(Universe, new[] { blocks[1], blocks[0] }, Today);

        var after = Blocks(result);
        Assert.AreEqual("/universes/u/artwork/b.jpg", after[0].Src);
        StringAssert.Contains(string.Join("\n", after[0].Lines), "tags: [main]");
        Assert.IsFalse(string.Join("\n", after[1].Lines).Contains("tags:"), "main removed, empty tags line dropped");
        StringAssert.Contains(result, "changed: " + Today);
        StringAssert.Contains(result, "created: 2026-01-01");
        StringAssert.Contains(result, "  # keep this comment");
        StringAssert.Contains(result, "readme: |\n  Text with images: inside");
        StringAssert.Contains(result, "prompt: \"draw b\"");
    }

    [TestMethod]
    [TestCategory("futr.ImageYaml")]
    public void Unchanged_ReturnsSameText()
    {
        var result = ImageYaml.SetImages(Universe, Blocks(Universe), Today);
        Assert.AreEqual(Universe, result);
    }

    [TestMethod]
    [TestCategory("futr.ImageYaml")]
    public void Copy_IntoFileWithoutImages_InsertsAfterTags()
    {
        var blocks = Blocks(Universe);
        var result = ImageYaml.SetImages(Civ, new[] { blocks[1] }, Today);

        var lines = result.Split('\n');
        var tags = Array.IndexOf(lines, "tags: [index]");
        Assert.AreEqual("images:", lines[tags + 1]);
        Assert.AreEqual("  - src: /universes/u/artwork/b.jpg", lines[tags + 2]);
        StringAssert.Contains(result, "    tags: [main]");
        Assert.AreEqual(1, Blocks(result).Count);
        StringAssert.Contains(result, "changed: " + Today);
    }

    [TestMethod]
    [TestCategory("futr.ImageYaml")]
    public void RemoveAll_DropsImagesSection()
    {
        var result = ImageYaml.SetImages(Universe, new List<ImageYaml.Block>(), Today);
        Assert.IsFalse(result.Contains("images:\n"));
        Assert.AreEqual(0, Blocks(result).Count);
        StringAssert.Contains(result, "links:\n  # keep this comment");
    }

    [TestMethod]
    [TestCategory("futr.ImageYaml")]
    public void Reindent_AdaptsToTargetIndent()
    {
        var target = "title: T\nchanged: 2026-01-01\nimages:\n- src: /x.jpg\n  text: X\nlinks: []\n";
        var block = Blocks(Universe)[1];
        var result = ImageYaml.SetImages(target, new[] { Blocks(target)[0], block }, Today);
        StringAssert.Contains(result, "\n- src: /universes/u/artwork/b.jpg\n  text: B\n  prompt: \"draw b\"\nlinks: []");
        StringAssert.Contains(result, "- src: /x.jpg\n  text: X\n  tags: [main]\n");
    }

    [TestMethod]
    [TestCategory("futr.ImageYaml")]
    public void PlainEntry_BecomesMappingWhenMain()
    {
        var text = "title: T\nchanged: 2026-01-01\nimages:\n  - /plain.jpg\n  - src: /b.jpg\n";
        var blocks = Blocks(text);
        Assert.AreEqual("/plain.jpg", blocks[0].Src);
        var result = ImageYaml.SetImages(text, blocks, Today);
        StringAssert.Contains(result, "  - src: /plain.jpg\n    tags: [main]\n  - src: /b.jpg\n");
    }

    [TestMethod]
    [TestCategory("futr.ImageYaml")]
    public void OtherTags_AreKept()
    {
        var text = "title: T\nchanged: 2026-01-01\nimages:\n  - src: /a.jpg\n    tags: [main, wide]\n  - src: /b.jpg\n";
        var blocks = Blocks(text);
        var result = ImageYaml.SetImages(text, new[] { blocks[1], blocks[0] }, Today);
        StringAssert.Contains(result, "  - src: /b.jpg\n    tags: [main]\n  - src: /a.jpg\n    tags: [wide]\n");
    }

    [TestMethod]
    [TestCategory("futr.ImageYaml")]
    public void CrLf_IsPreserved()
    {
        var text = Universe.Replace("\n", "\r\n");
        var blocks = Blocks(text);
        var result = ImageYaml.SetImages(text, new[] { blocks[1], blocks[0] }, Today);
        Assert.IsFalse(result.Replace("\r\n", "").Contains('\n'));
    }

    [TestMethod]
    [TestCategory("futr.ImageYaml")]
    public void NoMain_WhenFirstIsMainFalse()
    {
        var text = "# unused\nimages:\n";
        var blocks = Blocks("images:\n  - src: /a.jpg\n    tags: [main]\n  - src: /b.jpg\n");
        var result = ImageYaml.SetImages(text, blocks, Today, firstIsMain: false);
        Assert.AreEqual("# unused\nimages:\n  - src: /a.jpg\n  - src: /b.jpg\n", result);
    }

    [TestMethod]
    [TestCategory("futr.ImageYaml")]
    public void KeepEmpty_LeavesEmptyList_AndRefillWorks()
    {
        var text = "# unused\nimages:\n  - src: /a.jpg\n";
        var empty = ImageYaml.SetImages(text, new List<ImageYaml.Block>(), Today, firstIsMain: false, keepEmpty: true);
        Assert.AreEqual("# unused\nimages: []\n", empty);
        var refilled = ImageYaml.SetImages(empty, Blocks(text), Today, firstIsMain: false, keepEmpty: true);
        Assert.AreEqual(text, refilled);
    }

    [TestMethod]
    [TestCategory("futr.ImageYaml")]
    public void ReadField_And_Quote_RoundTrip()
    {
        var value = "A \"quoted\" back\\slash";
        var blocks = Blocks("images:\n  - src: /a.jpg\n    text: " + ImageYaml.Quote(value) + "\n    link: plain value\n");
        Assert.AreEqual(value, ImageYaml.ReadField(blocks[0], "text"));
        Assert.AreEqual("plain value", ImageYaml.ReadField(blocks[0], "link"));
        Assert.AreEqual("", ImageYaml.ReadField(blocks[0], "prompt"));
    }

    [TestMethod]
    [TestCategory("futr.ImageYaml")]
    public void Description_Block_SurvivesReorderAndReindent()
    {
        var text = "title: T\ncreated: 2026-01-01\nchanged: 2026-01-01\nimages:\n"
            + "  - src: /universes/u/artwork/a.jpg\n    text: A\n    tags: [main]\n"
            + "  - src: /universes/u/artwork/b.jpg\n    text: B\n    description: |\n      First line.\n\n      - a line that starts with a dash\n      Second paragraph.\n    prompt: \"draw b\"\n"
            + "links:\n  - link: https://example.com\n";
        var blocks = Blocks(text);
        Assert.AreEqual(2, blocks.Count, "The lines of the description do not start a new image");

        var result = ImageYaml.SetImages(text, new[] { blocks[1], blocks[0] }, Today);
        StringAssert.Contains(result, "    description: |\n      First line.\n\n      - a line that starts with a dash\n      Second paragraph.\n    prompt: \"draw b\"\n    tags: [main]\n");

        var deeper = ImageYaml.Reindent(blocks[1], 4);
        StringAssert.Contains(string.Join("\n", deeper.Lines), "      description: |\n        First line.\n\n        - a line that starts with a dash");
    }
}
