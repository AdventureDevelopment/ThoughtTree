namespace ThoughtTree.Client.App.Diagnostics;

internal sealed class LogLoading
{
    private const int HeadNumber = 0;

    private readonly List<LogPage> pages = [];
    private int lastNumber = HeadNumber;

    public LogLoading(LoadingKey key) => this.Key = key;

    public LoadingKey Key { get; }

    public LogPage Head { get; private set; } = new(HeadNumber);

    public IReadOnlyList<LogPage> Pages => this.pages;

    public int Count => this.Head.Count + this.pages.Sum(page => page.Count);

    public IEnumerable<string> Lines => this.pages.Prepend(this.Head).SelectMany(page => page.Lines);

    public static LogLoading From(LoadingKey key, IEnumerable<StoredPage> stored)
    {
        var loading = new LogLoading(key);
        foreach (var page in stored.Select(LogPage.From).OrderBy(page => page.Number))
        {
            loading.Take(page);
        }

        return loading;
    }

    public LogPage PageForTheNextLine()
    {
        if (this.pages is not [.., var last] || last.IsFull())
        {
            this.lastNumber++;
            last = new LogPage(this.lastNumber);
            this.pages.Add(last);
        }

        return last;
    }

    public LogPage? TakeOutTheOldestPage()
    {
        if (this.pages is not [var oldest, ..])
        {
            return null;
        }

        this.pages.RemoveAt(0);
        return oldest;
    }

    public IReadOnlyList<LogPage> TakeOutAllPages()
    {
        LogPage[] taken = [.. this.pages];
        this.pages.Clear();
        return taken;
    }

    public void PutBack(IReadOnlyList<LogPage> taken) => this.pages.InsertRange(0, taken);

    public StoredPage Stored(LogPage page) => new(this.KeyOf(page), page.ToText());

    public LogPageKey KeyOf(LogPage page) => LogPageKey.Of(this.Key, page.Number);

    private void Take(LogPage page)
    {
        if (page.Number == HeadNumber)
        {
            this.Head = page;
        }
        else
        {
            this.pages.Add(page);
            this.lastNumber = page.Number;
        }
    }
}
