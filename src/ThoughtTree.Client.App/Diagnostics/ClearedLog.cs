namespace ThoughtTree.Client.App.Diagnostics;

internal sealed record ClearedLog(DroppedLines Dropped, IReadOnlyList<LogLoading> Earlier, IReadOnlyList<LogPage> Pages)
{
    private IEnumerable<LogLoading> Loadings => this.Earlier.Prepend(this.Dropped.Shown);

    public IEnumerable<LogPageKey> KeysIn(LogLoading current) =>
        this.Loadings.SelectMany(loading => PagesOf(loading).Select(loading.KeyOf)).Concat(this.Pages.Select(current.KeyOf));

    public IEnumerable<StoredPage> StoredIn(LogLoading current) =>
        this.Loadings.SelectMany(loading => PagesOf(loading).Select(loading.Stored)).Concat(this.Pages.Select(current.Stored));

    private static IEnumerable<LogPage> PagesOf(LogLoading loading) => loading.Pages.Prepend(loading.Head);
}
