using ThoughtTree.Client.App.Diagnostics;

namespace ThoughtTree.Client.Adapters;

public sealed record BrowserOpening(double OpenedAgo, double? FirstAnswer, double? FilesFetched, bool? AnyFromNetwork, bool? AnyFromCache)
{
    public PageOpening ToPageOpening() => new(
        TimeSpan.FromMilliseconds(this.OpenedAgo),
        this.FirstAnswer is { } answered ? TimeSpan.FromMilliseconds(answered) : null,
        this.FilesFetched is { } fetched ? new FetchedFiles(TimeSpan.FromMilliseconds(fetched), this.Source()) : null);

    private FileSource Source() => (this.AnyFromNetwork, this.AnyFromCache) switch
    {
        (true, true) => FileSource.Both,
        (true, false) => FileSource.Network,
        (false, true) => FileSource.Cache,
        _ => FileSource.Unknown,
    };
}
