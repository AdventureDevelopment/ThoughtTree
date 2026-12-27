using System.Diagnostics.CodeAnalysis;

namespace ThoughtTree.Client.Trial.App.Core;

[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicProperties)]
public abstract record AppEvent
{
    private protected AppEvent()
    {
    }
}
