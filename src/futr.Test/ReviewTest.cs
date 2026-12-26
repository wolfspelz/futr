using futr.Models;
using HtmlAgilityPack;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace futr.Test;

/// <summary>The three views of the data (verified, unverified, all) and the editorial decisions that move entries between them.</summary>
[TestClass]
public class ReviewTest
{
    private string _temp = "";

    [TestCleanup]
    public void Cleanup()
    {
        if (_temp != "" && Directory.Exists(_temp)) {
            Directory.Delete(_temp, recursive: true);
        }
    }

    private void Write(string text, params string[] path)
    {
        var file = Path.Combine(new[] { _temp, "universes" }.Concat(path).Append("info.yaml").ToArray());
        Directory.CreateDirectory(Path.GetDirectoryName(file)!);
        File.WriteAllText(file, text);
    }

    private string Read(params string[] path)
    {
        return File.ReadAllText(Path.Combine(new[] { _temp, "universes" }.Concat(path).Append("info.yaml").ToArray()));
    }

    // Test: verified universe. A: verified civilization with a verified and an open datapoint.
    // B: open civilization whose datapoint has verifiedBy. P: verified power of A. Draft: open universe with civilization C.
    private string TempData()
    {
        _temp = Path.Combine(Path.GetTempPath(), "futr-review-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(Path.Combine(_temp, "metrics"));
        Write("title: Test\ntags: [index]\neditors: [someone]\nverifiedBy: someone\n", "Test");
        Write("title: P\nverifiedBy: someone\n", "Test", "_powers", "P");
        Write("title: A\npower: P\ndate: 100\nverifiedBy: someone\n", "Test", "A");
        Write("value: 1000\nconfidence: canon\nverifiedBy: someone\n", "Test", "A", "Population");
        Write("value: 3\nresearchedBy: some-model-1\n# a comment\nreferences:\n  - link: https://example.org/\n    text: Example\n", "Test", "A", "Planets");
        Write("title: B\ndate: 200\nresearchedBy: some-model-1\n", "Test", "B");
        Write("value: 2000\nverifiedBy: someone\n", "Test", "B", "Population");
        Write("title: Draft\ntags: [index]\nresearchedBy: some-model-1\n", "Draft");
        Write("title: C\ndate: 5\n", "Draft", "C");
        Write("value: 7\n", "Draft", "C", "Population");
        return _temp;
    }

    private FutrData Load(DataView? view)
    {
        var data = new FutrData(view);
        data.Load(_temp);
        return data;
    }

    private static string Names<T>(Dictionary<string, T> items) => string.Join(",", items.Keys.OrderBy(k => k, StringComparer.Ordinal));

    [TestMethod]
    [TestCategory("futr.Review")]
    public void Verified_view_holds_only_what_is_verified_up_to_the_universe()
    {
        TempData();
        var data = Load(DataView.Verified);

        Assert.AreEqual("Test", Names(data.Universes));
        Assert.AreEqual("A", Names(data.Universes["Test"].Civilizations));
        Assert.AreEqual("Population", Names(data.Universes["Test"].Civilizations["A"].Datapoints));
        Assert.AreEqual("P", Names(data.Universes["Test"].Powers));
        Assert.AreEqual("Test A", Names(data.Civilizations));
    }

    [TestMethod]
    [TestCategory("futr.Review")]
    public void Unverified_view_holds_the_open_entries_and_the_way_to_them()
    {
        TempData();
        var data = Load(DataView.Unverified);

        Assert.AreEqual("Draft,Test", Names(data.Universes));
        Assert.AreEqual("A,B", Names(data.Universes["Test"].Civilizations));
        Assert.AreEqual("Planets", Names(data.Universes["Test"].Civilizations["A"].Datapoints));
        // the datapoint has verifiedBy, but its civilization is not verified
        Assert.AreEqual("Population", Names(data.Universes["Test"].Civilizations["B"].Datapoints));
        Assert.IsFalse(data.Universes["Test"].Civilizations["B"].Datapoints["Population"].IsVerified);
        // the verified power stays as the way to its civilization
        Assert.AreEqual("P", Names(data.Universes["Test"].Powers));
        Assert.AreEqual("C", Names(data.Universes["Draft"].Civilizations));
    }

    [TestMethod]
    [TestCategory("futr.Review")]
    public void All_view_holds_both_and_data_without_a_view_holds_rejected_entries_too()
    {
        TempData();
        Write("title: B\ndate: 200\nrejectedBy: someone\nrejectedReason: \"Not a civilization\"\n", "Test", "B");

        var all = Load(DataView.All);
        Assert.AreEqual("Draft,Test", Names(all.Universes));
        Assert.AreEqual("A", Names(all.Universes["Test"].Civilizations));
        Assert.AreEqual("Planets,Population", Names(all.Universes["Test"].Civilizations["A"].Datapoints));
        Assert.AreEqual("A", Names(Load(DataView.Unverified).Universes["Test"].Civilizations));

        var full = Load(null);
        var b = full.Universes["Test"].Civilizations["B"];
        Assert.IsTrue(b.IsRejected);
        Assert.AreEqual("Not a civilization", b.RejectedReason);
        // what lies below a rejected entry is rejected with it
        Assert.IsTrue(b.Datapoints["Population"].IsRejected);
        Assert.IsFalse(b.Datapoints["Population"].IsVerified);
    }

    [TestMethod]
    [TestCategory("futr.Review")]
    public void Approve_writes_verifiedBy_and_leaves_the_rest_of_the_file()
    {
        TempData();
        var review = new Review(Load(null));

        var result = review.Approve("d|Test|A|Planets", "tester");

        Assert.IsTrue(result.Ok, result.Error);
        Assert.AreEqual("value: 3\nresearchedBy: some-model-1\nverifiedBy: tester\n# a comment\nreferences:\n  - link: https://example.org/\n    text: Example\n", Read("Test", "A", "Planets"));
        Assert.AreEqual("Planets,Population", Names(Load(DataView.Verified).Universes["Test"].Civilizations["A"].Datapoints));
    }

    [TestMethod]
    [TestCategory("futr.Review")]
    public void Approve_keeps_byte_order_mark_and_line_ends_and_appends_without_an_anchor()
    {
        TempData();
        var file = Path.Combine(_temp, "universes", "Draft", "C", "info.yaml");
        File.WriteAllText(file, "title: C\r\ndate: 5\r\n", new UTF8Encoding(true));

        var result = new Review(Load(null)).Approve("c|Draft|C", "tester");

        Assert.IsTrue(result.Ok, result.Error);
        var bytes = File.ReadAllBytes(file);
        CollectionAssert.AreEqual(new byte[] { 0xEF, 0xBB, 0xBF }, bytes.Take(3).ToArray());
        Assert.AreEqual("title: C\r\ndate: 5\r\nverifiedBy: tester\r\n", new UTF8Encoding(false).GetString(bytes, 3, bytes.Length - 3));
    }

    [TestMethod]
    [TestCategory("futr.Review")]
    public void Reject_marks_the_file_and_restore_brings_the_entry_back_as_it_was()
    {
        TempData();
        var before = Read("Test", "B");

        var rejected = new Review(Load(null)).Reject("c|Test|B", "tester", "Two words:\n  \"quoted\"");

        Assert.IsTrue(rejected.Ok, rejected.Error);
        Assert.AreEqual("title: B\ndate: 200\nresearchedBy: some-model-1\nrejectedBy: tester\nrejectedReason: \"Two words: \\\"quoted\\\"\"\n", Read("Test", "B"));
        var full = Load(null);
        Assert.AreEqual("Two words: \"quoted\"", full.Universes["Test"].Civilizations["B"].RejectedReason);
        Assert.AreEqual("A", Names(Load(DataView.All).Universes["Test"].Civilizations));

        var restored = new Review(full).Restore("c|Test|B");

        Assert.IsTrue(restored.Ok, restored.Error);
        Assert.AreEqual(before, Read("Test", "B"));
        Assert.AreEqual("A,B", Names(Load(DataView.All).Universes["Test"].Civilizations));
    }

    [TestMethod]
    [TestCategory("futr.Review")]
    public void Decisions_need_a_name_and_an_entry_that_exists_and_is_not_verified()
    {
        TempData();
        var review = new Review(Load(null));
        var before = Read("Test", "A", "Planets");

        Assert.IsFalse(review.Approve("d|Test|A|Planets", "").Ok);
        Assert.IsFalse(review.Approve("d|Test|A|Planets", "not a name").Ok);
        Assert.IsFalse(review.Approve("d|Test|A|Planets", "-dash").Ok);
        Assert.IsFalse(review.Approve("d|Test|A|Nothing", "tester").Ok);
        Assert.IsFalse(review.Approve("d|..|..|metrics", "tester").Ok);
        Assert.IsFalse(review.Approve("", "tester").Ok);
        Assert.IsFalse(review.Approve("d|Test|A|Population", "tester").Ok);
        Assert.IsFalse(review.Reject("d|Test|A|Population", "tester", "").Ok);

        Assert.AreEqual(before, Read("Test", "A", "Planets"));
        Assert.AreEqual("value: 1000\nconfidence: canon\nverifiedBy: someone\n", Read("Test", "A", "Population"));
    }

    [TestMethod]
    [TestCategory("futr.Review")]
    public void All_entries_of_the_repository_are_verified_or_marked_as_researched()
    {
        var path = Path.GetFullPath(Path.Combine(Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location)!, "..", "..", "..", "..", "..", "data"));
        var full = new FutrData();
        full.Load(path);

        var entries = full.Universes.Values.Cast<BaseModel>()
            .Concat(full.Universes.Values.SelectMany(u => u.Powers.Values))
            .Concat(full.Universes.Values.SelectMany(u => u.Civilizations.Values))
            .Concat(full.Universes.Values.SelectMany(u => u.Civilizations.Values).SelectMany(c => c.Datapoints.Values))
            .ToList();
        var unmarked = entries.Where(e => e.VerifiedBy == "" && e.ResearchedBy == "" && e.RejectedBy == "").Select(e => e.SeoName).ToList();

        Assert.AreEqual(0, unmarked.Count, "Without verifiedBy and researchedBy: " + string.Join(", ", unmarked.Take(20)));
    }

