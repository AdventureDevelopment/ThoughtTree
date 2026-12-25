using System.Text.RegularExpressions;
using ThoughtTree.Client.App.Diagnostics;

namespace ThoughtTree.Client.Adapters;

public static partial class AppPlaces
{
    private const string TestSite = "delightful-water-0ab05ee0f.6.azurestaticapps.net";

    public static AppPlace Of(string host) => host switch
    {
        TestSite => AppPlace.TestSite,
        _ when Preview().IsMatch(host) => AppPlace.Preview,
        _ => AppPlace.Unknown,
    };

    [GeneratedRegex(@"\Abrave-rock-0a31ba70f-pr[0-9]+\.[a-z0-9]+\.[0-9]+\.azurestaticapps\.net\z")]
    private static partial Regex Preview();
}
