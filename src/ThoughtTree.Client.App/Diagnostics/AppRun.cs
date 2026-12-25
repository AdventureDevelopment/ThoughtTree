namespace ThoughtTree.Client.App.Diagnostics;

internal sealed class AppRun
{
    private const int HeadNumber = 0;

    private readonly List<LogBlock> blocks = [];
    private int lastNumber = HeadNumber;

    public AppRun(AppRunKey key) => this.Key = key;

    public AppRunKey Key { get; }

    public LogBlock Head { get; private set; } = new(HeadNumber);

    public int Count => this.Head.Count + this.blocks.Sum(block => block.Count);

    public IEnumerable<string> Lines => this.blocks.Prepend(this.Head).SelectMany(block => block.Lines);

    public static AppRun From(AppRunKey key, IEnumerable<KnownBlock> stored)
    {
        var run = new AppRun(key);
        foreach (var block in stored.Select(LogBlock.From).OrderBy(block => block.Number))
        {
            run.Take(block);
        }

        return run;
    }

    public LogBlock BlockForTheNextLine()
    {
        if (this.blocks is not [.., var last] || last.IsFull())
        {
            this.lastNumber++;
            last = new LogBlock(this.lastNumber);
            this.blocks.Add(last);
        }

        return last;
    }

    public LogBlock? TakeOutTheOldestBlock()
    {
        if (this.blocks is not [var oldest, ..])
        {
            return null;
        }

        this.blocks.RemoveAt(0);
        return oldest;
    }

    public void DropAllBlocks() => this.blocks.Clear();

    public StoredBlock Stored(LogBlock block) => new(this.KeyOf(block), block.ToText());

    public LogBlockKey KeyOf(LogBlock block) => LogBlockKey.Of(this.Key, block.Number);

    private void Take(LogBlock block)
    {
        if (block.Number == HeadNumber)
        {
            this.Head = block;
        }
        else
        {
            this.blocks.Add(block);
            this.lastNumber = block.Number;
        }
    }
}
