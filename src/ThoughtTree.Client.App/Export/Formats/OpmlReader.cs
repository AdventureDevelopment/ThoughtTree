using System.Xml;

namespace ThoughtTree.Client.App.Export.Formats;

internal sealed class OpmlReader
{
    private const string Title = "title";

    private const string NamespaceDeclaration = "xmlns";

    private const string XmlDeclaration = "<?xml";

    private const string RootStart = "<" + OpmlDocument.Root;

    private const string CommentOrDocumentType = "<!";

    private static readonly XmlReaderSettings Settings = new() { DtdProcessing = DtdProcessing.Ignore, XmlResolver = null };

    private readonly XmlReader xml;
    private readonly List<ReadableItem> items = [];
    private readonly LeftOutDetails leftOut = new();
    private readonly Stack<int> openItems = [];
    private bool isInBody;
    private bool isDamaged;

    private OpmlReader(XmlReader xml)
    {
        this.xml = xml;
    }

    public static bool Recognises(string text)
    {
        var start = text.AsSpan().TrimStart();
        return start.StartsWith(XmlDeclaration, StringComparison.Ordinal)
            || start.StartsWith(RootStart, StringComparison.Ordinal)
            || (start.StartsWith(CommentOrDocumentType, StringComparison.Ordinal) && HasOpmlRoot(text));
    }

    public static IEnumerable<ReadDocument?> Reading(string text)
    {
        using var input = new StringReader(text.TrimStart());
        using var xml = XmlReader.Create(input, Settings);
        var reader = new OpmlReader(xml);
        foreach (var step in reader.Reading())
        {
            yield return step;
        }
    }

    private static bool HasOpmlRoot(string text)
    {
        using var input = new StringReader(text.TrimStart());
        using var xml = XmlReader.Create(input, Settings);
        return new OpmlReader(xml).MovesToRoot() && xml.Name == OpmlDocument.Root;
    }

    private IEnumerable<ReadDocument?> Reading()
    {
        if (!this.MovesToRoot())
        {
            return [new ReadDocument.Damaged([], [])];
        }

        return this.xml.Name == OpmlDocument.Root
            ? DocumentVersion.Reading(this.xml.GetAttribute(OpmlDocument.DocumentName, OpmlDocument.Namespace), this.ReadingItems, this.ReadingItems)
            : [new ReadDocument.NeitherFormat()];
    }

    private bool MovesToRoot()
    {
        try
        {
            return this.xml.MoveToContent() == XmlNodeType.Element;
        }
        catch (XmlException)
        {
            return false;
        }
    }

    private IEnumerable<ReadDocument?> ReadingItems()
    {
        for (var parts = 1; this.MovesOn(); parts++)
        {
            this.ReadPart();
            if (this.items.Count > DocumentBounds.MostItems)
            {
                yield return new ReadDocument.BeyondDevice(DocumentBound.Items);
                yield break;
            }

            if (parts % ReadableDocument.PartsPerStep == 0)
            {
                yield return null;
            }
        }

        yield return this.Finished();
    }

    private ReadDocument Finished()
    {
        if (this.isDamaged)
        {
            return new ReadDocument.Damaged(this.items, this.leftOut.Counted);
        }

        return this.items.Count == 0 ? new ReadDocument.Empty() : new ReadDocument.Outline(this.items, "", this.leftOut.Counted);
    }

    private bool MovesOn()
    {
        try
        {
            return this.xml.Read();
        }
        catch (XmlException)
        {
            this.isDamaged = true;
            return false;
        }
    }

    private void ReadPart()
    {
        switch (this.xml.NodeType)
        {
            case XmlNodeType.Element when this.xml is { Depth: 1, Name: OpmlDocument.Body }:
                this.isInBody = !this.xml.IsEmptyElement;
                break;
            case XmlNodeType.EndElement when this.xml is { Depth: 1, Name: OpmlDocument.Body }:
                this.isInBody = false;
                break;
            case XmlNodeType.Element when this.isInBody && this.xml.Name == OpmlDocument.Outline:
                this.ReadOutline();
                break;
            case XmlNodeType.EndElement when this.isInBody && this.xml.Name == OpmlDocument.Outline:
                this.openItems.Pop();
                break;
            case XmlNodeType.Element when this.openItems.TryPeek(out var owner):
                this.leftOut.Add(this.xml.Name, owner);
                break;
        }
    }

    private void ReadOutline()
    {
        var text = this.xml.GetAttribute(OpmlDocument.Text);
        var item = this.items.Count;
        this.items.Add(new ReadableItem(this.openItems.Count, text ?? this.xml.GetAttribute(Title) ?? "", this.xml.GetAttribute(OpmlDocument.Note) ?? ""));
        if (!this.xml.IsEmptyElement)
        {
            this.openItems.Push(item);
        }

        while (this.xml.MoveToNextAttribute())
        {
            if (!this.IsTaken(text))
            {
                this.leftOut.Add(this.xml.Name, item);
            }
        }

        this.xml.MoveToElement();
    }

    private bool IsTaken(string? text) => this.xml.Name switch
    {
        OpmlDocument.Text or OpmlDocument.Note => true,
        Title => text is null || text == this.xml.Value,
        _ => this.xml.Prefix == NamespaceDeclaration || this.xml.Name == NamespaceDeclaration,
    };
}
