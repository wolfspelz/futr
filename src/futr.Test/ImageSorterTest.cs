using System.IO;
using System.Reflection;

namespace futr.Test;

/// <summary>The Image Sorter reads and writes the own images of a universe in data/universes/{universe}/_artwork.</summary>
[TestClass]
public class ImageSorterTest
{
    private const string Today = "2030-01-02";

    private static string DataPath => Path.GetFullPath(
        Path.Combine(Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location)!,
        "..", "..", "..", "..", "..", "data"));

    private string _temp = "";

    [TestCleanup]
    public void Cleanup()
    {
        if (_temp != "" && Directory.Exists(_temp)) {
            Directory.Delete(_temp, recursive: true);
        }
    }

    // A data folder with one universe "Test": no images in its info.yaml, one civilization, and the given artwork files
    private FutrData TempData(params string[] artworkFiles)
    {
        _temp = Path.Combine(Path.GetTempPath(), "futr-image-sorter-" + Guid.NewGuid().ToString("N"));
        var universe = Path.Combine(_temp, "universes", "Test");
        Directory.CreateDirectory(Path.Combine(_temp, "metrics"));
        Directory.CreateDirectory(Path.Combine(universe, "Civ"));
        File.WriteAllText(Path.Combine(universe, "info.yaml"), "title: Test\ntags: [index]\n");
        File.WriteAllText(Path.Combine(universe, "Civ", "info.yaml"), "title: Civ\ntags: [index]\n");
        Directory.CreateDirectory(Path.Combine(universe, "_artwork"));
        foreach (var file in artworkFiles) {
            File.WriteAllBytes(Path.Combine(universe, "_artwork", file), new byte[] { 1, 2, 3 });
        }
        var data = new FutrData();
        data.Load(_temp);
        return data;
    }

    [TestMethod]
    [TestCategory("futr.ImageSorter")]
    public void Unused_area_shows_the_entries_of_unused_yaml_of_the_real_data()
    {
        var data = new FutrData();
        data.Load(DataPath);
        var universe = data.GetUniverse("Honorverse")!;

        var unused = new ImageSorter(data, universe).GetUnusedArea();

        // Only listed if unused.yaml was read and the artwork file exists
        var image = unused.Images.FirstOrDefault(i => i.Src == "/universes/honorverse/artwork/hammerhead-shot.jpg");
        Assert.IsNotNull(image, string.Join(", ", unused.Images.Select(i => i.Src)));
        Assert.AreEqual("Hammerhead warship firing a beam", image.Text);
    }

    [TestMethod]
    [TestCategory("futr.ImageSorter")]
    public void Artwork_files_that_no_area_uses_appear_in_the_unused_area()
    {
        var data = TempData("first-ship.jpg", "second-ship.png", "notes.txt");
        var universe = data.GetUniverse("Test")!;

        Assert.AreEqual(1, universe.Civilizations.Count, "the artwork folder is no civilization");
        var unused = new ImageSorter(data, universe).GetUnusedArea();

        CollectionAssert.AreEqual(
            new[] { "/universes/test/artwork/first-ship.jpg", "/universes/test/artwork/second-ship.png" },
            unused.Images.Select(i => i.Src).ToArray());
        Assert.AreEqual("First ship", unused.Images[0].Text);
    }

    [TestMethod]
    [TestCategory("futr.ImageSorter")]
    public void Save_moves_an_artwork_file_into_an_area_and_back_to_unused_yaml_in_the_artwork_folder()
    {
        var data = TempData("ship.jpg");
        var universe = data.GetUniverse("Test")!;
        var src = "/universes/test/artwork/ship.jpg";
        var unusedFile = Path.Combine(_temp, "universes", "Test", "_artwork", ImageSorter.UnusedFileName);

        var sorter = new ImageSorter(data, universe);
        var result = sorter.Save(sorter.Version(), new() { ["civ:Civ"] = new() { src }, [ImageSorter.UnusedKey] = new() }, Today);
        Assert.AreEqual("", result.Error);
        StringAssert.Contains(File.ReadAllText(Path.Combine(_temp, "universes", "Test", "Civ", "info.yaml")), "- src: " + src);
        Assert.AreEqual(0, sorter.GetUnusedArea().Images.Count);

        result = sorter.Save(sorter.Version(), new() { ["civ:Civ"] = new(), [ImageSorter.UnusedKey] = new() { src } }, Today);
        Assert.AreEqual("", result.Error);
        Assert.IsTrue(File.Exists(unusedFile), unusedFile);
        StringAssert.Contains(File.ReadAllText(unusedFile), "- src: " + src);
        CollectionAssert.AreEqual(new[] { src }, sorter.GetUnusedArea().Images.Select(i => i.Src).ToArray());
    }

    [TestMethod]
    [TestCategory("futr.ImageSorter")]
    public void Delete_removes_the_file_and_the_metadata_of_an_unused_image()
    {
        var data = TempData("ship.jpg", "other.jpg");
        var universe = data.GetUniverse("Test")!;
        var src = "/universes/test/artwork/ship.jpg";
        var artwork = Path.Combine(_temp, "universes", "Test", "_artwork");
        var unusedFile = Path.Combine(artwork, ImageSorter.UnusedFileName);

        // A save writes both artwork files to unused.yaml
        var sorter = new ImageSorter(data, universe);
        Assert.AreEqual("", sorter.Save(sorter.Version(), new() { [ImageSorter.UnusedKey] = new() }, Today).Error);
        StringAssert.Contains(File.ReadAllText(unusedFile), "- src: " + src);

        var result = sorter.Delete(sorter.Version(), src, Today);

        Assert.AreEqual("", result.Error);
        Assert.IsFalse(File.Exists(Path.Combine(artwork, "ship.jpg")));
        Assert.IsTrue(File.Exists(Path.Combine(artwork, "other.jpg")));
        Assert.IsFalse(File.ReadAllText(unusedFile).Contains(src));
        StringAssert.Contains(File.ReadAllText(unusedFile), "/universes/test/artwork/other.jpg");
        Assert.AreEqual(1, result.Deleted.Count);
        Assert.AreEqual(sorter.Version(), result.Version);
        CollectionAssert.AreEqual(new[] { "/universes/test/artwork/other.jpg" }, sorter.GetUnusedArea().Images.Select(i => i.Src).ToArray());
    }

    [TestMethod]
    [TestCategory("futr.ImageSorter")]
    public void Delete_refuses_images_that_are_still_used()
    {
        var data = TempData("ship.jpg", "readme-ship.jpg");
        var universe = data.GetUniverse("Test")!;
        var src = "/universes/test/artwork/ship.jpg";
        var readmeSrc = "/universes/test/artwork/readme-ship.jpg";
        var artwork = Path.Combine(_temp, "universes", "Test", "_artwork");
        File.WriteAllText(Path.Combine(_temp, "universes", "Test", "Civ", "readme.md"), $"![Ship]({readmeSrc})\n");

        var sorter = new ImageSorter(data, universe);
        Assert.AreEqual("", sorter.Save(sorter.Version(), new() { ["civ:Civ"] = new() { src } }, Today).Error);

        // Used by an area
        Assert.AreNotEqual("", sorter.Delete(sorter.Version(), src, Today).Error);
        // Mentioned in a readme only
        Assert.AreNotEqual("", sorter.Delete(sorter.Version(), readmeSrc, Today).Error);
        // Not an image of the universe, path leaving the artwork folder
        Assert.AreNotEqual("", sorter.Delete(sorter.Version(), "/universes/test/artwork/../info.yaml", Today).Error);
        // Stale version
        Assert.IsTrue(sorter.Delete("stale", readmeSrc, Today).Conflict);

        Assert.IsTrue(File.Exists(Path.Combine(artwork, "ship.jpg")));
        Assert.IsTrue(File.Exists(Path.Combine(artwork, "readme-ship.jpg")));
        Assert.IsTrue(File.Exists(Path.Combine(_temp, "universes", "Test", "info.yaml")));
    }
}
