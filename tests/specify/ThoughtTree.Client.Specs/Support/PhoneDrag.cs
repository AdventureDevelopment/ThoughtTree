using System.Text.Json;
using Microsoft.Playwright;
using ThoughtTree.Client.Outline;

namespace ThoughtTree.Client.Specs.Support;

public sealed class PhoneDrag
{
    private const string TouchEvent = "Input.dispatchTouchEvent";

    private const string TouchStart = "touchStart";

    private const string TouchMove = "touchMove";

    private const string TouchEnd = "touchEnd";

    private const string NoFingerDown = "No finger is on the screen.";

    private const string NodeIdField = "nodeId";

    private const string FingerMoveEvent = "touchmove";

    private const int SwipeSteps = 6;

    private const double SwipeStep = 30;

    private const double EdgeDistance = 8;

    private const double TrembleDistance = 3;

    private const string RecentEventsHeading = "Recent drag events in the page (time, event):\n";

    private static readonly TimeSpan PastTheHoldTime = TimeSpan.FromMilliseconds(600);

    private static readonly TimeSpan PastTheRestTime = TimeSpan.FromMilliseconds(700);

    private static readonly JsonSerializerOptions WebNames = new(JsonSerializerDefaults.Web);

    private static readonly DragRowLook Lifted = new() { IsFaint = true };

    private static readonly DragRowLook LandingAbove = new() { ShowsLineAbove = true };

    private static readonly DragRowLook LandingInside = new() { IsFramed = true };

    private static readonly DragRowLook LandingBelow = new() { ShowsLineBelow = true };

    private static readonly DragRowLook Unmarked = new();

    private readonly PageCore core;

    private ICDPSession? touchscreen;

    private Finger? finger;

    internal PhoneDrag(PageCore core) => this.core = core;


    public async Task HoldAsync(string title)
    {
        await this.WaitUntilARowCanBeDraggedAsync();
        await this.WatchTheDragAsync();
        var points = await this.PointsOfAsync(title);
        await this.core.WhileThePageClockStandsAsync(PastTheHoldTime, async () => await this.TouchAsync(TouchStart, new Finger(points.X, points.Middle)));
        await this.core.LookUntilAsync(() => this.LookOfDragRowAsync(title), Lifted);
    }

    public async Task HoldWithATremblingFingerAsync(string title)
    {
        await this.WaitUntilARowCanBeDraggedAsync();
        await this.WatchTheDragAsync();
        var points = await this.PointsOfAsync(title);
        await this.core.WhileThePageClockStandsAsync(PastTheHoldTime, async () =>
        {
            await this.TouchAsync(TouchStart, new Finger(points.X, points.Middle));
            await this.TouchAsync(TouchMove, new Finger(points.X + TrembleDistance, points.Middle + TrembleDistance));
            await this.TouchAsync(TouchMove, new Finger(points.X, points.Middle));
        });
        await this.core.LookUntilAsync(() => this.LookOfDragRowAsync(title), Lifted);
    }

    public async Task DragInStepsToMiddleOfAsync(string title) => await this.DragInStepsToAsync(title, points => points.Middle);

    public async Task DragInStepsToBottomOfAsync(string title) => await this.DragInStepsToAsync(title, points => points.Bottom);

    public async Task DragToTopOfAsync(string title) => await this.DragToAsync(title, points => points.Top);

    public async Task DragToMiddleOfAsync(string title) => await this.DragToAsync(title, points => points.Middle);

    public async Task DragToBottomOfAsync(string title) => await this.DragToAsync(title, points => points.Bottom);

    public async Task RestInTheMiddleOfAsync(string title)
    {
        var points = await this.PointsOfAsync(title);
        await this.core.WhileThePageClockStandsAsync(PastTheRestTime, async () => await this.TouchAsync(TouchMove, new Finger(points.X, points.Middle)));
        await this.core.WaitForNextFrameAsync();
    }

