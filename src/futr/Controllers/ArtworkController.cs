using Microsoft.AspNetCore.Mvc;

namespace futr.Controllers
{
    /// <summary>
    /// /artwork/{universe-slug}/{file}: first-party images (generated or hand-made) owned by the project.
    /// </summary>
    [Route("artwork")]
    public class ArtworkController : DataFileControllerBase
    {
        public ArtworkController(FutrApp app) : base(app)
        {
        }

        [HttpGet("{**path}")]
        public IActionResult GetFile(string path)
        {
            return ServeDataFile("artwork", path);
        }
    }
}
