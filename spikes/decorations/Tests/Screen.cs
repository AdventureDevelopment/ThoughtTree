using Contributions.App.Features.Focus;
using Contributions.App.Features.Outline;
using Contributions.App.Features.Search;
using Contributions.App.General;
using Contributions.App.Harness;
using Contributions.App.Parts.Bar;
using Contributions.App.Parts.Interaction;
using Contributions.Domain;
using Contributions.Shell;
using Fluxor;
using Microsoft.Extensions.DependencyInjection;

namespace Contributions.Tests;

/// The tree's log as the tests need it: it can fail.
public sealed class Log : ITreeLog
{
    private readonly Memory seed = new(null);

    public List<TreeEvent> Written { get; } = [];

    public bool Fails { get; set; }

    public IReadOnlyList<TreeEvent> Load() => this.seed.Load();

    public Task Append(IReadOnlyList<TreeEvent> events)
    {
        if (this.Fails)
        {
            throw new IOException("no space");
        }

        this.Written.AddRange(events);
        return Task.CompletedTask;
    }
}

/// The left pane without a browser: what its rows would show, and what a user can do.
public sealed class Screen
{
    private const PaneId Pane = PaneId.Left;

    private readonly IServiceProvider services;
    private readonly IDispatcher dispatcher;

    public Screen(string? without = null)
    {
        SynchronizationContext.SetSynchronizationContext(null);
        this.services = new ServiceCollection()
            .AddSingleton<ITreeLog>(this.Log)
            .AddSingleton<INames>(new Memory(null))
            .AddApp([.. AppEntries.Parts.Concat(AppEntries.Features).Where(entry => entry.Name != without)])
            .BuildServiceProvider().CreateScope().ServiceProvider.WithTree();
        this.dispatcher = this.services.GetRequiredService<IDispatcher>();
        this.services.GetRequiredService<IStore>().UnhandledException += (_, failed) => this.Failures.Add(failed.Exception.Message);
        this.services.GetRequiredService<IStore>().InitializeAsync();
    }

    public Log Log { get; } = new();

    public List<string> Failures { get; } = [];

    /// One line per row: indented by depth, ▸ when collapsed, [..] when written in, the highlight in *..*, then the marks.
    public string Rows => string.Join("\n", this.RowsOf(Pane));

    public Tree Tree => this.services.GetRequiredService<TreeStore>().Tree;

    public PaneOutline Outline => this.services.GetRequiredService<OutlineDisplay>().Of(Pane);

    public string? Heading => this.services.GetRequiredService<FocusDisplay>().Heading(Pane);

    public bool Offers(string command) => this.services.GetRequiredService<CommandBar>().For(Pane).Any(offer => offer.Name == command && offer.Available);

    public void Choose(string command) => this.services.GetRequiredService<CommandBar>().Choose(Pane, command);

    public void GoTo(string item) => this.dispatcher.Dispatch(new RowFocused(Pane, new RowKey(item)));

    public void TapFold(string item) => this.dispatcher.Dispatch(new FoldTapped(new RowKey(item)));

    public void Search(string words) => this.dispatcher.Dispatch(new SearchTyped(Pane, words));

    public void LeaveFocus() => this.dispatcher.Dispatch(new FocusLeft(Pane));

    public void OpenTitle(string item) => this.dispatcher.Dispatch(new TitleOpened(Pane, new RowKey(item), this.Tree.Find(new(item))!.Title));

    public void Type(string text) => this.dispatcher.Dispatch(new DraftTyped(text));

    public void Finish() => this.dispatcher.Dispatch(new WritingConfirmed());

    public void Drop() => this.dispatcher.Dispatch(new WritingEnded());

    public void Tap(string item, Look look)
    {
        var mark = this.Outline.Face(new RowKey(item)).Decorations.OfType<Mark>().Single(mark => mark.Look == look);
        this.dispatcher.Dispatch(new DecorationTapped(Pane, new RowKey(item), mark.By, mark.Text));
    }

    public void Elsewhere(params TreeEvent[] events) => this.services.GetRequiredService<TreeStore>().Write(_ => events);

    public IEnumerable<string> RowsOf(PaneId pane)
    {
        var outline = this.services.GetRequiredService<OutlineDisplay>().Of(pane);
        return outline.Rows.Select(row =>
        {
            var face = outline.Face(row.Key);
            var title = face.Standing is RowStanding.Written
                ? $"[{this.services.GetRequiredService<IState<InteractionState>>().Value.Draft!.Text}]"
                : string.Concat(Contributions.Shell.Features.Outline.TitleParts.Of(face).Select(part => part.Found ? $"*{part.Text}*" : part.Text));
            var marks = face.Decorations.OfType<Mark>().Select(mark => mark.Look switch { Look.EmptyCircle => " ○", Look.FullCircle => " ●", Look.Star => " ★", _ => $" #{mark.Text}" });
            return new string(' ', 2 * row.Depth) + (row.Fold is Fold.Collapsed ? "▸" : "") + (face.Decorations.OfType<WholeRow>().Any() ? $"~{title}" : title) + string.Concat(marks);
        });
    }
}
