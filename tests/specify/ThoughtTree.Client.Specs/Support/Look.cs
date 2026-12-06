using Microsoft.Playwright;

namespace ThoughtTree.Client.Specs.Support;

public sealed record Look(string Name, string Device, ColorScheme ColorScheme, string Locale = Phone.English)
{
    private const string PhoneInPortrait = "Pixel 7";
    public const string TabletInLandscape = "Galaxy Tab S4 landscape";

    public static Look PhoneLight { get; } = new("phone-light", PhoneInPortrait, ColorScheme.Light);

    public static Look PhoneDark { get; } = new("phone-dark", PhoneInPortrait, ColorScheme.Dark);

    public static IReadOnlyList<Look> ForPullRequests { get; } =
    [
        PhoneLight,
        PhoneDark,
        new("tablet-light", TabletInLandscape, ColorScheme.Light),
        new("tablet-dark", TabletInLandscape, ColorScheme.Dark),
    ];

    public static IReadOnlyList<Look> InGerman { get; } =
    [
        new("phone-light-de", PhoneInPortrait, ColorScheme.Light, Phone.German),
        new("phone-dark-de", PhoneInPortrait, ColorScheme.Dark, Phone.German),
        new("tablet-light-de", TabletInLandscape, ColorScheme.Light, Phone.German),
        new("tablet-dark-de", TabletInLandscape, ColorScheme.Dark, Phone.German),
    ];

    public static IReadOnlyList<Look> ForPullRequestsInGerman { get; } =
    [
        new("phone-german-light", PhoneInPortrait, ColorScheme.Light, Phone.German),
        new("phone-german-dark", PhoneInPortrait, ColorScheme.Dark, Phone.German),
    ];
}
