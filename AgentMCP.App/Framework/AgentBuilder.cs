using Microsoft.Extensions.DependencyInjection;

namespace Microsoft.Agent.Framework;

/// <summary>
/// Builder for configuring and creating agents with the Agent Framework.
/// Follows the standard .NET builder pattern.
/// </summary>
public class AgentBuilder
{
    private readonly IServiceCollection _services;
    private readonly List<Type> _tools = new();

    public AgentBuilder(IServiceCollection services)
    {
        _services = services ?? throw new ArgumentNullException(nameof(services));
    }

    /// <summary>
    /// Register a tool for use by agents.
    /// </summary>
    public AgentBuilder AddTool<TTool>() where TTool : class, ITool
    {
        _tools.Add(typeof(TTool));
        _services.AddSingleton<ITool, TTool>();
        return this;
    }

    /// <summary>
    /// Register an agent implementation.
    /// </summary>
    public AgentBuilder AddAgent<TAgent>() where TAgent : Agent
    {
        _services.AddSingleton<TAgent>();
        return this;
    }

    /// <summary>
    /// Build and return the service collection with all agent components registered.
    /// </summary>
    public IServiceCollection Build()
    {
        return _services;
    }
}
