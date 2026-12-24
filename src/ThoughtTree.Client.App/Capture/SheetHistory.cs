namespace ThoughtTree.Client.App.Capture;

public static class SheetHistory
{
    public static HistoryStep Step(HistoryEntry shown, HistoryEntry current) => (shown, current) switch
    {
        (HistoryEntry.Sheet, HistoryEntry.Page) => HistoryStep.AddSheetEntry,
        (HistoryEntry.FileSheet, HistoryEntry.Page) => HistoryStep.AddFileSheetEntry,
        (HistoryEntry.Page, HistoryEntry.Sheet or HistoryEntry.FileSheet) => HistoryStep.StepBack,
        (HistoryEntry.Page, HistoryEntry.Page) => HistoryStep.Stay,
        (HistoryEntry.Sheet or HistoryEntry.FileSheet, HistoryEntry.Sheet or HistoryEntry.FileSheet) => HistoryStep.Stay,
    };

    internal static SheetArrival Arrive(HistoryEntry shown, HistoryEntry arrivedAt) => (shown, arrivedAt) switch
    {
        (HistoryEntry.Sheet, HistoryEntry.Page) => SheetArrival.CloseSheet,
        (HistoryEntry.FileSheet, HistoryEntry.Page) => SheetArrival.CloseFileSheet,
        (HistoryEntry.Page, HistoryEntry.Sheet) => SheetArrival.OpenSheet,
        (HistoryEntry.Page, HistoryEntry.Page or HistoryEntry.FileSheet) => SheetArrival.Stay,
        (HistoryEntry.Sheet or HistoryEntry.FileSheet, HistoryEntry.Sheet or HistoryEntry.FileSheet) => SheetArrival.Stay,
    };
}
