using Microsoft.AspNetCore.Mvc;

namespace futr.Controllers
{
    /// <summary>
    /// /universes/{universe-slug}/artwork/{file}: first-party images (generated or hand-made) owned by the project.
    /// They lie in data/universes/{universe}/_artwork. Only images, not unused.yaml.
    /// </summary>
    [Route("universes")]
    public class ArtworkController : DataFileControllerBase
    {
        private static readonly HashSet<string> Images = new(StringComparer.OrdinalIgnoreCase) { ".jpg", ".jpeg", ".png", ".webp", ".gif", ".svg" };

        public ArtworkController(FutrApp app) : base(app)
        {
        }

        [HttpGet("{slug}/artwork/{**path}")]
        public IActionResult GetFile(string slug, string path)
        {
            if (!Images.Contains(Path.GetExtension(path ?? ""))) {
                return NotFound();
            }
            var universe = App.Data.GetUniverseBySlug(slug);
            if (universe?.Id == null) {
                return NotFound();
            }
            return ServeDataFile(Path.Combine(App.Data.UniversesSubfolder, universe.Id, App.Data.ArtworkSubfolder), path!);
        }
    }
}
