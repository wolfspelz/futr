using System.Text;
using System.Xml.Linq;
using futr.Models;
using Microsoft.AspNetCore.Mvc;

namespace futr.Controllers
{
    /// <summary>
    /// /robots.txt and /sitemap.xml for search engines. The sitemap lists the pages of the verified data only,
    /// the data the site stands for (the views Unverified and All are noindex).
    /// </summary>
    public class SeoController : FutrControllerBase
    {
        private static readonly XNamespace Ns = "http://www.sitemaps.org/schemas/sitemap/0.9";

        public SeoController(FutrApp app) : base(app) { }

        private string BaseUrl => "https://" + Request.Host;

        [HttpGet("/robots.txt")]
        public IActionResult Robots()
        {
            var text = new StringBuilder()
                .AppendLine("User-agent: *")
                // the other views of the data are noindex, the editorial tools exist only on localhost
                .AppendLine("Disallow: /*?view=")
                .AppendLine("Disallow: /*&view=")
                .AppendLine("Disallow: /Incoming")
                .AppendLine("Disallow: /ImageSorter")
                .AppendLine("Disallow: /Reload")
                .AppendLine()
                .AppendLine("Sitemap: " + BaseUrl + "/sitemap.xml")
                .ToString();
            return Content(text, "text/plain", Encoding.UTF8);
        }

        [HttpGet("/sitemap.xml")]
        public IActionResult Sitemap()
        {
            var data = App.View(DataView.Verified);
            var urls = new List<XElement> {
                Entry("/", null),
                Entry("/Universe", null),
                Entry("/Civilization", null),
                Entry("/Power", null),
                Entry("/Metric", null),
                Entry("/Imprint", null),
                Entry("/Privacy", null),
            };
            urls.AddRange(data.Universes.Values.OrderBy(u => u.SeoName).Select(u => Entry(Ui.UniverseUrl(u), u)));
            urls.AddRange(data.Civilizations.Values.OrderBy(c => c.SeoName).Select(c => Entry(Ui.CivilizationUrl(c), c)));
            urls.AddRange(data.Powers.Values.OrderBy(p => p.SeoName).Select(p => Entry(Ui.PowerUrl(p), p)));
            urls.AddRange(data.Metrics.Values.OrderBy(m => m.Id).Select(m => Entry(Ui.MetricUrl(m.Id ?? ""), m)));

            var doc = new XDocument(new XDeclaration("1.0", "utf-8", null), new XElement(Ns + "urlset", urls));
            using var writer = new Utf8StringWriter();
            doc.Save(writer);
            return Content(writer.ToString(), "application/xml", Encoding.UTF8);
        }

        private XElement Entry(string path, BaseModel? entry)
        {
            var element = new XElement(Ns + "url", new XElement(Ns + "loc", BaseUrl + path));
            var date = entry == null ? DateTime.MinValue : entry.Changed > DateTime.MinValue ? entry.Changed : entry.Created;
            if (date > DateTime.MinValue) {
                element.Add(new XElement(Ns + "lastmod", date.ToString("yyyy-MM-dd")));
            }
            return element;
        }

        private class Utf8StringWriter : StringWriter
        {
            public override Encoding Encoding => Encoding.UTF8;
        }
    }
}
