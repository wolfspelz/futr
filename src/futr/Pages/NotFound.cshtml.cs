using Microsoft.AspNetCore.Diagnostics;

namespace futr.Pages;

/// <summary>Shown for every response with status 404, see UseStatusCodePagesWithReExecute in Program.cs.</summary>
public class NotFoundModel : FutrPageModel
{
    public string RequestedPath { get; private set; } = "";

    public NotFoundModel(FutrApp app) : base(app, nameof(NotFoundModel)) { }

    public void OnGet()
    {
        var original = HttpContext.Features.Get<IStatusCodeReExecuteFeature>();
        RequestedPath = Uri.UnescapeDataString(original?.OriginalPath ?? HttpContext.Request.Path.Value ?? "");
        Response.StatusCode = StatusCodes.Status404NotFound;
    }
}
