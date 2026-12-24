using System.Xml;

namespace ThoughtTree.Client.App.Export.Formats;

internal sealed class OpmlReader : DocumentReading
{
    private const string Title = "title";

    private const string NamespaceDeclaration = "xmlns";

    private const string XmlDeclaration = "<?xml";

    private const string RootStart = "<" + OpmlDocument.Root;

    private const string CommentOrDocumentType = "<!";

    private static readonly XmlReaderSettings Settings = new() { DtdProcessing = DtdProcessing.Ignore, XmlResolver = null, CloseInput = true };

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

    public static DocumentReading Reading(string text) => new OpmlReader(XmlOf(text));

    protected override void ReadStep()
    {
        if (this.xml.ReadState is ReadState.Initial && !this.StartsAsAKnownDocument())
        {
            return;
        }

        for (var part = 0; part < PartsPerStep; part++)
        {
            if (!this.MovesOn())
            {
                this.Finish(this.Document());
                return;
            }

            this.ReadPart();
            if (this.items.Count > DocumentBounds.MostItems)
            {
                this.Finish(new ReadDocument.BeyondDevice(DocumentBound.Items));
                return;
            }
        }
    }

    private static XmlReader XmlOf(string text) => XmlReader.Create(new StringReader(text.TrimStart()), Settings);

    private static bool HasOpmlRoot(string text)
    {
        using var xml = XmlOf(text);
        return new OpmlReader(xml).MovesToRoot() && xml.Name == OpmlDocument.Root;
    }

    private bool StartsAsAKnownDocument()
    {
        if (!this.MovesToRoot())
        {
            this.Finish(new ReadDocument.Damaged([], []));
            return false;
        }

        if (this.xml.Name != OpmlDocument.Root)
        {
            this.Finish(new ReadDocument.NeitherFormat());
            return false;
        }

        if (this.xml.GetAttribute(OpmlDocument.DocumentName, OpmlDocument.Namespace) is { } version && DocumentVersion.IsNewer(version))
        {
            this.Finish(new ReadDocument.NewerVersion());
            return false;
        }

        return true;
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

    private ReadDocument Document()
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
