using AppStore.Flux.General;
using AppStore.Shared.Events;
using AppStore.Shared.Persist;
using AppStore.Shared.Tree;
using Fluxor;

namespace AppStore.Flux.Parts.Persist;

/// Fluxor's place for a concern that runs through all features; it holds the start back until the states are loaded.
public sealed class PersistMiddleware(TreeStore tree, SliceSaver saver) : Middleware
{
    private readonly TreeStore tree = tree;
    private readonly SliceSaver saver = saver;
    private readonly Dictionary<string, object> last = [];
    private IStore? store;

    public override async Task InitializeAsync(IDispatcher dispatcher, IStore store)
    {
        this.store = store;
        this.tree.Arrived += dispatcher.Dispatch;
        await this.tree.Load();
        var marks = store.Features.Values.OfType<ISavedSlice>().Select(slice => slice.SavedAs);
        dispatcher.Dispatch(new Rehydrated(await this.saver.Load(marks), this.tree.Tree));
    }

    public override void AfterDispatch(object action)
    {
        foreach (var (name, slice) in this.store!.Features)
        {
            if (slice is ISavedSlice saved)
            {
                this.SaveWhenChanged(name, slice.GetState(), saved);
            }
        }
    }

    private void SaveWhenChanged(string name, object state, ISavedSlice slice)
    {
        if (this.last.TryGetValue(name, out var before) && !ReferenceEquals(before, state))
        {
            _ = this.saver.Save(slice.SavedAs, slice.ToSave);
        }

        this.last[name] = state;
    }
}
