using System.Globalization;
using System.Text;
using System.Xml;

namespace ThoughtTree.Contracts.Export;

public static class OpmlDocument
{
    private const string Root = "opml";

    private const string OpmlVersion = "2.0";

    private const string Version = "version";

    private const string Prefix = "thoughttree";

    private const string Namespace = "urn:thoughttree:opml";

    private const string DocumentName = "document";

    private const string Head = "head";

    private const string HeadTitle = "title";

    private const string Body = "body";

    private const string Outline = "outline";

    private const string Text = "text";

    private const string Note = "_note";

    private const char Replacement = '\uFFFD';

    public static string Write(IReadOnlyList<ReadableItem> items)
    {
        using var text = new Utf8Text();
        using (var xml = XmlWriter.Create(text))
        {
            xml.WriteStartElement(Root);
            xml.WriteAttributeString(Version, OpmlVersion);
            xml.WriteAttributeString(Prefix, DocumentName, Namespace, DocumentVersion.Current);
            xml.WriteStartElement(Head);
            xml.WriteElementString(HeadTitle, Allowed(items.Count > 0 ? items[0].Title : ""));
            xml.WriteEndElement();
            xml.WriteStartElement(Body);
            WriteOutline(xml, items);
        }

        return text.ToString();
    }

    public static ReadDocument Read(string text)
    {
        using var input = new StringReader(text);
        using var xml = XmlReader.Create(input, new XmlReaderSettings { DtdProcessing = DtdProcessing.Ignore, XmlResolver = null });
        if (!StartsWithOpml(xml))
        {
            return new ReadDocument.NotOwn();
        }

        try
        {
            return DocumentVersion.Read(xml.GetAttribute(DocumentName, Namespace), () => new ReadDocument.Own(ItemsIn(xml)));
        }
        catch (XmlException damage)
        {
            return new ReadDocument.Damaged(damage.LineNumber);
        }
    }

    private static void WriteOutline(XmlWriter xml, IReadOnlyList<ReadableItem> items)
    {
        var open = 0;
        foreach (var item in items)
        {
            for (; open > item.Depth; open--)
            {
                xml.WriteEndElement();
            }

            xml.WriteStartElement(Outline);
            xml.WriteAttributeString(Text, Allowed(item.Title));
            if (item.Note.Length > 0)
            {
                xml.WriteAttributeString(Note, Allowed(item.Note));
            }

            open++;
        }
    }

    private static bool StartsWithOpml(XmlReader xml)
    {
        try
        {
            return xml.MoveToContent() == XmlNodeType.Element && xml.Name == Root;
        }
        catch (XmlException)
        {
            return false;
        }
    }

    private static List<ReadableItem> ItemsIn(XmlReader xml)
    {
        const int topLevel = 2;
        var items = new List<ReadableItem>();
        while (xml.Read())
        {
            if (xml.NodeType == XmlNodeType.Element && xml.Name == Outline)
            {
                items.Add(new ReadableItem(xml.Depth - topLevel, xml.GetAttribute(Text) ?? "", xml.GetAttribute(Note) ?? ""));
            }
        }

        return items;
    }

    private static string Allowed(string text)
    {
        var allowed = new StringBuilder(text.Length);
        for (var index = 0; index < text.Length; index++)
        {
            if (index + 1 < text.Length && char.IsSurrogatePair(text[index], text[index + 1]))
            {
                allowed.Append(text, index, 2);
                index++;
            }
            else
            {
                allowed.Append(XmlConvert.IsXmlChar(text[index]) ? text[index] : Replacement);
            }
        }

        return allowed.ToString();
    }

    private sealed class Utf8Text : StringWriter
    {
        public Utf8Text()
            : base(CultureInfo.InvariantCulture)
        {
        }

        public override Encoding Encoding => Encoding.UTF8;
    }
}
