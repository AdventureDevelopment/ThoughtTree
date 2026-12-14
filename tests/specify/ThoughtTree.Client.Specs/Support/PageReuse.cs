using Microsoft.Playwright;

namespace ThoughtTree.Client.Specs.Support;

public enum PageReuse
{
    Shared,
    Fresh,
}

public enum PageStart
{
    Blank,
    Used,
}

public enum PageCondition
{
    Usable,
    Broken,
    OnThePageClock,
}

public sealed record PageSetup(string Device, string Locale, ColorScheme ColorScheme, string InitScript);

public sealed record LentPage(IPage Page, PageStart Start);

public static class PageReuses
{
    public const string Setting = "UI_SPEC_PAGES";

    public static PageReuse FromEnvironment() => Environment.GetEnvironmentVariable(Setting) switch
    {
        null or "" or "shared" => PageReuse.Shared,
        "fresh" => PageReuse.Fresh,
        var other => throw new InvalidOperationException($"{Setting} is '{other}'; use 'shared' (one page per page setup, reset between scenarios) or 'fresh' (a new page per scenario)."),
    };
}
