using ThoughtTree.Client.App.Outline;

namespace ThoughtTree.Client.App.Diagnostics;

internal static class OpeningLines
{
    private static readonly LogLine FirstAnswer = LogLine.Named(LogWord.Of("app.first-answer"));

    private static readonly LogLine FilesFetched = LogLine.Named(LogWord.Of("app.files-fetched"));

    private static readonly LogLine Started = LogLine.Named(LogWord.Of("app.started"));

    private static readonly LogLine TreeShown = LogLine.Named(LogWord.Of("app.tree-shown"));

    private static readonly LogWord Network = LogWord.Of(nameof(Network));

    private static readonly LogWord Cache = LogWord.Of(nameof(Cache));

    private static readonly LogWord Both = LogWord.Of(nameof(Both));

    private static readonly LogWord InTheBackground = LogWord.Of(nameof(InTheBackground));

    public static IEnumerable<EarlyLine> Of(PageOpening opening, TimeSpan started)
    {
        if (opening.FirstAnswer is { } answered)
        {
            yield return new EarlyLine(answered, FirstAnswer);
        }

        if (opening.Files is { } files)
        {
            yield return new EarlyLine(files.At, Fetched(files.Source));
        }

        yield return new EarlyLine(started, Started);
    }

    public static LogLine Shown(ItemCount rows, WhileOpening page)
    {
        var line = TreeShown.With(LogKeys.Rows, rows);
        return page switch
        {
            WhileOpening.InView => line,
            WhileOpening.InTheBackground => line.With(LogKeys.Opened, InTheBackground),
        };
    }

    private static LogLine Fetched(FileSource source) => source switch
    {
        FileSource.Unknown => FilesFetched,
        FileSource.Network => FilesFetched.With(LogKeys.From, Network),
        FileSource.Cache => FilesFetched.With(LogKeys.From, Cache),
        FileSource.Both => FilesFetched.With(LogKeys.From, Both),
    };
}
