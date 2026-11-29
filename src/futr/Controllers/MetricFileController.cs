using Microsoft.AspNetCore.Mvc;

namespace futr.Controllers
{
    /// <summary>
    /// /metrics/{metric}/{file}: the drawings in a metric folder (symbols for the values of the metric).
    /// Only images, not info.yaml or readme.md.
    /// </summary>
    [Route("metrics")]
    public class MetricFileController : DataFileControllerBase
    {
        private static readonly HashSet<string> Images = new(StringComparer.OrdinalIgnoreCase) { ".svg", ".png", ".jpg", ".jpeg", ".webp" };

        public MetricFileController(FutrApp app) : base(app)
        {
        }

        [HttpGet("{**path}")]
        public IActionResult GetFile(string path)
        {
            if (!Images.Contains(Path.GetExtension(path ?? ""))) {
                return NotFound();
            }
            return ServeDataFile("metrics", path!);
        }
    }
}
