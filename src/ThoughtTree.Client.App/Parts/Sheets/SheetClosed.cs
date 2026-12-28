using ThoughtTree.Client.App.General;

namespace ThoughtTree.Client.App.Parts.Sheets;

internal sealed record SheetClosed(SheetName Sheet) : ISheetDone;
