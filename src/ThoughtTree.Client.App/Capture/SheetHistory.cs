namespace ThoughtTree.Client.App.Capture;

public static class SheetHistory
{
    public static HistoryStep Step(CaptureView? sheet, HistoryEntry current) => (sheet, current) switch
    {
        ({ }, HistoryEntry.Page) => HistoryStep.AddSheetEntry,
        ({ }, HistoryEntry.Sheet) => HistoryStep.Stay,
        (null, HistoryEntry.Page) => HistoryStep.Stay,
        (null, HistoryEntry.Sheet) => HistoryStep.StepBack,
    };
}