    public async Task LetGoAsync()
    {
        await this.TouchAsync(TouchEnd, null);
        await this.core.WaitForNextFrameAsync();
    }

    public async Task SwipeUpFromAndKeepTheFingerDownAsync(string title)
    {
        await this.WaitUntilARowCanBeDraggedAsync();
        var points = await this.PointsOfAsync(title);
        await this.core.WhileThePageClockStandsAsync(PastTheHoldTime, async () =>
        {
            await this.TouchAsync(TouchStart, new Finger(points.X, points.Middle));
            for (var step = 1; step <= SwipeSteps; step++)
            {
                await this.TouchAsync(TouchMove, new Finger(points.X, points.Middle - (step * SwipeStep)));
            }
        });
        await this.core.WaitForNextFrameAsync();
    }

    public async Task SwipeAndRestTheFingerAsync()
    {
        var page = await PageCore.BoxOfAsync(this.core.Page.GetByTestId(TestIds.Screen));
        var (across, down) = (page.X + (page.Width / 2), page.Y + (page.Height / 2));
        await this.TouchAsync(TouchStart, new Finger(across, down));
        for (var step = 1; step <= SwipeSteps; step++)
        {
            await this.TouchAsync(TouchMove, new Finger(across, down - (step * SwipeStep)));
        }

        await this.core.Page.EvaluateAsync(OutlinePageScripts.LetScrollingEnd);
        await this.TouchAsync(TouchEnd, null);
        await this.core.WaitForNextFrameAsync();
    }

    public async Task HoldWithTheMouseAsync(string title)
    {
        await this.WaitUntilARowCanBeDraggedAsync();
        await this.WatchTheDragAsync();
        var points = await this.PointsOfAsync(title);
        await this.core.Page.Mouse.MoveAsync((float)points.X, (float)points.Middle);
        await this.core.WhileThePageClockStandsAsync(PastTheHoldTime, async () => await this.core.Page.Mouse.DownAsync());
        await this.core.LookUntilAsync(() => this.LookOfDragRowAsync(title), Lifted);
    }

    public async Task DragTheMouseToMiddleOfAsync(string title)
    {
        var points = await this.PointsOfAsync(title);
        await this.core.Page.Mouse.MoveAsync((float)points.X, (float)points.Middle, new() { Steps = SwipeSteps });
        await this.core.WaitForNextFrameAsync();
    }

    public async Task ReleaseTheMouseAsync()
    {
        await this.core.Page.Mouse.UpAsync();
        await this.core.WaitForNextFrameAsync();
    }

    public async Task<bool> SignalTheLongPressOnAsync(string title)
    {
        var cancelled = await this.core.Page.EvaluateAsync<bool?>(OutlinePageScripts.CancelsTheLongPress, new { ids = PageCore.OutlineIds, title });
        cancelled.ShouldNotBeNull(PageCore.NoItemWithTitle(title));
        return cancelled.Value;
    }

    public async Task ShouldShowLiftedAsync(string title)
    {
        await this.ShouldLookAsync(title, Lifted);
        var tintedNotSelected = new PageCore.SelectionMarks("", title);
        (await this.core.LookUntilAsync(this.core.SelectionMarksAsync, tintedNotSelected)).ShouldBe(tintedNotSelected);
        await Assertions.Expect(this.core.OwnNode(title).GetByTestId(TestIds.ItemMenuButton)).ToBeVisibleAsync();
    }

    public async Task ShouldShowUnmarkedAsync(string title) => await this.ShouldLookAsync(title, Unmarked);

    public async Task ShouldShowTheLandingPlaceAboveAsync(string title) => await this.ShouldLookAsync(title, LandingAbove);

    public async Task ShouldShowTheLandingPlaceInsideAsync(string title) => await this.ShouldLookAsync(title, LandingInside);

    public async Task ShouldShowTheLandingPlaceBelowAsync(string title) => await this.ShouldLookAsync(title, LandingBelow);

