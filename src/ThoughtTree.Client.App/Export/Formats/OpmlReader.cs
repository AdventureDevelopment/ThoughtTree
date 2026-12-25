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
    private Section section = Section.OutsideTheBody;

    private OpmlReader(XmlReader xml)
    {
        this.xml = xml;
    }

    private enum Section
    {
        OutsideTheBody,
        Body,
    }

    private enum Move
    {
        ToAPart,
        ToTheEnd,
        IntoDamage,
    }

    public override RecognisedFormat Format => RecognisedFormat.Opml;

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
            switch (this.MoveOn())
            {
                case Move.ToAPart:
                    this.ReadPart();
                    break;
                case Move.ToTheEnd:
                    this.Finish(this.items.Count == 0 ? new ReadDocument.Empty() : new ReadDocument.Outline(this.items, "", this.leftOut.Counted));
                    return;
                case Move.IntoDamage:
                    this.Finish(new ReadDocument.Damaged(this.items, this.leftOut.Counted));
                    return;
            }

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

    private Move MoveOn()
    {
        try
        {
            return this.xml.Read() ? Move.ToAPart : Move.ToTheEnd;
        }
        catch (XmlException)
        {
            return Move.IntoDamage;
        }
    }

    private void ReadPart()
    {
        switch (this.xml.NodeType)
        {
            case XmlNodeType.Element when this.xml is { Depth: 1, Name: OpmlDocument.Body }:
                this.section = this.xml.IsEmptyElement ? Section.OutsideTheBody : Section.Body;
                break;
            case XmlNodeType.EndElement when this.xml is { Depth: 1, Name: OpmlDocument.Body }:
                this.section = Section.OutsideTheBody;
                break;
            case XmlNodeType.Element when this.section is Section.Body && this.xml.Name == OpmlDocument.Outline:
                this.ReadOutline();
                break;
            case XmlNodeType.EndElement when this.section is Section.Body && this.xml.Name == OpmlDocument.Outline:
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
