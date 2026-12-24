using System.Globalization;
using System.Resources;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using ThoughtTree.Client.App.Capture;
using ThoughtTree.Client.App.Focus;
using ThoughtTree.Client.App.Outline;
using ThoughtTree.Client.Outline;
using ThoughtTree.Testing;
using ThoughtTree.Testing.Outline;

namespace ThoughtTree.Client.Specs.Support;

public sealed class TutorialOnTheDevice
{
    private const string NoteMarker = "> ";

    private const string LanguageOfTheNeutralTexts = "en";

    private static readonly ResourceManager Texts = new(typeof(TutorialTexts));

    private static readonly TitleText Inbox = new("Inbox");

    private readonly OutlineScreen screen;

    private TutorialOnTheDevice(TreeStart start) => this.screen = new OutlineScreen(new SpecClock(), new CountingIds(), start);

    public static IReadOnlyList<string> Languages { get; } =
        CultureInfo.GetCultures(CultureTypes.AllCultures)
            .Where(culture => culture.Name.Length > 0 && Texts.GetResourceSet(culture, createIfNotExists: true, tryParents: false) is not null)
            .Select(culture => culture.Name)
            .Prepend(LanguageOfTheNeutralTexts)
            .ToList();

    public static TutorialOnTheDevice StartedIn(string language)
    {
        CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo(language);
        var factory = new ResourceManagerStringLocalizerFactory(Options.Create(new LocalizationOptions()), NullLoggerFactory.Instance);
        return new(new TreeStart(TutorialTexts.Tree(new StringLocalizer<TutorialTexts>(factory)), Inbox));
    }

    public static string FixedTreeIn(string language)
    {
        using var stream = typeof(TutorialOnTheDevice).Assembly.GetManifestResourceStream($"Tutorials/{language}") ?? throw new KeyNotFoundException($"No fixed tutorial tree for '{language}'.");
        using var reader = new StreamReader(stream);
        return reader.ReadToEnd().TrimEnd();
    }

    public string Tree()
    {
        this.screen.Choose(MoreEntry.ExpandAll);
        return string.Join('\n', this.LinesOf(this.screen.Nodes.Where(node => node.Title != Inbox).ToList(), 0));
    }

    private IEnumerable<string> LinesOf(IReadOnlyList<OutlineNode> nodes, int depth) => nodes.SelectMany(node => (string[])
    [
        OutlineText.Indented(depth, node.Title.Text),
        .. this.NoteLinesOf(node.Key).Select(line => OutlineText.Indented(depth, NoteMarker + line)),
        .. this.LinesOf(node.Children, depth + 1),
    ]);

    private string[] NoteLinesOf(NodeKey item)
    {
        this.screen.Tap(item);
        this.screen.FocusSelected(ScrollOffset.Top);
        var note = this.screen.Focus!.Note.Text;
        this.screen.Arrive(null, HistoryEntry.Page);
        this.screen.Cancel();
        return note.Length > 0 ? note.Split('\n') : [];
    }
}
