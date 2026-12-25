using Microsoft.Extensions.Logging;
using Microsoft.JSInterop;

namespace ThoughtTree.Client.Adapters;

public sealed partial class JavaScriptModule
{
    private const string Import = "import";

    private readonly IJSRuntime javaScript;
    private readonly string path;
    private readonly ILogger log;
    private IJSObjectReference? module;

    public JavaScriptModule(IJSRuntime javaScript, string path, ILogger log)
    {
        this.javaScript = javaScript;
        this.path = path;
        this.log = log;
    }

    public async Task CallAsync(string function, params object[] arguments) => await this.TryCallAsync(function, arguments);

    public async Task<bool> TryCallAsync(string function, params object[] arguments)
    {
        try
        {
            this.module ??= await this.javaScript.InvokeAsync<IJSObjectReference>(Import, this.path);
            await this.module.InvokeVoidAsync(function, arguments);
            return true;
        }
        catch (JSException failure)
        {
            LogFailedCall(this.log, function, this.path, failure);
            return false;
        }
    }

    public async Task<TResult> ResultOfAsync<TResult>(string function, TResult fallback, params object[] arguments)
    {
        try
        {
            this.module ??= await this.javaScript.InvokeAsync<IJSObjectReference>(Import, this.path);
            return await this.module.InvokeAsync<TResult>(function, arguments);
        }
        catch (JSException failure)
        {
            LogFailedCall(this.log, function, this.path, failure);
            return fallback;
        }
    }

    public TResult? ResultNow<TResult>(string function)
    {
        try
        {
            return this.module is IJSInProcessObjectReference loaded ? loaded.Invoke<TResult>(function) : default;
        }
        catch (JSException failure)
        {
            LogFailedCall(this.log, function, this.path, failure);
            return default;
        }
    }

    [LoggerMessage(Level = LogLevel.Warning, Message = "The call {Call} of {Module} failed")]
    private static partial void LogFailedCall(ILogger log, string call, string module, Exception failure);
}
