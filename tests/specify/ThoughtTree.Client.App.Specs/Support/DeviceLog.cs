using ThoughtTree.Client.App.Diagnostics;
using ThoughtTree.Client.App.Outline;
using ThoughtTree.Testing.Diagnostics;
using ThoughtTree.Testing.Outline;

namespace ThoughtTree.Client.App.Specs.Support;

public sealed partial class Device
{
    private static readonly TimeSpan Beat = TimeSpan.FromMilliseconds(250);

    private readonly AppLog log;
    private readonly PageLog reports;
    private readonly AppLogControls controls;
    private readonly FakeLogStore logStore;
    private readonly FakePageReports page;
    private Task starting = Task.CompletedTask;

    public AppLogSheet? AppLogSheet => this.screen.AppLogSheet;

    public string ShownLog => (this.screen.AppLogSheet ?? throw new InvalidOperationException("The app log is not open.")).Text.Text;

    public string Log => this.log.ToText().Text;

    public IReadOnlyList<string> LogLines => this.Log.Split('\n');

    public IReadOnlyList<string> LinesWithoutTime => [.. this.LogLines.Skip(1).Where(line => line.Length > 0).Select(line => line.Split(' ', 2)[1])];

    public string StoredLog => this.logStore.Text;

    public LogKeeping LogKeeping => this.log.Keeping;

    public bool IsWatched => this.page.Watching is not null;

    public int LogWrites => this.logStore.Writes;

    public static Task<Device> InAPreviewAsync() => StartedAsync(AppPlace.Preview, new FakeLogStore());

    public static Task<Device> InAPreviewOpenedAsync(PageOpening opening) => StartedAsync(AppPlace.Preview, new FakeLogStore(), new FakePageReports(opening));

    public static Device InAPreviewStillReading(PageOpening opening)
    {
        var store = new FakeLogStore();
        store.HoldReading();
        var device = new Device(IndentedTree.Parse(""), AppPlace.Preview, store, new FakePageReports(opening));
        device.starting = device.StartTheLogAsync();
        device.page.Watching.ShouldNotBeNull();
        return device;
    }

    public static Task<Device> OnTheTestSiteAsync() => StartedAsync(AppPlace.TestSite, new FakeLogStore());

    public static Task<Device> InProductionAsync() => StartedAsync(AppPlace.Unknown, new FakeLogStore());

    public static Task<Device> InAPreviewThatKeepsNothingAsync()
    {
        var store = new FakeLogStore();
        store.Refuse();
        return StartedAsync(AppPlace.Preview, store);
    }

    public static Task<Device> InAPreviewWithAStoredPageAsync(string key, string text)
    {
        var store = new FakeLogStore();
        store.Put(key, text);
        return StartedAsync(AppPlace.Preview, store);
    }

    public static Task<Device> InProductionWithAStoredPageAsync(string key, string text)
    {
        var store = new FakeLogStore();
        store.Put(key, text);
        return StartedAsync(AppPlace.Unknown, store);
    }

    public async Task FinishReadingAsync()
    {
        this.logStore.FinishReading();
        await this.starting;
    }

    public Device ShowTheTree(TimeSpan sinceOpened, WhileOpening page) => this.Do(() => OneAfterTheOther(() => this.page.ShowTheTree(new FirstPicture(sinceOpened, page))));

    public Device ShowTheTreeUnseen() => this.Do(() => OneAfterTheOther(() => this.page.ShowTheTree(null)));

    public Device StopKeepingTheLog() => this.Do(this.logStore.Refuse);

    public Task<Device> LoadAgainInAPreviewAsync() => StartedAsync(AppPlace.Preview, this.logStore);

    public Task<Device> LoadAgainAsync() => StartedAsync(AppPlace.Unknown, this.logStore);

    public Task<Device> OpenASecondTabAsync() => this.LoadAgainAsync();

    public Device HoldTheAnswersOfTheStore() => this.Do(this.logStore.HoldAnswers);

    public Device LetTheStoreAnswer() => this.Do(() => OneAfterTheOther(this.logStore.Answer));

    public Device OpenAppLog() => this.Do(() =>
    {
        this.ChooseInMore(MoreEntry.AppLog);
        _ = this.controls.OpenedSheetAsync();
    });

    public async Task<Device> SwitchTheLogAsync()
    {
        await this.controls.SwitchAsync();
        return this;
    }

    public Device ClearTheLog() => this.Do(this.controls.Clear);

    public Task<Device> CopyTheLogAsync() => this.CopyAsync(CopyOutcome.Copied);

    public Task<Device> LetTheBrowserRefuseTheCopyAsync() => this.CopyAsync(CopyOutcome.Refused);

    public Device TapOn(string part, Action<Device> action, int? row = null) => this.Use(TapAt(part) with { Row = row is { } number ? new RowNumber(number) : null }, action);

    public Device TapLateOn(string part, TimeSpan late, Action<Device> action) => this.Use(TapAt(part) with { Waited = late }, action);

    public Device HoldKeyOn(string part, int repeats, Action<Device> action)
    {
        var key = TapAt(part) with { Kind = InputKind.Key };
        this.Use(key, action);
        for (var repeat = 1; repeat <= repeats; repeat++)
        {
            this.Wait(TimeSpan.FromMilliseconds(50));
            this.Use(key with { Repeat = KeyRepeat.Held, Waited = TimeSpan.FromMilliseconds(100 * repeat) }, action);
        }

        return this;
    }

    public async Task<Device> TapTheLogsSwitchAsync()
    {
        await this.page.Cause.WhileHandlingAsync(TapAt("sheet-option"), this.controls.SwitchAsync, this.reports.TappedWithoutEffect);
        return this;
    }

    public Device Draw() => this.Do(() => OneAfterTheOther(() =>
    {
        _ = this.OutlineWithInbox;
        this.page.Draw();
    }));

    public Device DrawAfter(TimeSpan painting)
    {
        this.Wait(painting);
        this.page.Painting = painting;
        return this.Draw();
    }

    public Device Report(Action<PageLog> report) => this.Do(() => report(this.reports));

    public Device Wait(TimeSpan time) => this.Do(() => this.clock.Advance(time));

    public Device StandStillFor(TimeSpan time) => this.Wait(Beat + time);

    public Device GoOnFor(int beats)
    {
        for (var beat = 0; beat < beats; beat++)
        {
            this.Wait(Beat);
        }

        return this;
    }

    private static async Task<Device> StartedAsync(AppPlace place, FakeLogStore store, FakePageReports? page = null)
    {
        var device = new Device(IndentedTree.Parse(""), place, store, page ?? new FakePageReports());
        _ = device.OutlineWithInbox;
        await device.StartTheLogAsync();
        return device;
    }

    private async Task<Device> CopyAsync(CopyOutcome outcome)
    {
        await this.controls.CopyAsync(() => Task.FromResult(outcome));
        return this;
    }

    private Task StartTheLogAsync() => this.controls.StartAsync(Task.CompletedTask);

    private static UserInput TapAt(string part) => new(InputKind.Tap, LogWord.Of(part), null, TimeSpan.Zero, KeyRepeat.First);

    private Device Use(UserInput input, Action<Device> action)
    {
        OneAfterTheOther(() => _ = this.page.Cause.WhileHandlingAsync(
            input,
            () =>
            {
                action(this);
                return Task.CompletedTask;
            },
            this.reports.TappedWithoutEffect));
        return this.Draw();
    }
}
