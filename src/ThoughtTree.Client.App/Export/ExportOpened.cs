using ThoughtTree.Client.App.Framework.Contracts;
using ThoughtTree.Domain.Graph;

namespace ThoughtTree.Client.App.Export;

internal sealed record ExportOpened(ItemId Item, FormatChoice? LastFormat, ExportWarning Warning) : ISheetOpened
{
    public static SheetName NameOfTheSheet { get; } = SheetName.Of("export");

    public SheetName Sheet => NameOfTheSheet;
}
