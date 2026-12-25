namespace ThoughtTree.Client.App.Diagnostics;

public sealed record AppBuild(AppPlace Place, LogWord Commit, LogWord Runs)
{
    public bool IsAlwaysLogged() => this.Place switch
    {
        AppPlace.Preview or AppPlace.TestSite => true,
        AppPlace.Unknown => false,
    };
}
