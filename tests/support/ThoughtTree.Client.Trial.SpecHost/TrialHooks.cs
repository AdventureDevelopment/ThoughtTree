using Fluxor;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.JSInterop;
using ThoughtTree.Client.Trial.App.Core;
using ThoughtTree.Client.Trial.Testing;

namespace ThoughtTree.Client.Trial.SpecHost;

public static class TrialHooks
{
    public static FakeOpenTree Tree { get; } = FakeOpenTree.With("My ideas\n  Paper\n  Maps\n    Old maps\n  Ink");

    public static IServiceProvider? Services { get; set; }

    [JSInvokable]
    public static void ArriveOnTop(string title) => Tree.ArriveOnTop(title);

    [JSInvokable]
    public static void ArriveMovedToTheTop(string title) => Tree.ArriveMovedToTheTop(title);

    [JSInvokable]
    public static void ArriveSheet() => Services!.GetRequiredService<IDispatcher>().Dispatch(new SheetArrived(SampleSheetFeature.Sheet));
}
