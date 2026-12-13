namespace ThoughtTree.Client.Specs.Support;

public sealed class PhoneFonts
{
    private readonly PageCore core;

    internal PhoneFonts(PageCore core) => this.core = core;

    public async Task ShouldShowEveryTextInAsync(string family)
    {
        (await this.core.Page.EvaluateAsync<bool>(OutlinePageScripts.FontIsLoaded, family)).ShouldBeTrue();
        (await this.core.Page.EvaluateAsync<string[]>(OutlinePageScripts.TextsInAnotherFont, family)).ShouldBeEmpty();
    }

    public async Task ShouldLoadFontsOnlyFromItsOwnSiteAsync()
    {
        var files = await this.core.Page.EvaluateAsync<FontFile[]>(OutlinePageScripts.FontFiles);
        files.ShouldNotBeEmpty();
        files.ShouldAllBe(file => file.IsOwnSite);
    }

    private sealed record FontFile
    {
        public string Url { get; init; } = "";

        public bool IsOwnSite { get; init; }
    }
}
