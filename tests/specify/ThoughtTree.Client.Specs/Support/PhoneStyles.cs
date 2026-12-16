using Microsoft.Playwright;

namespace ThoughtTree.Client.Specs.Support;

public sealed class PhoneStyles
{
    private readonly PageCore core;

    internal PhoneStyles(PageCore core) => this.core = core;

    public async Task RecordPolicyViolationsAsync() => await this.core.Page.EvaluateAsync(OutlinePageScripts.RecordPolicyViolations);

    public async Task ShouldHaveOnlyTheStaticStylesAsync()
    {
        var styles = await this.core.Page.EvaluateAsync<PageStyles>(OutlinePageScripts.PageStyles);
        styles.ShouldSatisfyAllConditions(
            () => styles.Violations.ShouldBeEmpty(),
            () => styles.StyleElements.ShouldBeEmpty(),
            () => styles.AdoptedSheets.ShouldBeEmpty(),
            () => styles.UnlistedSheets.ShouldBeEmpty(),
            () => styles.MissingRules.ShouldBeEmpty(),
            () => styles.RecordedModules.ShouldBeGreaterThan(0));
    }

    private sealed record PageStyles
    {
        public string[] Violations { get; init; } = [];

        public string[] StyleElements { get; init; } = [];

        public string[] AdoptedSheets { get; init; } = [];

        public string[] UnlistedSheets { get; init; } = [];

        public string[] MissingRules { get; init; } = [];

        public int RecordedModules { get; init; }
    }
}
