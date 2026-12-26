using AppStore.Flux.States;
using AppStore.Shared.Events;
using AppStore.Shared.Persist;
using AppStore.Shared.Tree;
using Fluxor;

namespace AppStore.Flux.Effects;

/// Fluxor's place for a concern that runs through all features; it holds the start back until the states are loaded.
public sealed class PersistMiddleware(TreeStore tree, SliceSaver saver) : Middleware
{
    private static readonly SavedAs Panes = new(PanesFeature.Name, 1, SavedJson.Default.DictionaryPaneIdPaneState);
    private static readonly SavedAs Writing = new(WritingFeature.Name, 1, SavedJson.Default.WritingState);

    private readonly TreeStore tree = tree;
    private readonly SliceSaver saver = saver;
    private readonly Dictionary<string, object> last = [];
    private IStore? store;

    public override async Task InitializeAsync(IDispatcher dispatcher, IStore store)
    {
        this.store = store;
        this.tree.Arrived += dispatcher.Dispatch;
        await this.tree.Load();
        dispatcher.Dispatch(new Rehydrated(await this.saver.Load([Panes, Writing]), this.tree.Tree));
    }

    public override void AfterDispatch(object action)
    {
        this.SaveWhenChanged(Panes, state => new Dictionary<Shared.States.PaneId, Shared.States.PaneState>(((PanesState)state).ByPane));
        this.SaveWhenChanged(Writing, state => state);
    }

    private void SaveWhenChanged(SavedAs mark, Func<object, object> toSave)
    {
        var state = this.store!.Features[mark.Key].GetState();
        if (this.last.TryGetValue(mark.Key, out var before) && !ReferenceEquals(before, state))
        {
            _ = this.saver.Save(mark, toSave(state));
        }

        this.last[mark.Key] = state;
    }
}
