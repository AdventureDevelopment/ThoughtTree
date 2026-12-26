using AppStore.Shared.Events;
using AppStore.Shared.Persist;
using AppStore.Shared.Tree;

namespace AppStore.Own.Listeners;

public sealed class Persist(Store.Store store, SliceSaver saver, IReadOnlyList<SavedAs> marked)
{
    private readonly Store.Store store = store;
    private readonly SliceSaver saver = saver;
    private readonly IReadOnlyList<SavedAs> marked = marked;

    public async Task Rehydrate(Tree tree) => this.store.Take(new Rehydrated(await this.saver.Load(this.marked), tree));

    public void Hear(Hearing hearing) => hearing.All(this.SaveWhatChanged);

    private Task SaveWhatChanged(Store.Report report) => Task.WhenAll(
        this.marked
            .Where(mark => !ReferenceEquals(report.Before.ByName[mark.Key], report.After.ByName[mark.Key]))
            .Select(mark => this.saver.Save(mark, report.After.ByName[mark.Key])));
}