    // ---- the pages ----

    private (HttpClient Client, FutrApp App) Site()
    {
        var solutionRoot = Path.GetFullPath(Path.Combine(Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location)!, "..", "..", "..", "..", ".."));
        var factory = new WebApplicationFactory<futr.Program>()
            .WithWebHostBuilder(builder => builder.UseContentRoot(Path.Combine(solutionRoot, "src", "futr")));
        var client = factory.CreateClient();
        var app = factory.Services.GetRequiredService<FutrApp>();
        app.Data.Unload();
        app.Data.Load(TempData());
        app.Reload();
        return (client, app);
    }

    private static async Task<HtmlDocument> Get(HttpClient client, string url, HttpStatusCode expected = HttpStatusCode.OK, string? host = null)
    {
        var request = new HttpRequestMessage(HttpMethod.Get, url);
        if (host != null) {
            request.Headers.Host = host;
        }
        var response = await client.SendAsync(request);
        Assert.AreEqual(expected, response.StatusCode, url);
        var doc = new HtmlDocument();
        doc.LoadHtml(await response.Content.ReadAsStringAsync());
        return doc;
    }

    private static int Count(HtmlDocument doc, string xpath) => doc.DocumentNode.SelectNodes(xpath)?.Count ?? 0;

    private static string Tiles(HtmlDocument doc)
    {
        return string.Join(",", (doc.DocumentNode.SelectNodes("//div[@class='tile']") ?? Enumerable.Empty<HtmlNode>()).Select(n => n.GetAttributeValue("data-name", "")).OrderBy(n => n));
    }

    [TestMethod]
    [TestCategory("futr.Review")]
    public async Task The_view_is_chosen_by_the_address_and_stays_until_it_is_changed()
    {
        var (client, _) = Site();

        var verified = await Get(client, "/Universe");
        Assert.AreEqual("Test", Tiles(verified));
        Assert.AreEqual(0, Count(verified, "//meta[@name='robots']"));
        Assert.AreEqual(0, Count(verified, "//div[@class='viewnote']"));
        Assert.AreEqual("Verified", verified.DocumentNode.SelectSingleNode("//header//div[@class='seg']/a[@class='on']")?.InnerText);

        var unverified = await Get(client, "/Universe?view=unverified");
        Assert.AreEqual("Draft,Test", Tiles(unverified));
        Assert.AreEqual("noindex", unverified.DocumentNode.SelectSingleNode("//meta[@name='robots']")?.GetAttributeValue("content", ""));
        Assert.AreEqual(1, Count(unverified, "//div[@class='viewnote']"));

        // the cookie keeps the view
        Assert.AreEqual("Draft,Test", Tiles(await Get(client, "/Universe")));
        await Get(client, "/Civilization/Test%20B");

        Assert.AreEqual("Test", Tiles(await Get(client, "/Universe?view=verified")));
        Assert.AreEqual("Test", Tiles(await Get(client, "/Universe")));
        await Get(client, "/Civilization/Test%20B", HttpStatusCode.NotFound);
        await Get(client, "/Universe/Draft", HttpStatusCode.NotFound);
    }

    [TestMethod]
    [TestCategory("futr.Review")]
    public async Task All_view_marks_unverified_entries_and_localhost_gets_the_menu_only_for_open_ones()
    {
        var (client, _) = Site();

        var page = await Get(client, "/Civilization/Test%20A?view=all");

        Assert.AreEqual(2, Count(page, "//article[@class='part']"));
        Assert.AreEqual(1, Count(page, "//article//span[@class='tag unv']"));
        Assert.AreEqual(1, Count(page, "//button[@data-editorial]"));
        Assert.AreEqual(1, Count(page, "//button[@data-editorial='d|Test|A|Planets']"));
        Assert.AreEqual(1, Count(page, "//script[contains(@src,'editorial.js')]"));

        // the unverified view needs no marks, the note at the top says it; the menu is there
        var unverified = await Get(client, "/Civilization/Test%20A?view=unverified");
        Assert.AreEqual(1, Count(unverified, "//article[@class='part']"));
        Assert.AreEqual(0, Count(unverified, "//article//span[@class='tag unv']"));
        Assert.AreEqual(1, Count(unverified, "//button[@data-editorial='d|Test|A|Planets']"));
    }

    [TestMethod]
    [TestCategory("futr.Review")]
    public async Task The_public_site_shows_all_views_but_has_no_menu_and_no_incoming_page()
    {
        var (client, _) = Site();
        const string host = "www.futr.space";

        var page = await Get(client, "/Civilization/Test%20A?view=all", host: host);

        Assert.AreEqual(2, Count(page, "//article[@class='part']"));
        Assert.AreEqual(1, Count(page, "//article//span[@class='tag unv']"));
        Assert.AreEqual(0, Count(page, "//button[@data-editorial]"));
        Assert.AreEqual(0, Count(page, "//script[contains(@src,'editorial.js')]"));
        Assert.AreEqual(0, Count(page, "//input[@name='__RequestVerificationToken']"));
        Assert.AreEqual(0, Count(page, "//a[@href='/Incoming']"));
        await Get(client, "/Incoming", HttpStatusCode.NotFound, host);
    }

    [TestMethod]
    [TestCategory("futr.Review")]
    public async Task Incoming_lists_open_and_rejected_entries_and_takes_decisions_with_a_token_only()
    {
        var (client, _) = Site();
        Write("title: B\ndate: 200\nrejectedBy: someone\nrejectedReason: \"Not a civilization\"\n", "Test", "B");

        var page = await Get(client, "/Incoming");

        // open: Planets of A, universe Draft, C and its datapoint. B and its datapoint are rejected.
        Assert.AreEqual(4, Count(page, "//section[@id='open']//button[@data-review='approve']"));
        Assert.AreEqual(1, Count(page, "//section[@id='rejected']//button[@data-review='restore']"));
        Assert.AreEqual(1, Count(page, "//section[@id='rejected']//button[@data-key='c|Test|B']"));

        const string body = "{\"key\":\"d|Test|A|Planets\",\"name\":\"tester\"}";
        var without = await client.PostAsync("/Incoming?handler=Approve", new StringContent(body, Encoding.UTF8, "application/json"));
        Assert.AreEqual(HttpStatusCode.BadRequest, without.StatusCode);
        Assert.IsFalse(Read("Test", "A", "Planets").Contains("verifiedBy"));

        var token = page.DocumentNode.SelectSingleNode("//input[@name='__RequestVerificationToken']")?.GetAttributeValue("value", "") ?? "";
        var request = new HttpRequestMessage(HttpMethod.Post, "/Incoming?handler=Approve") { Content = new StringContent(body, Encoding.UTF8, "application/json") };
        request.Headers.Add("RequestVerificationToken", token);
        var with = await client.SendAsync(request);
        Assert.AreEqual(HttpStatusCode.OK, with.StatusCode, await with.Content.ReadAsStringAsync());
        Assert.IsTrue(Read("Test", "A", "Planets").Contains("verifiedBy: tester"));

        // the pages show the new state at once
        var verified = await Get(client, "/Civilization/Test%20A?view=verified");
        Assert.AreEqual(2, Count(verified, "//article[@class='part']"));
    }
}
