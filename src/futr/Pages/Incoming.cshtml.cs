using Microsoft.AspNetCore.Mvc;

namespace futr.Pages;

/// <summary>
/// Incoming: the entries that are researched but not verified yet, and the rejected ones.
/// Also takes the requests of the editorial menu. Only on localhost, because the decisions are written to the info.yaml files in /data.
/// </summary>
public class IncomingModel : FutrPageModel
{
    /// <summary>The open entries of one universe, the universe itself first, then powers, civilizations and their datapoints.</summary>
    public record Group(Models.Universe Universe, List<BaseModel> Open);

    public List<Group> Groups { get; private set; } = new();
    public List<BaseModel> Rejected { get; private set; } = new();
    public int OpenCount => Groups.Sum(g => g.Open.Count);

    public IncomingModel(FutrApp app) : base(app, nameof(IncomingModel)) { }

    public IActionResult OnGet()
    {
        if (!Review.IsAllowed(HttpContext)) {
            return NotFound();
        }

        foreach (var universe in App.Full.Universes.Values.OrderBy(u => u.Title)) {
            var all = new List<BaseModel> { universe };
            all.AddRange(universe.Powers.Values.OrderBy(p => p.Title));
            foreach (var civilization in universe.Civilizations.Values.OrderBy(c => c.Year).ThenBy(c => c.Title)) {
                all.Add(civilization);
                all.AddRange(civilization.Datapoints.Values);
            }
            // what was rejected itself; the entries below it go with it and come back with it
            Rejected.AddRange(all.Where(m => m.RejectedBy != "" && !(m.Parent?.IsRejected ?? false)));
            var open = all.Where(m => m.IsOpen && !m.IsRejected).ToList();
            if (open.Count > 0) {
                Groups.Add(new Group(universe, open));
            }
        }
        return Page();
    }

    public class ReviewRequest
    {
        public string Key { get; set; } = "";
        public string Name { get; set; } = "";
        public string Reason { get; set; } = "";
    }

    public IActionResult OnPostApprove([FromBody] ReviewRequest request) => Decide(review => review.Approve(request.Key, request.Name));

    public IActionResult OnPostReject([FromBody] ReviewRequest request) => Decide(review => review.Reject(request.Key, request.Name, request.Reason));

    public IActionResult OnPostRestore([FromBody] ReviewRequest request) => Decide(review => review.Restore(request.Key));

    private IActionResult Decide(Func<Review, Review.Result> decision)
    {
        if (!Review.IsAllowed(HttpContext)) {
            return NotFound();
        }
        var result = decision(new Review(App.Full));
        if (!result.Ok) {
            return new JsonResult(new { ok = false, error = result.Error }) { StatusCode = 400 };
        }
        App.Reload();
        return new JsonResult(new { ok = true });
    }

    /// <summary>The page that shows an entry, in the view All, where entries of both kinds are.</summary>
    public static string PageUrl(BaseModel model)
    {
        var url = model switch {
            Datapoint d => Ui.CivilizationUrl(d.Civilization),
            Civilization c => Ui.CivilizationUrl(c),
            Power p => Ui.PowerUrl(p),
            Models.Universe u => Ui.UniverseUrl(u),
            _ => "/",
        };
        return url + "?" + FutrApp.ViewParameter + "=" + FutrApp.ViewName(DataView.All);
    }

    public static string Name(BaseModel model)
    {
        return model switch {
            Datapoint d => d.Civilization.Title + " · " + d.Metric,
            Power p => p.Title ?? "",
            _ => model.Title ?? "",
        };
    }
}
