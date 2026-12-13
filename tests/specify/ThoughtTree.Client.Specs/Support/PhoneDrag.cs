using Microsoft.Playwright;
using ThoughtTree.Client.Outline;

namespace ThoughtTree.Client.Specs.Support;

public sealed partial class Phone
{
    private const string TouchEvent = "Input.dispatchTouchEvent";

    private const string TouchStart = "touchStart";

    private const string TouchMove = "touchMove";

    private const string TouchEnd = "touchEnd";

    private const int SwipeSteps = 6;

    private const double SwipeStep = 30;

    private const float LongerThanAHold = 800;

    private static readonly DragRowLook Lifted = new() { IsFaint = true };

    private static readonly DragRowLook LandingAbove = new() { ShowsLineAbove = true };

    private static readonly DragRowLook LandingInside = new() { IsFramed = true };

    private static readonly DragRowLook LandingBelow = new() { ShowsLineBelow = true };

    private static readonly DragRowLook Unmarked = new();

    private ICDPSession? touchscreen;

    public async Task HoldAsync(string title)
    {
        var points = await this.PointsOfAsync(title);
        await this.TouchAsync(TouchStart, new Finger(points.X, points.Middle));
        await this.LookUntilAsync(() => this.LookOfDragRowAsync(title), Lifted);
    }

    public async Task DragToTopOfAsync(string title) => await this.DragToAsync(title, points => points.Top);

    public async Task DragToMiddleOfAsync(string title) => await this.DragToAsync(title, points => points.Middle);

    public async Task DragToBottomOfAsync(string title) => await this.DragToAsync(title, points => points.Bottom);

    public async Task LetGoAsync()
    {
        await this.TouchAsync(TouchEnd, null);
        await this.WaitForNextFrameAsync();
    }

    public async Task SwipeUpFromAndKeepTheFingerDownAsync(string title)
    {
        var points = await this.PointsOfAsync(title);
        await this.TouchAsync(TouchStart, new Finger(points.X, points.Middle));
        for (var step = 1; step <= SwipeSteps; step++)
        {
            await this.TouchAsync(TouchMove, new Finger(points.X, points.Middle - (step * SwipeStep)));
        }

        await this.page.WaitForTimeoutAsync(LongerThanAHold);
    }

    public async Task HoldWithTheMouseAsync(string title)
    {
        var points = await this.PointsOfAsync(title);
        await this.page.Mouse.MoveAsync((float)points.X, (float)points.Middle);
        await this.page.Mouse.DownAsync();
        await this.LookUntilAsync(() => this.LookOfDragRowAsync(title), Lifted);
    }

    public async Task DragTheMouseToMiddleOfAsync(string title)
    {
        var points = await this.PointsOfAsync(title);
        await this.page.Mouse.MoveAsync((float)points.X, (float)points.Middle, new() { Steps = SwipeSteps });
        await this.WaitForNextFrameAsync();
    }

    public async Task ReleaseTheMouseAsync()
    {
        await this.page.Mouse.UpAsync();
        await this.WaitForNextFrameAsync();
    }

    public async Task ShouldShowLiftedAsync(string title) => await this.ShouldLookAsync(title, Lifted);

    public async Task ShouldShowUnmarkedAsync(string title) => await this.ShouldLookAsync(title, Unmarked);

    public async Task ShouldShowTheLandingPlaceAboveAsync(string title) => await this.ShouldLookAsync(title, LandingAbove);

    public async Task ShouldShowTheLandingPlaceInsideAsync(string title) => await this.ShouldLookAsync(title, LandingInside);

    public async Task ShouldShowTheLandingPlaceBelowAsync(string title) => await this.ShouldLookAsync(title, LandingBelow);

    public async Task ShouldHaveScrolledTheOutlineAsync() => (await this.OutlineScrollOffsetAsync()).ShouldBeGreaterThan(0);

    public async Task ShouldAnnounceTheMoveAsync(string message)
    {
        var shown = this.page.GetByRole(AriaRole.Status).GetByTestId(TestIds.MoveMessage);
        await Assertions.Expect(shown).ToHaveTextAsync(message);
        await Assertions.Expect(shown).ToBeVisibleAsync();
    }

    private async Task LetGoOfTheTouchscreenAsync()
    {
        if (this.touchscreen is { } session)
        {
            await session.DetachAsync();
        }
    }

    private async Task ShouldLookAsync(string title, DragRowLook expected) =>
        (await this.LookUntilAsync(() => this.LookOfDragRowAsync(title), expected)).ShouldBe(expected);

    private async Task DragToAsync(string title, Func<RowPoints, double> height)
    {
        var points = await this.PointsOfAsync(title);
        await this.TouchAsync(TouchMove, new Finger(points.X, height(points)));
        await this.WaitForNextFrameAsync();
    }

    private async Task TouchAsync(string type, Finger? touched)
    {
        object[] points = touched is { } point ? [new Dictionary<string, object> { ["x"] = point.FromLeft, ["y"] = point.FromTop }] : [];
        this.touchscreen ??= await this.page.Context.NewCDPSessionAsync(this.page);
        await this.touchscreen.SendAsync(TouchEvent, new Dictionary<string, object> { ["type"] = type, ["touchPoints"] = points });
    }

    private async Task<RowPoints> PointsOfAsync(string title)
    {
        var points = await this.page.EvaluateAsync<RowPoints?>(OutlinePageScripts.PointsOfRow, new { ids = OutlineIds, title });
        points.ShouldNotBeNull(NoItemWithTitle(title));
        return points;
    }

    private async Task<DragRowLook?> LookOfDragRowAsync(string title) =>
        await this.page.EvaluateAsync<DragRowLook?>(OutlinePageScripts.LookOfDragRow, new { ids = OutlineIds, title });

    private sealed record Finger(double FromLeft, double FromTop);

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
