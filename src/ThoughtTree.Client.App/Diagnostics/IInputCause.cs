namespace ThoughtTree.Client.App.Diagnostics;

public interface IInputCause
{
    public UserInput? Current();

    public Task RememberAsync();

    public Task ForgetAsync();
}
