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
}
