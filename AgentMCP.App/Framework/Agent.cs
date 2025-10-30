using Microsoft.Extensions.Logging;

namespace Microsoft.Agent.Framework;

/// <summary>
/// Base class for all agents in Microsoft Agent Framework.
/// Provides core agent lifecycle and reasoning capabilities.
/// </summary>
public abstract class Agent
{
    protected ILogger Logger { get; }
    protected IServiceProvider ServiceProvider { get; }

    protected Agent(ILogger logger, IServiceProvider serviceProvider)
    {
        Logger = logger ?? throw new ArgumentNullException(nameof(logger));
        ServiceProvider = serviceProvider ?? throw new ArgumentNullException(nameof(serviceProvider));
    }

    /// <summary>
    /// Execute the agent with the given input and return the result.
    /// This is the main entry point for agent execution.
    /// </summary>
    public abstract Task<AgentResult> ExecuteAsync(string input, CancellationToken cancellationToken = default);

    /// <summary>
    /// Override this to provide agent-specific reasoning logic.
    /// </summary>
    protected virtual Task<string> ReasonAsync(string input, CancellationToken cancellationToken)
    {
        return Task.FromResult(input);
    }
}
