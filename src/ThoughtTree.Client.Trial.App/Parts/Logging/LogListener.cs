using System.Collections;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Text.RegularExpressions;
using Fluxor;
using ThoughtTree.Client.Trial.App.Core;

namespace ThoughtTree.Client.Trial.App.Parts.Logging;

public sealed partial class LogListener(TimeProvider clock, IState<LogText> logText, IClipboard clipboard)
{
    private const DynamicallyAccessedMemberTypes Details = DynamicallyAccessedMemberTypes.PublicProperties;

    private readonly TimeProvider clock = clock;

    private readonly long start = clock.GetTimestamp();

    private readonly IState<LogText> logText = logText;

    private readonly IClipboard clipboard = clipboard;

    [EffectMethod]
    public Task On(UserEvent userEvent, IDispatcher dispatcher) => this.Write("user", userEvent.GetType(), userEvent, dispatcher);

    [EffectMethod]
    public Task On(AppEvent appEvent, IDispatcher dispatcher) =>
        appEvent.GetType() == typeof(LogWritten) ? Task.CompletedTask : this.Write("app", appEvent.GetType(), appEvent, dispatcher);

    [EffectMethod(typeof(LogCopyAsked))]
    public async Task Copy(IDispatcher dispatcher)
    {
        switch (await this.clipboard.Write(this.logText.Value).ConfigureAwait(true))
        {
            case ClipboardAnswer.Written:
                dispatcher.Dispatch(new LogCopied());
                break;
            case ClipboardAnswer.Refused:
                break;
        }
    }

    private static string AreaOf(Type type) => type.Namespace!.Split('.')[^1].ToLowerInvariant();

    private static string NameOf(Type type) => StartOfAWord().Replace(type.Name, "-").ToLowerInvariant();

    private static IEnumerable<string> DetailsOf([DynamicallyAccessedMembers(Details)] Type type, object loggedEvent) =>
        type.GetProperties().Select(property => (property.Name, Value: Loggable(property.GetValue(loggedEvent))))
            .Where(detail => detail.Value is not null)
            .Select(detail => $"{detail.Name.ToLowerInvariant()}={detail.Value}");

    private static string? Loggable(object? value) => value switch
    {
        Enum choice => choice.ToString().ToLowerInvariant(),
        int or long or double => string.Create(CultureInfo.InvariantCulture, $"{value}"),
        ICollection collection => collection.Count.ToString(CultureInfo.InvariantCulture),
        _ => null,
    };

    [GeneratedRegex(@"(?<=[a-z])(?=[A-Z])")]
    private static partial Regex StartOfAWord();

    private Task Write(string who, [DynamicallyAccessedMembers(Details)] Type type, object loggedEvent, IDispatcher dispatcher)
    {
        var seconds = this.clock.GetElapsedTime(this.start).TotalSeconds.ToString("0.000", CultureInfo.InvariantCulture);
        dispatcher.Dispatch(new LogWritten(new LogLine(string.Join(' ', [seconds, who, AreaOf(type), NameOf(type), .. DetailsOf(type, loggedEvent)]))));
        return Task.CompletedTask;
    }
}
