namespace Contributions.Shell.Planted;

public sealed class ReadsADomainTypeFromAState
{
    public static string? Of(Contributions.App.General.TreeState state) => state.Tree.ToString();
}
