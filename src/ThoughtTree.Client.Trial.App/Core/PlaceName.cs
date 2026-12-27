namespace ThoughtTree.Client.Trial.App.Core;

public readonly record struct PlaceName(string Value)
{
    public static PlaceName Page { get; } = new("page");

    public static PlaceName Bar { get; } = new("bar");

    public static PlaceName Overlay { get; } = new("overlay");

    public static PlaceName Of(SheetName sheet) => new(sheet.Value);
}
