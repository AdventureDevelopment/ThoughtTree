using AppStore.Flux.General;
using AppStore.Shared.Persist;
using Fluxor;

namespace AppStore.Flux.Parts.Persist;

public sealed class PersistMiddleware(SliceSaver saver) : Middleware, IRemembers
{
    private readonly SliceSaver saver = saver;
    private readonly Dictionary<string, object?> last = [];
    private IStore? store;

    public Task<SavedStates> Recall(IStore store) => this.saver.Load(Pieces(store).Select(piece => piece.SavedAs));

    public override Task InitializeAsync(IDispatcher dispatcher, IStore store)
    {
        this.store = store;
        return Task.CompletedTask;
    }

    public override void AfterDispatch(object action)
    {
        foreach (var piece in Pieces(this.store!))
        {
            if (this.last.TryGetValue(piece.SavedAs.Key, out var before) && !ReferenceEquals(before, piece.Now))
            {
                _ = this.saver.Save(piece.SavedAs, piece.ToSave());
            }

            this.last[piece.SavedAs.Key] = piece.Now;
        }
    }

    private static IEnumerable<SavedPiece> Pieces(IStore store) => store.Features.Values.OfType<ISavedSlice>().SelectMany(slice => slice.Pieces);
}
