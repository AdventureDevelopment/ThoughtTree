using Microsoft.Playwright;

namespace ThoughtTree.Client.Specs.Support;

public sealed record Look(string Name, string Device, ColorScheme ColorScheme, string Locale = Locales.English)
{
    public static Look PhoneLight { get; } = new("phone-light", Devices.WidePhone, ColorScheme.Light);

    public static Look PhoneDark { get; } = new("phone-dark", Devices.WidePhone, ColorScheme.Dark);

    public static IReadOnlyList<Look> ForPullRequests { get; } =
    [
        PhoneLight,
        PhoneDark,
        new("tablet-light", Devices.TabletInLandscape, ColorScheme.Light),
        new("tablet-dark", Devices.TabletInLandscape, ColorScheme.Dark),
    ];

    public static IReadOnlyList<Look> InGerman { get; } =
    [
        new("phone-light-de", Devices.WidePhone, ColorScheme.Light, Locales.German),
        new("phone-dark-de", Devices.WidePhone, ColorScheme.Dark, Locales.German),
        new("tablet-light-de", Devices.TabletInLandscape, ColorScheme.Light, Locales.German),
        new("tablet-dark-de", Devices.TabletInLandscape, ColorScheme.Dark, Locales.German),
    ];

    public static IReadOnlyList<Look> OnPhonesInGerman { get; } = [.. InGerman.Where(look => look.Device == Devices.WidePhone)];
}
