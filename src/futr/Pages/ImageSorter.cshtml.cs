using Microsoft.AspNetCore.Mvc;

namespace futr.Pages;

/// <summary>
/// Image Sorter: move, copy and reorder images within one universe by drag and drop.
/// Only on localhost, because saving writes the info.yaml files in /data.
/// </summary>
public class ImageSorterModel : FutrPageModel
{
    public string Id { get; private set; } = "";
    public Models.Universe? Item { get; private set; }
    public List<Models.Universe> List { get; private set; } = new();
    public ImageSorter? Sorter { get; private set; }
    public List<ImageSorter.Area> Areas { get; private set; } = new();
    public ImageSorter.Area? Unused { get; private set; }
    public string Version { get; private set; } = "";
    public bool ExpandAll { get; private set; }

    public ImageSorterModel(FutrApp app) : base(app, nameof(ImageSorterModel)) { }

    public IActionResult OnGet(string? id)
    {
        if (!ImageSorter.IsAllowed(HttpContext)) {
            return NotFound();
        }

        if (string.IsNullOrEmpty(id)) {
            List = App.Data.GetUniverses().OrderBy(u => u.Title).ToList();
            return Page();
        }

        var universe = App.Data.GetUniverse(id);
        if (universe == null) {
            return NotFound();
        }
        Id = id;
        Item = universe;
        Sorter = new ImageSorter(App.Data, universe);
        Areas = Sorter.GetAreas();
        Unused = Sorter.GetUnusedArea();
        Version = Sorter.Version();
        ExpandAll = universe.Powers.Count <= 1 && universe.Civilizations.Count <= 1;
        return Page();
    }

    public class SaveRequest
    {
        public string Version { get; set; } = "";
        public Dictionary<string, List<string>> Areas { get; set; } = new();
    }

    public IActionResult OnPostSave(string? id, [FromBody] SaveRequest request)
    {
        if (!ImageSorter.IsAllowed(HttpContext)) {
            return NotFound();
        }
        var universe = string.IsNullOrEmpty(id) ? null : App.Data.GetUniverse(id);
        if (universe == null) {
            return NotFound();
        }

        var result = new ImageSorter(App.Data, universe).Save(request.Version, request.Areas, DateTime.Now.ToString("yyyy-MM-dd"));
        if (result.Error != "") {
            return new JsonResult(new { ok = false, conflict = result.Conflict, error = result.Error }) { StatusCode = result.Conflict ? 409 : 400 };
        }
        if (result.Changed.Count > 0) {
            App.Data.Reload();
        }
        return new JsonResult(new { ok = true, changed = result.Changed, orphaned = result.Orphaned });
    }

    public class DeleteRequest
    {
        public string Version { get; set; } = "";
        public string Src { get; set; } = "";
    }

    /// <summary>Deletes an unused image for good: file and metadata. The page calls it from the trash can.</summary>
    public IActionResult OnPostDelete(string? id, [FromBody] DeleteRequest request)
    {
        if (!ImageSorter.IsAllowed(HttpContext)) {
            return NotFound();
        }
        var universe = string.IsNullOrEmpty(id) ? null : App.Data.GetUniverse(id);
        if (universe == null) {
            return NotFound();
        }

        var result = new ImageSorter(App.Data, universe).Delete(request.Version, request.Src, DateTime.Now.ToString("yyyy-MM-dd"));
        if (result.Error != "") {
            return new JsonResult(new { ok = false, conflict = result.Conflict, error = result.Error }) { StatusCode = result.Conflict ? 409 : 400 };
        }
        return new JsonResult(new { ok = true, changed = result.Changed, deleted = result.Deleted, version = result.Version });
    }
}
