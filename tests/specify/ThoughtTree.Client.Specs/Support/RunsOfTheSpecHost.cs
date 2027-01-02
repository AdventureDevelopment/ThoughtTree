using System.Reflection;
using Fluxor;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.JSInterop;
using ThoughtTree.Client.App.Framework.Contracts;
using ThoughtTree.Client.App.Framework.Parts;
using ThoughtTree.Client.SpecHost;

namespace ThoughtTree.Client.Specs.Support;

internal sealed class RunsOfTheSpecHost
{
    private readonly ServiceProvider services = new ServiceCollection()
        .AddLogging()
        .AddSingleton<IJSRuntime>(DispatchProxy.Create<IJSInProcessRuntime, EmptyPage>())
        .AddSingleton<SpecRun>()
        .AddFeatureStates(Keep)
        .MakeTheStoreAnewInEachRun(Keep)
        .BuildServiceProvider();

    public int Taps => this.services.GetRequiredService<IState<CountedTaps>>().Value.Count;

    public void Tap() => this.services.GetRequiredService<IAppEvents>().Tell(new Tapped());

    public void StartAgain() => this.services.GetRequiredService<SpecRun>().StartAgainWith(EmptyPage.FirstStart);

    private static void Keep(IFeatureStates states) => states.Keep(new CountedTaps(0), static (taps, appEvent) => taps.After(appEvent));

    private sealed record Tapped : IAppEvent;

    private sealed record CountedTaps(int Count)
    {
        public CountedTaps After(IAppEvent appEvent) => new(this.Count + 1);
    }
}
