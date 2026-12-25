using LambdaTale;
using ThoughtTree.Client.Adapters;
using ThoughtTree.Client.App.Diagnostics;

namespace ThoughtTree.Client.Specs.Diagnostics;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-051")]
[Trait("ADR", "ADR-064")]
public sealed class RecognisingThePlaceSpecs
{
    [Scenario]
    [InlineData("delightful-water-0ab05ee0f.6.azurestaticapps.net", AppPlace.TestSite)]
    [InlineData("brave-rock-0a31ba70f-pr95.eastus2.4.azurestaticapps.net", AppPlace.Preview)]
    [InlineData("brave-rock-0a31ba70f.4.azurestaticapps.net", AppPlace.Unknown)]
    [InlineData("localhost", AppPlace.Unknown)]
    [InlineData("thoughttree.example", AppPlace.Unknown)]
    [InlineData("delightful-water-0ab05ee0f.6.azurestaticapps.net.example.com", AppPlace.Unknown)]
    [InlineData("www.delightful-water-0ab05ee0f.6.azurestaticapps.net", AppPlace.Unknown)]
    [InlineData("other-pr95.eastus2.4.azurestaticapps.net", AppPlace.Unknown)]
    [InlineData("brave-rock-0a31ba70f-pr95.eastus2.4.azurestaticapps.net.example.com", AppPlace.Unknown)]
    [InlineData("brave-rock-0a31ba70f-pr.eastus2.4.azurestaticapps.net", AppPlace.Unknown)]
    public void D_205_Only_the_whole_address_of_a_preview_or_the_test_site_is_one(string host, AppPlace expected)
    {
        var place = AppPlace.Unknown;

        $"When the app is loaded from {host}"
            .x(() => place = AppPlaces.Of(host));

        $"Then it takes the place for {expected}"
            .x(() => place.ShouldBe(expected));
    }

    [Scenario]
    [InlineData("mark-arrow", "mark-arrow")]
    [InlineData("note-tool-bold", "note-tool-bold")]
    [InlineData("my secret", "unknown")]
    [InlineData("", "unknown")]
    public void D_205_Only_a_test_id_of_the_catalogue_names_a_part(string reported, string expected)
    {
        var word = LogWord.Empty;

        "When the page reports a part"
            .x(() => word = PartWords.Of(reported));

        "Then the log has its test id, or says that it does not know the part"
            .x(() => word.Text.ShouldBe(expected));
    }

    [Scenario]
    [InlineData("Mozilla/5.0 (Linux; Android 16; Pixel) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/140.0 Mobile Safari/537.36", 5, 412, "android phone chrome")]
    [InlineData("Mozilla/5.0 (Macintosh; Intel Mac OS X 10_15_7) AppleWebKit/605.1.15 (KHTML, like Gecko) Version/26.0 Safari/605.1.15", 5, 820, "ios tablet safari")]
    [InlineData("Mozilla/5.0 (Windows NT 10.0; Win64; x64; rv:140.0) Gecko/20100101 Firefox/140.0", 0, 1080, "windows desktop firefox")]
    [InlineData("something else", 0, 1080, "unknown desktop unknown")]
    public void D_205_Of_the_browser_only_the_families_are_named(string agent, int touchPoints, double shortSide, string expected)
    {
        var facts = PageFacts.NotKnown;

        "When the browser describes itself"
            .x(() => facts = new BrowserFacts(agent, touchPoints, shortSide).ToPageFacts());

        "Then the log has platform, kind of screen and browser"
            .x(() => $"{facts.Platform} {facts.Screen} {facts.Browser}".ShouldBe(expected));
    }
}
