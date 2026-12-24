using System.Globalization;
using System.Resources;
using System.Text;
using ThoughtTree.Client.App.Outline;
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
    private static readonly ResourceManager Sheet = new(typeof(SheetTexts));
    private static readonly ResourceManager Tutorial = new(typeof(TutorialTexts));

    public static string Of(string key) => In(English, key);

    public static string In(CultureInfo language, string key) =>
        Outline.GetString(key, language) ?? throw new KeyNotFoundException(key);

    public static string OfExport(CultureInfo language, string key, params object[] values) =>
        string.Format(language, Export.GetString(key, language) ?? throw new KeyNotFoundException(key), values);

    public static string OfSheet(CultureInfo language, string key) => Sheet.GetString(key, language) ?? throw new KeyNotFoundException(key);

    public static string OfImport(CultureInfo language, string key, params object[] values) =>
        string.Format(language, Import.GetString(key, language) ?? throw new KeyNotFoundException(key), values);

    public static string TutorialFollowedBy(string lines) => string.Join(LineBreak, OutlineText.Of(LinesOf(TutorialTree().TopLevelItems, 0)), lines, InboxLine);

    public static string InboxLine => OutlineText.Of([new OutlineTextLine(0, Of(OutlineTexts.Inbox), false)]);

    public static string CapturedIntoTheInbox(int count) =>
        string.Format(English, CompositeFormat.Parse(Of(OutlineTexts.CapturedKeyOf(new ItemCount(count)))), count, Of(OutlineTexts.Inbox));

    public static string TutorialFirstLine => TutorialTree().TopLevelItems[0].Title.Text;

    private static TutorialTree TutorialTree() => App.Outline.TutorialTree.Parse(Tutorial.GetString(TutorialTexts.Outline, English)!);

    private static IEnumerable<OutlineTextLine> LinesOf(IReadOnlyList<TutorialItem> items, int depth) =>
        items.SelectMany(item => LinesOf(item.Children, depth + 1).Prepend(new OutlineTextLine(depth, item.Title.Text, false)));
}
