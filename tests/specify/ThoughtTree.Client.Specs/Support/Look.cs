using Microsoft.Playwright;

namespace ThoughtTree.Client.Specs.Support;

/// <summary>A screen size and colour scheme the pull request screenshots show (ADR-064, D-46).</summary>
public sealed record Look(string Name, string Device, ColorScheme ColorScheme)
{
    /// <summary>Phone and tablet, light and dark, as ADR-064 asks for them.</summary>
    public static IReadOnlyList<Look> ForPullRequests { get; } =
    [
        new("phone-light", "Pixel 7", ColorScheme.Light),
        new("phone-dark", "Pixel 7", ColorScheme.Dark),
        new("tablet-light", "Galaxy Tab S4", ColorScheme.Light),
        new("tablet-dark", "Galaxy Tab S4", ColorScheme.Dark),
    ];
}
