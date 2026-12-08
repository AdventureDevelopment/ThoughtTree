namespace ThoughtTree.Client.Specs.Support;

public sealed partial class Phone
{
    public async Task ShouldShowEveryTextInAsync(string family)
    {
        (await this.page.EvaluateAsync<bool>(OutlinePageScripts.FontIsLoaded, family)).ShouldBeTrue();
        (await this.page.EvaluateAsync<string[]>(OutlinePageScripts.TextsInAnotherFont, family)).ShouldBeEmpty();
    }

    public async Task ShouldLoadFontsOnlyFromItsOwnSiteAsync()
    {
        var files = await this.page.EvaluateAsync<FontFile[]>(OutlinePageScripts.FontFiles);
        files.ShouldNotBeEmpty();
        files.ShouldAllBe(file => file.IsOwnSite);
    }

    private sealed record FontFile
    {
        public string Url { get; init; } = "";

        public bool IsOwnSite { get; init; }
    }
}
