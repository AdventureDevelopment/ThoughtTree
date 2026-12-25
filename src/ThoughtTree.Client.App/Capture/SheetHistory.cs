namespace ThoughtTree.Client.App.Capture;

public static class SheetHistory
{
    public static HistoryStep Step(HistoryEntry shown, HistoryEntry current) => (shown, current) switch
    {
        (HistoryEntry.CaptureSheet, HistoryEntry.Page) => HistoryStep.AddCaptureSheetEntry,
        (HistoryEntry.PageSheet, HistoryEntry.Page) => HistoryStep.AddPageSheetEntry,
        (HistoryEntry.Page, HistoryEntry.CaptureSheet or HistoryEntry.PageSheet) => HistoryStep.StepBack,
        (HistoryEntry.Page, HistoryEntry.Page) => HistoryStep.Stay,
        (HistoryEntry.CaptureSheet or HistoryEntry.PageSheet, HistoryEntry.CaptureSheet or HistoryEntry.PageSheet) => HistoryStep.Stay,
    };

    internal static SheetArrival Arrive(HistoryEntry shown, HistoryEntry arrivedAt) => (shown, arrivedAt) switch
    {
        (HistoryEntry.CaptureSheet, HistoryEntry.Page) => SheetArrival.CloseCaptureSheet,
        (HistoryEntry.PageSheet, HistoryEntry.Page) => SheetArrival.ClosePageSheet,
        (HistoryEntry.Page, HistoryEntry.CaptureSheet) => SheetArrival.OpenCaptureSheet,
        (HistoryEntry.Page, HistoryEntry.Page or HistoryEntry.PageSheet) => SheetArrival.Stay,
        (HistoryEntry.CaptureSheet or HistoryEntry.PageSheet, HistoryEntry.CaptureSheet or HistoryEntry.PageSheet) => SheetArrival.Stay,
    };
}
