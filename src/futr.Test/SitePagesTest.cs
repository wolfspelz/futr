using HtmlAgilityPack;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Reflection;
using System.Threading.Tasks;

namespace futr.Test;

/// <summary>Every kind of page renders with the real data of the repository.</summary>
[TestClass]
public class SitePagesTest
{
    private static HttpClient _client = new();

    private static string SolutionRoot => Path.GetFullPath(
        Path.Combine(Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location)!,
        "..", "..", "..", "..", ".."));

    [ClassInitialize]
    public static void Startup(TestContext context)
    {
        var appPath = Path.Combine(SolutionRoot, "src", "futr");
        var factory = new WebApplicationFactory<futr.Program>()
            .WithWebHostBuilder(builder => builder.UseContentRoot(appPath));
        _client = factory.CreateClient();

        // The data folder of the configuration depends on the setup and the working directory.
        // The tests always use the data of this repository.
        var app = factory.Services.GetRequiredService<FutrApp>();
        app.Data.Unload();
        app.Data.Load(Path.Combine(SolutionRoot, "data"));
    }

    private static async Task<HtmlDocument> Get(string url, HttpStatusCode expected = HttpStatusCode.OK)
    {
        var response = await _client.GetAsync(url);
        Assert.AreEqual(expected, response.StatusCode, url);
        var doc = new HtmlDocument();
        doc.LoadHtml(await response.Content.ReadAsStringAsync());
        return doc;
    }

    private static int Count(HtmlDocument doc, string xpath)
    {
        return doc.DocumentNode.SelectNodes(xpath)?.Count ?? 0;
    }

    private static string Text(HtmlDocument doc, string xpath)
    {
        return HtmlEntity.DeEntitize(doc.DocumentNode.SelectSingleNode(xpath)?.InnerText ?? "").Trim();
    }

    [TestMethod]
    [TestCategory("futr.Site")]
    public async Task Robots_txt_points_to_the_sitemap_which_lists_the_pages()
    {
        var robots = await _client.GetStringAsync("/robots.txt");
        StringAssert.Contains(robots, "Sitemap: https://");
        StringAssert.Contains(robots, "/sitemap.xml");

        var response = await _client.GetAsync("/sitemap.xml");
        Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
        Assert.AreEqual("application/xml", response.Content.Headers.ContentType?.MediaType);
        var sitemap = System.Xml.Linq.XDocument.Parse(await response.Content.ReadAsStringAsync());
        System.Xml.Linq.XNamespace ns = "http://www.sitemaps.org/schemas/sitemap/0.9";
        var locs = sitemap.Descendants(ns + "loc").Select(l => l.Value).ToList();
        Assert.IsTrue(locs.Any(l => l.Contains("/Universe/")));
        Assert.IsTrue(locs.Any(l => l.Contains("/Civilization/")));
        Assert.IsTrue(locs.Any(l => l.Contains("/Metric/")));
        Assert.IsFalse(locs.Any(l => l.Contains("view=")));
    }

    [TestMethod]
    [TestCategory("futr.Site")]
    public async Task Metric_folders_serve_their_drawings_but_not_their_texts()
    {
        var svg = await _client.GetAsync("/metrics/Bio%20Population/05.svg");
        Assert.AreEqual(HttpStatusCode.OK, svg.StatusCode);
        Assert.AreEqual("image/svg+xml", svg.Content.Headers.ContentType?.MediaType);
        Assert.AreEqual(HttpStatusCode.NotFound, (await _client.GetAsync("/metrics/Population/info.yaml")).StatusCode);
        Assert.AreEqual(HttpStatusCode.NotFound, (await _client.GetAsync("/metrics/Population/99.svg")).StatusCode);
    }

    [TestMethod]
    [TestCategory("futr.Site")]
    public async Task Universe_artwork_folders_serve_their_images_but_not_unused_yaml()
    {
        var jpg = await _client.GetAsync("/universes/warhammer-40-000/artwork/emperor-on-terras-golden-throne.jpg");
        Assert.AreEqual(HttpStatusCode.OK, jpg.StatusCode);
        Assert.AreEqual("image/jpeg", jpg.Content.Headers.ContentType?.MediaType);
        Assert.AreEqual(HttpStatusCode.NotFound, (await _client.GetAsync("/universes/honorverse/artwork/unused.yaml")).StatusCode);
        Assert.AreEqual(HttpStatusCode.NotFound, (await _client.GetAsync("/universes/no-such-universe/artwork/a.jpg")).StatusCode);
    }

    [TestMethod]
    [TestCategory("futr.Site")]
    public async Task A_civilization_has_the_same_symbol_on_every_page()
    {
        var symbols = new Dictionary<string, string>();
        foreach (var url in new[] { "/Civilization", "/Universe/Star%20Trek", "/Universe/Reality", "/Power/Star%20Trek%20Klingons" }) {
            var doc = await Get(url);
            foreach (var row in doc.DocumentNode.SelectNodes("//tbody/tr[td[@class='sym']]") ?? Enumerable.Empty<HtmlNode>()) {
                var name = HtmlEntity.DeEntitize(row.SelectSingleNode("td[contains(@class,'name')]")?.InnerText ?? "").Trim();
                var symbol = row.SelectSingleNode("td[@class='sym']/a")?.GetAttributeValue("style", "") ?? "";
                if (symbols.TryGetValue(name, out var seen)) {
                    Assert.AreEqual(seen, symbol, name + " on " + url);
                } else {
                    symbols[name] = symbol;
                }
            }
        }
        Assert.IsTrue(symbols.Count >= 20, "rows with symbols: " + symbols.Count);
    }

    [TestMethod]
    [TestCategory("futr.Site")]
    public async Task Civilizations_get_different_symbols()
    {
        var doc = await Get("/Civilization");
        var symbols = doc.DocumentNode.SelectNodes("//td[@class='sym']/a").Select(a => a.GetAttributeValue("style", "")).ToList();
        Assert.IsTrue(symbols.Distinct().Count() >= symbols.Count - 3, $"{symbols.Distinct().Count()} different symbols in {symbols.Count} rows");
    }

    [TestMethod]
    [TestCategory("futr.Site")]
    public async Task Index_shows_universes_plot_data_and_title_block()
    {
        var doc = await Get("/");

        // only the featured universes (tag featured) are shown, Star Trek is one of them
        Assert.IsTrue(Count(doc, "//section[@id='universes']//a[contains(@class,'tile')]") >= 1, "featured universe tiles");
        Assert.IsTrue(Count(doc, "//section[@id='universes']//a[contains(@class,'tile') and contains(@href,'Star%20Trek')]") == 1, "Star Trek is featured");
        Assert.IsTrue(Count(doc, "//ol[@id='revlist']/li") > 0, "new civilizations");
        Assert.IsTrue(Count(doc, "//ol[@id='metriclist']/li") > 10, "new metrics, all of them in the list");
        Assert.AreEqual(10, Count(doc, "//ol[@id='metriclist']/li[not(contains(@class,'hidden'))]"), "ten new metrics are visible");
        Assert.AreEqual(1, Count(doc, "//script[@id='plot-data']"));
        Assert.IsTrue(Text(doc, "//script[@id='plot-data']").Contains("\"civs\""));
        Assert.AreEqual(1, Count(doc, "//div[contains(@class,'titleblock')]"));
        Assert.AreEqual(0, Count(doc, "//link[contains(@href,'fonts.googleapis.com')]"), "fonts are served by the site itself");
    }

    [TestMethod]
    [TestCategory("futr.Site")]
    [DataRow("/Universe", "Universes")]
    [DataRow("/Civilization", "Civilizations")]
    [DataRow("/Power", "Powers")]
    [DataRow("/Metric", "Metrics")]
    public async Task List_pages_render(string url, string heading)
    {
        var doc = await Get(url);

        Assert.AreEqual(heading, Text(doc, "//h1"));
        Assert.IsTrue(Count(doc, "//a[contains(@class,'tile')] | //table[contains(@class,'parts')]//tbody/tr | //div[contains(@class,'component')]") >= 5, "entries");
    }

    [TestMethod]
    [TestCategory("futr.Site")]
    public async Task Universe_page_lists_its_civilizations_and_powers()
    {
        var doc = await Get("/Universe/Honorverse");

        Assert.AreEqual("Honorverse", Text(doc, "//h1"));
        Assert.IsTrue(Count(doc, "//table[contains(@class,'parts')]//tbody/tr") >= 2, "civilizations");
        Assert.IsTrue(Count(doc, "//div[contains(@class,'component')]") >= 2, "powers");
        Assert.IsTrue(Count(doc, "//a[@href='/Civilization/Honorverse%20Manticore%201903%20PD']") >= 1, "link to a civilization");
    }

    [TestMethod]
    [TestCategory("futr.Site")]
    public async Task Civilization_page_shows_datapoints_with_readable_values()
    {
        var doc = await Get("/Civilization/Honorverse%20Manticore%201903%20PD");

        Assert.AreEqual("Manticore 1903 PD", Text(doc, "//h1"));
        var parts = Count(doc, "//article[contains(@class,'part')]");
        Assert.IsTrue(parts >= 5, "datapoint cards");
        Assert.AreEqual(parts, Count(doc, "//div[contains(@class,'summary')]/a"), "one overview row per datapoint");
        Assert.IsTrue(Count(doc, "//span[contains(@class,'stamp')]") >= parts, "confidence stamps");
        Assert.IsTrue(doc.DocumentNode.InnerText.Contains("billion"), "readable population");
        Assert.IsTrue(Count(doc, "//a[@href='/Universe/Honorverse']") >= 1, "link to the universe");
    }

    [TestMethod]
    [TestCategory("futr.Site")]
    public async Task Power_page_lists_its_snapshots()
    {
        var doc = await Get("/Power/Honorverse%20Star%20Kingdom%20of%20Manticore");

        Assert.IsTrue(Text(doc, "//h1").Contains("Manticore"));
        Assert.IsTrue(Count(doc, "//table[contains(@class,'parts')]//tbody/tr") >= 1, "snapshots");
    }

    [TestMethod]
    [TestCategory("futr.Site")]
    [DataRow("/Metric/Population")]
    [DataRow("/Metric/Techlevel")]
    [DataRow("/Metric/Government")]
    public async Task Metric_page_lists_the_civilizations_that_have_it(string url)
    {
        var doc = await Get(url);

        Assert.IsTrue(Count(doc, "//tbody[@id='valuerows']/tr") >= 5, "values");
        Assert.AreEqual(1, Count(doc, "//div[contains(@class,'titleblock')]"));
    }

    [TestMethod]
    [TestCategory("futr.Site")]
    public async Task Numeric_metric_page_has_a_scale_and_text_metric_has_none()
    {
        var numeric = await Get("/Metric/Population");
        Assert.IsTrue(Count(numeric, "//a[contains(@class,'dot')]") >= 5, "dots on the scale");

        var text = await Get("/Metric/Government");
        Assert.AreEqual(0, Count(text, "//a[contains(@class,'dot')]"));
    }

    [TestMethod]
    [TestCategory("futr.Site")]
    [DataRow("/Imprint")]
    [DataRow("/Privacy")]
    public async Task Legal_pages_render_in_the_site_frame(string url)
    {
        var doc = await Get(url);

        Assert.AreEqual(1, Count(doc, "//header[contains(@class,'hdr')]"));
        Assert.AreEqual(1, Count(doc, "//*[@id='iTarget']"));
    }

    [TestMethod]
    [TestCategory("futr.Site")]
    [DataRow("/NoSuchPage")]
    [DataRow("/Universe/NoSuchUniverse")]
    [DataRow("/Civilization/NoSuchCivilization")]
    [DataRow("/Power/NoSuchPower")]
    [DataRow("/Metric/NoSuchMetric")]
    public async Task Unknown_addresses_get_the_styled_404_page(string url)
    {
        var doc = await Get(url, HttpStatusCode.NotFound);

        Assert.AreEqual(1, Count(doc, "//section[contains(@class,'notfound')]"), "styled page");
        Assert.AreEqual(1, Count(doc, "//header[contains(@class,'hdr')]"), "site frame");
        Assert.IsTrue(doc.DocumentNode.InnerText.Contains(url), "names the requested address");
    }

    [TestMethod]
    [TestCategory("futr.Site")]
    public async Task Static_assets_of_the_design_are_served()
    {
        foreach (var url in new[] { "/css/site.css", "/js/site.js", "/js/plots.js", "/fonts/jost-latin.woff2", "/fonts/jetbrains-mono-latin.woff2", "/images/placeholder.svg" }) {
            var response = await _client.GetAsync(url);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode, url);
        }
    }
}
