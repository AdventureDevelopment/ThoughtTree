using ThoughtTree.Client.App.Diagnostics;

namespace ThoughtTree.Client.Adapters;

public static class ErrorTypes
{
    private static readonly Dictionary<string, LogWord> ScriptErrors = new[]
    {
        LogWord.Exactly("Error"),
        LogWord.Exactly("TypeError"),
        LogWord.Exactly("RangeError"),
        LogWord.Exactly("ReferenceError"),
        LogWord.Exactly("SyntaxError"),
        LogWord.Exactly("AbortError"),
        LogWord.Exactly("InvalidStateError"),
        LogWord.Exactly("NotAllowedError"),
        LogWord.Exactly("NotFoundError"),
        LogWord.Exactly("QuotaExceededError"),
    }.ToDictionary(word => word.Text);

    public static LogWord OfScript(string name) => ScriptErrors.GetValueOrDefault(name, LogWord.Unknown);
}
