using Microsoft.AspNetCore.Mvc;

namespace futr.Controllers
{
    /// <summary>
    /// /proxy/{host}/{path}: local copies of external images, path mirrors the original URL.
    /// </summary>
    [Route("proxy")]
    public class ProxyController : DataFileControllerBase
    {
        public ProxyController(FutrApp app) : base(app)
        {
        }

        [HttpGet("{**path}")]
        public IActionResult GetFile(string path)
        {
            return ServeDataFile("proxy", path);
        }
    }
}
