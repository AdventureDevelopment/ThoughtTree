using System.Globalization;
using System.Resources;
using System.Text;
using ThoughtTree.Client.App.Formatting;
using ThoughtTree.Client.App.Outline;
using ThoughtTree.Client.Diagnostics;
using ThoughtTree.Client.Export;
using ThoughtTree.Client.Import;
using ThoughtTree.Client.Layout;
using ThoughtTree.Client.Outline;
using ThoughtTree.Testing.Outline;

namespace ThoughtTree.Client.Specs.Support;

public static class Texts
{
    private const string LineBreak = "\n";

    private static readonly CultureInfo English = CultureInfo.GetCultureInfo("en");
    private static readonly ResourceManager Outline = new(typeof(OutlineTexts));
    private static readonly ResourceManager Export = new(typeof(ExportTexts));
    private static readonly ResourceManager Import = new(typeof(ImportTexts));
    private static readonly ResourceManager AppLog = new(typeof(AppLogTexts));
    private static readonly ResourceManager Sheet = new(typeof(SheetTexts));

    public static string Of(string key) => In(English, key);

    public static string In(CultureInfo language, string key) =>
        Outline.GetString(key, language) ?? throw new KeyNotFoundException(key);

    public static string OfExport(CultureInfo language, string key, params object[] values) =>
        string.Format(language, Export.GetString(key, language) ?? throw new KeyNotFoundException(key), values);

    public static string OfSheet(CultureInfo language, string key) => Sheet.GetString(key, language) ?? throw new KeyNotFoundException(key);

    public static string OfAppLog(CultureInfo language, string key) => AppLog.GetString(key, language) ?? throw new KeyNotFoundException(key);

    public static string OfImport(CultureInfo language, string key, params object[] values) =>
        string.Format(language, Import.GetString(key, language) ?? throw new KeyNotFoundException(key), values);

    public static string TutorialFollowedBy(string lines) => string.Join(LineBreak, OutlineText.Of(TutorialLines()), lines, InboxLine);

    public static string InboxLine => OutlineText.Of([new OutlineTextLine(0, Of(OutlineTexts.Inbox), false)]);

    public static string CapturedIntoTheInbox(int count) =>
        string.Format(English, CompositeFormat.Parse(Of(OutlineTexts.CapturedKeyOf(new ItemCount(count)))), count, Of(OutlineTexts.Inbox));

    public static string TutorialFirstLine => TutorialLines().First().Title;

    private static IEnumerable<OutlineTextLine> TutorialLines() =>
        IndentedTree.LinesOf(TutorialOnTheDevice.FixedTreeIn(English.Name)).Select(line => line with { Title = new TitleText(line.Title).WithoutMarkers().Text });
}
