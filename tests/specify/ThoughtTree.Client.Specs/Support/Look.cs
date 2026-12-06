using Microsoft.Playwright;

namespace ThoughtTree.Client.Specs.Support;

public sealed record Look(string Name, string Device, ColorScheme ColorScheme)
{
    private const string PhoneInPortrait = "Pixel 7";
    private const string TabletInLandscape = "Galaxy Tab S4 landscape";

    public static IReadOnlyList<Look> ForPullRequests { get; } =
    [
        new("phone-light", PhoneInPortrait, ColorScheme.Light),
        new("phone-dark", PhoneInPortrait, ColorScheme.Dark),
        new("tablet-light", TabletInLandscape, ColorScheme.Light),
        new("tablet-dark", TabletInLandscape, ColorScheme.Dark),
    ];
}
