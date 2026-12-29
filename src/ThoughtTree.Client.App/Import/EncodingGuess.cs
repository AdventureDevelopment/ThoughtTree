using ThoughtTree.Client.App.Markdown;
using ThoughtTree.Client.App.Outline;

namespace ThoughtTree.Client.App.Import;

public sealed record EncodingGuess(TextEncoding Chosen, IReadOnlyList<EncodingChoice> Choices, ChoiceList List)
{
    public NoteText Words => this.Choices.Single(choice => choice.Encoding == this.Chosen).Words;

    public override string ToString() => $"Guessed {this.Chosen}, {this.List}";
}
