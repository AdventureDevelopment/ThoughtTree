using Fluxor;

namespace ThoughtTree.Client.Trial.App.Core;

public sealed class PageListener(IPage page)
{
    private readonly IPage page = page;

    [EffectMethod(typeof(StoreInitializedAction))]
    public Task Start(IDispatcher dispatcher)
    {
        this.page.WentToBackground += () => dispatcher.Dispatch(new PageHidden());
        this.page.CameBack += () => dispatcher.Dispatch(new PageShown());
        this.page.KeyboardOpened += () => dispatcher.Dispatch(new KeyboardShown());
        return Task.CompletedTask;
    }

    [EffectMethod(typeof(PageShown))]
    public async Task AskForTheKeyboard(IDispatcher dispatcher) =>
        dispatcher.Dispatch(new KeyboardAnswered(await this.page.ReopenKeyboard().ConfigureAwait(true)));

    [EffectMethod]
    public async Task TellWhenDrawn(UserEvent userEvent, IDispatcher dispatcher)
    {
        await this.page.Drawn().ConfigureAwait(true);
        dispatcher.Dispatch(new PageDrawn());
    }
}
