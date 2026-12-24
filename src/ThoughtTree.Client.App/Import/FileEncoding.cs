namespace ThoughtTree.Client.App.Import;

public abstract record FileEncoding
{
    private protected FileEncoding()
    {
    }

    public static FileEncoding Unicode { get; } = new UnicodeText();

    public EncodingGuess? Guess => this.Match<EncodingGuess?>(() => null, _ => null, guess => guess);

    public static FileEncoding NamedBy(EncodingName name) => new NamedInFile(name);

    public static FileEncoding GuessedAs(TextEncoding chosen, IReadOnlyList<EncodingChoice> choices, ChoiceList list) => new GuessedText(new EncodingGuess(chosen, choices, list));

    public abstract TResult Match<TResult>(Func<TResult> unicode, Func<EncodingName, TResult> named, Func<EncodingGuess, TResult> guessed);

    private sealed record UnicodeText : FileEncoding
    {
        public override TResult Match<TResult>(Func<TResult> unicode, Func<EncodingName, TResult> named, Func<EncodingGuess, TResult> guessed) => unicode();
    }

    private sealed record NamedInFile(EncodingName Name) : FileEncoding
    {
        public override TResult Match<TResult>(Func<TResult> unicode, Func<EncodingName, TResult> named, Func<EncodingGuess, TResult> guessed) => named(this.Name);
    }

    private sealed record GuessedText(EncodingGuess Proposed) : FileEncoding
    {
        public override TResult Match<TResult>(Func<TResult> unicode, Func<EncodingName, TResult> named, Func<EncodingGuess, TResult> guessed) => guessed(this.Proposed);
    }
}