    public async Task DragOutsideTheOutlineAsync()
    {
        var name = await PageCore.BoxOfAsync(this.core.Page.GetByTestId(TestIds.TreeName));
        await this.TouchAsync(TouchMove, new Finger(name.X + (name.Width / 2), name.Y + (name.Height / 2)));
        await this.core.WaitForNextFrameAsync();
    }

    public async Task DragToTheBottomEdgeOfTheOutlineAsync()
    {
        var outline = await PageCore.BoxOfAsync(this.core.Page.GetByTestId(TestIds.Outline));
        await this.TouchAsync(TouchMove, new Finger(outline.X + (outline.Width / 2), outline.Y + outline.Height - EdgeDistance));
        await this.core.WaitForNextFrameAsync();
    }

    public async Task OutlineShouldTakeTheFingerForScrollingAsync() =>
        (await this.core.LookUntilAsync(this.OutlineTakesTheFingerForScrollingAsync, true)).ShouldBeTrue();

    public async Task OutlineShouldNotTakeTheFingerForScrollingAsync() =>
        (await this.core.LookUntilAsync(this.OutlineTakesTheFingerForScrollingAsync, false)).ShouldBeFalse();

    public async Task ShouldNotHaveScrolledTheOutlineAsync() => (await this.core.OutlineScrollOffsetAsync()).ShouldBe(0);

    public async Task ShouldHaveScrolledTheOutlineAsync() => (await this.core.OutlineScrollOffsetAsync()).ShouldBeGreaterThan(0);

    public async Task ShouldScrollTheOutlineAsync() =>
        (await this.core.LookUntilAsync(async () => await this.core.OutlineScrollOffsetAsync() > 0, true)).ShouldBeTrue();

    public async Task OutlineShouldBeAbleToKeepTheFingerAsync() =>
        (await this.core.LookUntilAsync(this.OutlineCanKeepTheFingerAsync, true)).ShouldBeTrue();

    public async Task PageShouldPullToRefreshAsync() =>
        (await this.core.LookUntilAsync(this.PagePullsToRefreshAsync, true)).ShouldBeTrue();

    public async Task PageShouldNotPullToRefreshAsync() =>
        (await this.core.LookUntilAsync(this.PagePullsToRefreshAsync, false)).ShouldBeFalse();

    internal async Task LetGoOfTheTouchscreenAsync()
    {
        if (this.touchscreen is { } session)
        {
            await session.DetachAsync();
        }
    }

    private async Task<bool> OutlineTakesTheFingerForScrollingAsync() =>
        await this.core.Page.GetByTestId(TestIds.Outline).EvaluateAsync<bool>(OutlinePageScripts.TakesTheFingerForScrolling);

    private async Task<bool> OutlineCanKeepTheFingerAsync() =>
        (await this.ListenersOfTheOutlineAsync()).Any(listener => listener.Type == FingerMoveEvent && !listener.Passive);

    private async Task<bool> PagePullsToRefreshAsync() =>
        await this.core.Page.EvaluateAsync<bool>(OutlinePageScripts.PullsToRefresh);

    private async Task ShouldLookAsync(string title, DragRowLook expected)
    {
        var seen = await this.core.LookUntilAsync(() => this.LookOfDragRowAsync(title), expected);
        if (seen != expected)
        {
            seen.ShouldBe(expected, RecentEventsHeading + await this.core.Page.EvaluateAsync<string>(OutlinePageScripts.RecentDragEvents));
        }
    }

    private async Task WaitUntilARowCanBeDraggedAsync() => await this.OutlineShouldBeAbleToKeepTheFingerAsync();

    private async Task WatchTheDragAsync() => await this.core.Page.EvaluateAsync(OutlinePageScripts.WatchTheDrag);

