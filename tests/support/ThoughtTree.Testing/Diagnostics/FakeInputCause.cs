using ThoughtTree.Client.App.Diagnostics;

namespace ThoughtTree.Testing.Diagnostics;

public sealed class FakeInputCause : IInputCause
{
    private UserInput? handled;
    private Remembering remembering = Remembering.Nothing;
    private Asking asking = Asking.NotAsked;

    private enum Remembering
    {
        Nothing,
        Input,
    }

    private enum Asking
    {
        NotAsked,
        Asked,
    }

    public void RememberFromNowOn() => this.remembering = Remembering.Input;

    public UserInput? Current()
    {
        this.asking = Asking.Asked;
        return this.handled;
    }

    public Task RememberAsync()
    {
        this.RememberFromNowOn();
        return Task.CompletedTask;
    }

    public Task ForgetAsync()
    {
        this.remembering = Remembering.Nothing;
        return Task.CompletedTask;
    }

    public async Task WhileHandlingAsync(UserInput input, Func<Task> handle, Action<UserInput> leftUnasked)
    {
        this.handled = this.remembering is Remembering.Input ? input : null;
        this.asking = Asking.NotAsked;
        var handling = handle();
        this.handled = null;
        if (this.asking is Asking.NotAsked)
        {
            leftUnasked(input);
        }

        await handling;
    }
}
