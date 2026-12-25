namespace ThoughtTree.Client.App.Diagnostics;

internal static class OpeningLines
{
    private static readonly LogLine GetFirstAnswer = LogLine.Of("page.get-first-answer");

    private static readonly LogLine FetchFiles = LogLine.Of("page.fetch-files");

    private static readonly LogLine StartApp = LogLine.Of("page.start-app");

    private static readonly LogLine ShowTree = LogLine.Of("tree.show");

    public static IEnumerable<EarlyLine> Of(PageOpening opening, TimeSpan started)
    {
        if (opening.FirstAnswer is { } answered)
        {
            yield return Early(answered, GetFirstAnswer);
        }

        if (opening.Files is { } files)
        {
            yield return Early(files.At, Fetched(files.Source));
        }

        yield return Early(started, StartApp);
    }

    public static LogLine Shown(LogCount rows, WhileOpening page)
    {
        var line = ShowTree.With(LogKeys.Rows, rows);
        return page switch
        {
            WhileOpening.InView => line,
            WhileOpening.InTheBackground => line.With(LogKeys.Opened, LogWord.OfCase(page)),
        };
    }

    private static EarlyLine Early(TimeSpan at, LogLine line) => new(at, LogActor.App, line, LogCount.One);

    private static LogLine Fetched(FileSource source) => source switch
    {
        FileSource.Unknown => FetchFiles,
        FileSource.Network or FileSource.Cache or FileSource.Both => FetchFiles.With(LogKeys.From, LogWord.OfCase(source)),
    };
}