    private async Task DragToAsync(string title, Func<RowPoints, double> height)
    {
        var points = await this.PointsOfAsync(title);
        await this.TouchAsync(TouchMove, new Finger(points.X, height(points)));
        await this.core.WaitForNextFrameAsync();
    }

    private async Task DragInStepsToAsync(string title, Func<RowPoints, double> height)
    {
        var from = this.finger ?? throw new InvalidOperationException(NoFingerDown);
        var points = await this.PointsOfAsync(title);
        for (var step = 1; step <= SwipeSteps; step++)
        {
            var share = (double)step / SwipeSteps;
            await this.TouchAsync(TouchMove, new Finger(from.FromLeft + ((points.X - from.FromLeft) * share), from.FromTop + ((height(points) - from.FromTop) * share)));
        }

        await this.core.WaitForNextFrameAsync();
    }

    private async Task TouchAsync(string type, Finger? touched)
    {
        this.finger = touched;
        object[] points = touched is { } point ? [new Dictionary<string, object> { ["x"] = point.FromLeft, ["y"] = point.FromTop }] : [];
        var session = await this.TouchscreenAsync();
        await session.SendAsync(TouchEvent, new Dictionary<string, object> { ["type"] = type, ["touchPoints"] = points });
    }

    private async Task<ICDPSession> TouchscreenAsync() =>
        this.touchscreen ??= await this.core.Page.Context.NewCDPSessionAsync(this.core.Page);

    private async Task<IReadOnlyList<PageListener>> ListenersOfTheOutlineAsync()
    {
        var session = await this.TouchscreenAsync();
        var document = await AskAsync<DocumentAnswer>(session, "DOM.getDocument", []);
        var outline = await AskAsync<NodeAnswer>(session, "DOM.querySelector", new() { [NodeIdField] = document.Root.NodeId, ["selector"] = $"[data-testid='{TestIds.Outline}']" });
        var resolved = await AskAsync<ResolvedNodeAnswer>(session, "DOM.resolveNode", new() { [NodeIdField] = outline.NodeId });
        var listened = await AskAsync<ListenersAnswer>(session, "DOMDebugger.getEventListeners", new() { ["objectId"] = resolved.Object.ObjectId });
        return listened.Listeners;
    }

    private static async Task<TAnswer> AskAsync<TAnswer>(ICDPSession session, string method, Dictionary<string, object> arguments)
    {
        var answer = await session.SendAsync(method, arguments) ?? throw new InvalidOperationException(method);
        return answer.Deserialize<TAnswer>(WebNames) ?? throw new InvalidOperationException(method);
    }

    private async Task<RowPoints> PointsOfAsync(string title)
    {
        var points = await this.core.Page.EvaluateAsync<RowPoints?>(OutlinePageScripts.PointsOfRow, new { ids = PageCore.OutlineIds, title });
        points.ShouldNotBeNull(PageCore.NoItemWithTitle(title));
        return points;
    }

    private async Task<DragRowLook?> LookOfDragRowAsync(string title) =>
        await this.core.Page.EvaluateAsync<DragRowLook?>(OutlinePageScripts.LookOfDragRow, new { ids = PageCore.OutlineIds, title });

    private sealed record Finger(double FromLeft, double FromTop);

    private sealed record DocumentAnswer(NodeAnswer Root);

    private sealed record NodeAnswer(int NodeId);

    private sealed record ResolvedNodeAnswer(RemoteObject Object);

    private sealed record RemoteObject(string ObjectId);

    private sealed record ListenersAnswer(IReadOnlyList<PageListener> Listeners);

    private sealed record PageListener(string Type, bool Passive);

    private sealed record RowPoints
    {
        public double X { get; init; }

        public double Top { get; init; }

        public double Middle { get; init; }

        public double Bottom { get; init; }
    }

    private sealed record DragRowLook
    {
        public bool IsFaint { get; init; }

        public bool ShowsLineAbove { get; init; }

        public bool IsFramed { get; init; }

        public bool ShowsLineBelow { get; init; }
    }
}
