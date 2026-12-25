using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using ThoughtTree.Client.App.Diagnostics;

namespace ThoughtTree.Client.Adapters;

public sealed class ErrorLog : ILoggerProvider, ILogger
{
    private readonly IServiceProvider services;

    public ErrorLog(IServiceProvider services) => this.services = services;

    public ILogger CreateLogger(string categoryName) => this;

    public IDisposable? BeginScope<TState>(TState state)
        where TState : notnull => null;

    public bool IsEnabled(LogLevel logLevel) => logLevel >= LogLevel.Warning;

    public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter)
    {
        if (this.IsEnabled(logLevel) && exception is not null)
        {
            this.services.GetRequiredService<PageLog>().Failed(LogWord.OfType(exception.GetType()));
        }
    }

    public void Dispose()
    {
    }
}
