namespace ThoughtTree.Client.Trial.App.Core;

public interface IKeyboardFocus
{
    public Task MoveTo(ElementId element);

    public Task<bool> IsIn(ElementId element);
}
