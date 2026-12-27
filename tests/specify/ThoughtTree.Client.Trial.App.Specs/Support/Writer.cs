using Fluxor;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Time.Testing;
using ThoughtTree.Client.Trial.App.Core;
using ThoughtTree.Client.Trial.App.Outline;
using ThoughtTree.Client.Trial.App.Parts.Logging;
using ThoughtTree.Client.Trial.App.Parts.Overlays;
using ThoughtTree.Client.Trial.Testing;

namespace ThoughtTree.Client.Trial.App.Specs.Support;

public sealed class Writer
{
    private const string LevelIndent = "  ";

    private static readonly Type[] OutlineParts = [typeof(SelectedItems), typeof(OutlineDisplay)];

    private static readonly Type[] OverlayParts = [typeof(OpenSheets), typeof(OverlaysDisplay)];

    private static readonly Type[] LogParts = [typeof(LogText), typeof(LogListener)];

    private readonly IServiceProvider services;

    private Writer(FakeOpenTree tree, IEnumerable<Type> parts)
    {
        this.Tree = tree;
        var collection = new ServiceCollection();
        collection.AddSingleton<IOpenTree>(tree).AddSingleton<IPage>(this.Page).AddSingleton<IClipboard>(this.Clipboard).AddSingleton<TimeProvider>(this.Clock);
        collection.AddFluxor(options => options.ScanTypes(typeof(OpenLine), [.. CoreParts.All.Skip(1), .. parts]));
        this.services = collection.BuildServiceProvider().CreateScope().ServiceProvider;
    }

    public FakeOpenTree Tree { get; }

    public FakePage Page { get; } = new();

    public FakeClipboard Clipboard { get; } = new();

    public FakeTimeProvider Clock { get; } = new();

    public List<Exception> Failures { get; } = [];

    public string Rows => string.Join('\n', this.Outline.Shown.Rows.SelectMany(this.LinesOf));

    public string Log => this.services.GetRequiredService<IState<LogText>>().Value.ToString();

    public LogCopy LogCopy => this.services.GetRequiredService<IState<LogText>>().Value.Copy;

    public SheetName? Sheet => this.services.GetRequiredService<OverlaysDisplay>().Shown.Sheet;

    public LineName Line => this.LineDisplay.Shown.Name;

    private OutlineDisplay Outline => this.services.GetRequiredService<OutlineDisplay>();

    private LineDisplay LineDisplay => this.services.GetRequiredService<LineDisplay>();

    public static Task<Writer> Of(string indentedTitles) => Start(FakeOpenTree.With(indentedTitles), [.. OutlineParts, .. OverlayParts, .. LogParts]);

    public static Task<Writer> WithoutTheLog(string indentedTitles) => Start(FakeOpenTree.With(indentedTitles), [.. OutlineParts, .. OverlayParts]);

    public void Tap(string title) => this.Tell(AllRows(this.Outline.Shown.Rows).Single(row => row.Title.Text == title).WhenTapped);

    public void Open(string title)
    {
        this.Tap(title);
        this.Tap(title);
    }

    public void Type(string text) => this.Tell(this.LineDisplay.Shown.WhenTyped(new DraftText(text)));

    public void PressEnter() => this.Type(this.LineDisplay.Shown.Draft.Text + "\n");

    public void PressEscape() => this.Tell(this.LineDisplay.Shown.WhenCancelled());

    public void Leave() => this.Tell(this.LineDisplay.Shown.WhenLeft());

    public void Tell(object anEvent) => this.services.GetRequiredService<IDispatcher>().Dispatch(anEvent);

    private static async Task<Writer> Start(FakeOpenTree tree, IEnumerable<Type> parts)
    {
        var writer = new Writer(tree, parts);
        var store = writer.services.GetRequiredService<IStore>();
        store.UnhandledException += (_, failed) => writer.Failures.Add(failed.Exception);
        await store.InitializeAsync();
        return writer;
    }

    private static IEnumerable<RowShown> AllRows(IEnumerable<RowShown> rows) => rows.SelectMany(row => AllRows(row.Rows).Prepend(row));

    private IEnumerable<string> LinesOf(RowShown row) => row.Rows.SelectMany(this.LinesOf).Prepend(
        string.Concat(Enumerable.Repeat(LevelIndent, row.Level.Number - 1)) + row.State switch
        {
            RowState.Plain => row.Title.Text,
            RowState.Selected => $"[{row.Title.Text}]",
            _ => $"{this.LineDisplay.Shown.Draft.Text}|",
        });
}
