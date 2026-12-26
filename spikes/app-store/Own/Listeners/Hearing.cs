using AppStore.Shared.Events;

namespace AppStore.Own.Listeners;

/// Lets a listener hear one kind of event; a failure comes back as an event instead of getting lost.
public sealed class Hearing(Store.Store store)
{
    private readonly Store.Store store = store;

    public void Of<TEvent>(Func<TEvent, Task> act)
        where TEvent : IEvent =>
        this.All(report => report.Happened is TEvent happened ? act(happened) : Task.CompletedTask);

    public void All(Func<Store.Report, Task> act) => this.store.Reported += async report =>
    {
        try
        {
            await act(report);
        }
        catch (Exception reason)
        {
            this.store.Take(new ListenerFailed(reason.Message));
        }
    };
}
