using ThoughtTree.Client.App.Import;

namespace ThoughtTree.Client.App.Specs.Support;

internal sealed class FakeShownPicture : IShownPicture
{
    private Action whenAsked = () => { };

    public void WhenAsked(Action action) => this.whenAsked = action;

    public Task NextAsync()
    {
        this.whenAsked();
        return Task.CompletedTask;
    }
}
