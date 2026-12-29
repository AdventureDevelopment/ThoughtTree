using System.Text.RegularExpressions;
using ThoughtTree.Client.App.Formats;
using ThoughtTree.Client.App.General;
using ThoughtTree.Client.App.Markdown;
using ThoughtTree.Client.App.Outline;

namespace ThoughtTree.Client.App.Import;

internal sealed partial class ImportReport
{
    private const int MostNamed = 50;

    private const string Bullet = "- ";

    private readonly IImportTexts texts;
    private readonly List<string> paragraphs = [];

    private ImportReport(IImportTexts texts)
    {
        this.texts = texts;
    }

    public static ReadableItem On(ImportPlan plan, int depth, IImportTexts texts)
    {
        var report = new ImportReport(texts);
        report.Tell(texts.From(new ChosenFileName(AsPlainText(ShortTitle.Shorten(plan.Source.File.Text)))));
        report.TellDamage(plan);
        report.TellEach(texts.LeftOut, plan.LeftOut, kind => texts.LeftOutKind(new DetailKind(AsPlainText(kind.Kind.Text)), kind.Items));
        report.TellEach(texts.Divided, plan.Divided, report.LineOf);
        report.TellEach(texts.Listed(new ItemCount(plan.Listed.Sum(branch => branch.Items.Value))), plan.Listed, branch => texts.ListedIn(AsPlainText(branch.Title), branch.Items));
        return new ReadableItem(depth, texts.ReportTitle.Text, string.Join("\n\n", report.paragraphs));
    }

    [GeneratedRegex(@"[\\`*_~\[\]<>#|!]")]
    private static partial Regex MarkdownSigns();

    private static string AsPlainText(string text) => MarkdownSigns().Replace(text, @"\$0");

    private static TitleText AsPlainText(TitleText title) => new(AsPlainText(title.Text));

    private NoteText LineOf(DividedText divided) => divided.Text switch
    {
        LongText.Title => this.texts.DividedTitle(AsPlainText(divided.Title), divided.Parts),
        LongText.Note => this.texts.DividedNote(AsPlainText(divided.Title), divided.Parts),
    };

    private void Tell(NoteText paragraph) => this.paragraphs.Add(paragraph.Text);

    private void TellDamage(ImportPlan plan)
    {
        switch (plan.Completeness)
        {
            case Completeness.Damaged:
                this.Tell(this.texts.Damaged(plan.ItemsRead));
                break;
            case Completeness.Whole:
                break;
        }
    }

    private void TellEach<TEntry>(NoteText introduction, IReadOnlyList<TEntry> entries, Func<TEntry, NoteText> lineOf)
    {
        if (entries.Count == 0)
        {
            return;
        }

        this.Tell(introduction);
        var lines = entries.Take(MostNamed).Select(lineOf);
        var all = entries.Count > MostNamed ? lines.Append(this.texts.AndMore(new ItemCount(entries.Count - MostNamed))) : lines;
        this.paragraphs.Add(string.Join(NoteLines.Break, all.Select(line => Bullet + line.Text)));
    }
}
