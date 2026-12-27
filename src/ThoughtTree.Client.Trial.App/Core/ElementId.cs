namespace ThoughtTree.Client.Trial.App.Core;

public readonly record struct ElementId(string Value)
{
    public static ElementId Of(LineName line) => new($"line-{line.Value}");

    public static ElementId Of(SheetName sheet) => new($"sheet-{sheet.Value}");
}
