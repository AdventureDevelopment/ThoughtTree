using System.Runtime.ExceptionServices;
using Fluxor;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using ThoughtTree.Client.App.Framework.Contracts;
using ThoughtTree.Client.App.Framework.Parts;

namespace ThoughtTree.Testing.Framework.Parts;

public sealed class FeaturesInSpecs
{
    private readonly ServiceProvider services;

    private FeaturesInSpecs(Action<IFeatureStates> features, Action<Exception> onError)
    {
        this.services = new ServiceCollection()
            .AddSingleton(onError)
            .AddSingleton(typeof(ILogger<>), typeof(ErrorsOnly<>))
            .AddFeatureStates(features)
            .BuildServiceProvider(validateScopes: true);
        this.Follower = this.services.GetRequiredService<IEventLogFollower>();
        this.AppEvents = this.services.GetRequiredService<IAppEvents>();
    }

    public IEventLogFollower Follower { get; }

    public IAppEvents AppEvents { get; }

    public static FeaturesInSpecs ThrowingErrors(Action<IFeatureStates> features) => new(features, error => ExceptionDispatchInfo.Capture(error).Throw());

    public static FeaturesInSpecs ReportingErrorsTo(ICollection<Exception> errors, Action<IFeatureStates> features) => new(features, errors.Add);

    public IState<TState> StateOf<TState>() => this.services.GetRequiredService<IState<TState>>();

    private sealed class ErrorsOnly<TWriter> : ILogger<TWriter>
    {
        private readonly Action<Exception> onError;

        public ErrorsOnly(Action<Exception> onError) => this.onError = onError;

        public IDisposable? BeginScope<TScope>(TScope state)
            where TScope : notnull => null;

        public bool IsEnabled(LogLevel logLevel) => logLevel >= LogLevel.Error;

        public void Log<TEntry>(LogLevel logLevel, EventId eventId, TEntry state, Exception? exception, Func<TEntry, Exception?, string> formatter)
        {
            if (this.IsEnabled(logLevel) && exception is not null)
            {
                this.onError(exception);
            }
        }
    }
}
