using System.Diagnostics.CodeAnalysis;

namespace ThoughtTree.Client.Focus;

public sealed record ComponentPiece(
    [property: DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.All)] Type Component,
    IDictionary<string, object> Parameters)
{
    public static ComponentPiece Of<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.All)] TComponent>(string parameter, object value) =>
        new(typeof(TComponent), new Dictionary<string, object> { [parameter] = value });
}
