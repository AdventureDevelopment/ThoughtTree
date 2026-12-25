using ThoughtTree.Client.App.Diagnostics;

namespace ThoughtTree.Client.Adapters;

public sealed record BrowserPicture(double At, bool WasHidden)
{
    public FirstPicture ToFirstPicture() => new(TimeSpan.FromMilliseconds(this.At), this.WasHidden ? WhileOpening.InTheBackground : WhileOpening.InView);
}
