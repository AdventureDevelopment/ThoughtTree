using System.Collections.Immutable;
using ThoughtTree.Client.App.General;

namespace ThoughtTree.Client.App.Parts.Sheets;

internal sealed record OpenSheets
{
    public static OpenSheets None { get; } = new();

    public ImmutableList<SheetName> FromBottomToTop { get; private init; } = [];

    public OpenSheets WithOnTop(SheetName sheet) => this with { FromBottomToTop = this.Without(sheet).FromBottomToTop.Add(sheet) };

    public OpenSheets Without(SheetName sheet) => this with { FromBottomToTop = this.FromBottomToTop.Remove(sheet) };
}
