using System.Text;
using ThoughtTree.Client.App.Export.Formats;
using ThoughtTree.Domain.Export;

namespace ThoughtTree.Client.App.Export;

internal static class FormatChoices
{
    public static FormatChoice Of(ExportFormat format) => format switch
    {
        ExportFormat.Markdown => FormatChoice.Markdown,
        ExportFormat.Opml => FormatChoice.Opml,
    };

    public static ExportFormat ToFormat(this FormatChoice choice) => choice switch
    {
        FormatChoice.Markdown => ExportFormat.Markdown,
        FormatChoice.Opml => ExportFormat.Opml,
    };

    public static string Ending(this FormatChoice choice) => choice switch
    {
        FormatChoice.Markdown => ".md",
        FormatChoice.Opml => ".opml",
    };

    public static byte[] Written(this FormatChoice choice, IReadOnlyList<ReadableItem> branch) => Encoding.UTF8.GetBytes(choice switch
    {
        FormatChoice.Markdown => MarkdownDocument.Write(branch),
        FormatChoice.Opml => OpmlDocument.Write(branch),
    });
}
