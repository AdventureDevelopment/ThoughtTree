using Microsoft.Playwright;

namespace ThoughtTree.Client.Specs.Support;

/// <summary>A screen size and colour scheme the pull request screenshots show (ADR-064, D-46).</summary>
public sealed record Look(string Name, string Device, ColorScheme ColorScheme)
{
    private const string PhoneInPortrait = "Pixel 7";
    private const string TabletInLandscape = "Galaxy Tab S4 landscape";

    /// <summary>Phone and tablet, light and dark, as ADR-064 asks for them; the tablet in landscape (owner, 2026-12-06).</summary>
    public static IReadOnlyList<Look> ForPullRequests { get; } =
    [
        new("phone-light", PhoneInPortrait, ColorScheme.Light),
        new("phone-dark", PhoneInPortrait, ColorScheme.Dark),
        new("tablet-light", TabletInLandscape, ColorScheme.Light),
        new("tablet-dark", TabletInLandscape, ColorScheme.Dark),
    ];
}
