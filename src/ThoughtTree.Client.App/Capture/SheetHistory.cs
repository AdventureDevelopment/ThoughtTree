namespace ThoughtTree.Client.App.Capture;

public static class SheetHistory
{
    public static HistoryStep Step(HistoryEntry shown, HistoryEntry current) => (shown, current) switch
    {
        (HistoryEntry.Sheet, HistoryEntry.Page) => HistoryStep.AddSheetEntry,
        (HistoryEntry.ExportSheet, HistoryEntry.Page) => HistoryStep.AddExportSheetEntry,
        (HistoryEntry.Page, HistoryEntry.Sheet or HistoryEntry.ExportSheet) => HistoryStep.StepBack,
        (HistoryEntry.Page, HistoryEntry.Page) => HistoryStep.Stay,
        (HistoryEntry.Sheet or HistoryEntry.ExportSheet, HistoryEntry.Sheet or HistoryEntry.ExportSheet) => HistoryStep.Stay,
    };

    internal static SheetArrival Arrive(HistoryEntry shown, HistoryEntry arrivedAt) => (shown, arrivedAt) switch
    {
        (HistoryEntry.Sheet, HistoryEntry.Page) => SheetArrival.CloseSheet,
        (HistoryEntry.ExportSheet, HistoryEntry.Page) => SheetArrival.CloseExportSheet,
        (HistoryEntry.Page, HistoryEntry.Sheet) => SheetArrival.OpenSheet,
        (HistoryEntry.Page, HistoryEntry.Page or HistoryEntry.ExportSheet) => SheetArrival.Stay,
        (HistoryEntry.Sheet or HistoryEntry.ExportSheet, HistoryEntry.Sheet or HistoryEntry.ExportSheet) => SheetArrival.Stay,
    };
}
