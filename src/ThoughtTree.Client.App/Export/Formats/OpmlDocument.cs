using System.Globalization;
using System.Text;
using System.Xml;

namespace ThoughtTree.Client.App.Export.Formats;

internal static class OpmlDocument
{
    internal const string Root = "opml";

    internal const string Namespace = "urn:thoughttree:opml";

    internal const string DocumentName = "document";

    internal const string Body = "body";

    internal const string Outline = "outline";

    internal const string Text = "text";

    internal const string Note = "_note";

    private const string OpmlVersion = "2.0";

    private const string Version = "version";

    private const string Prefix = "thoughttree";

    private const string Head = "head";

    private const string HeadTitle = "title";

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

    public static ReadDocument Read(string text) => ReadableDocument.Result(Reading(text));

    internal static IEnumerable<ReadDocument?> Reading(string text) => OpmlReader.Reading(text);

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
