using Microsoft.Playwright;

namespace ThoughtTree.Client.Specs.Support;

public sealed record Look(string Name, string Device, ColorScheme ColorScheme, string Locale = Look.English)
{
    private const string English = "en-US";
    private const string German = "de-DE";
    private const string PhoneInPortrait = "Pixel 7";
    private const string TabletInLandscape = "Galaxy Tab S4 landscape";

    public static IReadOnlyList<Look> ForPullRequests { get; } =
    [
        new("phone-light", PhoneInPortrait, ColorScheme.Light),
        new("phone-dark", PhoneInPortrait, ColorScheme.Dark),
        new("tablet-light", TabletInLandscape, ColorScheme.Light),
        new("tablet-dark", TabletInLandscape, ColorScheme.Dark),
    ];

    public static IReadOnlyList<Look> InGerman { get; } =
    [
        new("phone-light-de", PhoneInPortrait, ColorScheme.Light, German),
        new("phone-dark-de", PhoneInPortrait, ColorScheme.Dark, German),
        new("tablet-light-de", TabletInLandscape, ColorScheme.Light, German),
        new("tablet-dark-de", TabletInLandscape, ColorScheme.Dark, German),
    ];
}
