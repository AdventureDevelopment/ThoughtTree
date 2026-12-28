namespace ThoughtTree.Client.App.Export;

internal sealed record ChosenExport(ExportChoice? Choice)
{
    public static ChosenExport None { get; } = new((ExportChoice?)null);
}
