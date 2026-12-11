using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.StaticFiles;

namespace futr.Controllers
{
    /// <summary>
    /// Serves files from a subfolder of the data folder. Used by the proxy folder
    /// (local copies of external images), the metric drawings and the artwork folders of the universes (first-party images).
    /// </summary>
    public abstract class DataFileControllerBase : FutrControllerBase
    {
        private readonly FileExtensionContentTypeProvider _contentTypeProvider = new();

        protected DataFileControllerBase(FutrApp app) : base(app)
        {
        }

        protected IActionResult ServeDataFile(string subfolder, string path)
        {
            if (string.IsNullOrEmpty(path)) {
                return NotFound();
            }

            // Prevent directory traversal attacks
            if (path.Contains("..")) {
                return BadRequest();
            }

            // the folder the data was loaded from (in production Config.DataFolder, in tests the repository data)
            var folder = Path.Combine(App.Data.FolderPath, subfolder);
            var filePath = Path.Combine(folder, path.Replace('/', Path.DirectorySeparatorChar));

            if (!System.IO.File.Exists(filePath)) {
                return NotFound();
            }

            if (!_contentTypeProvider.TryGetContentType(filePath, out var contentType)) {
                contentType = "application/octet-stream";
            }

            var fileStream = System.IO.File.OpenRead(filePath);
            return File(fileStream, contentType);
        }
    }
}
