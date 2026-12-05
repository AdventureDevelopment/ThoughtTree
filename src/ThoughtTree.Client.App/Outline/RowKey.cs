namespace ThoughtTree.Client.App.Outline;

/// <summary>Names a row of the outline screen, so the UI can say which row the user acted on.</summary>
public readonly record struct RowKey(string Value)
{
    public override string ToString() => this.Value;
}
