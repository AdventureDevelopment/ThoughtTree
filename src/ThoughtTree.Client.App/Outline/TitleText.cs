namespace ThoughtTree.Client.App.Outline;

/// <summary>The text of a title as the screen shows it or the user types it.</summary>
public readonly record struct TitleText(string Text)
{
    public static TitleText Space { get; } = new(" ");

    public bool IsEmpty() => string.IsNullOrEmpty(this.Text);

    public override string ToString() => this.Text ?? "";
}
