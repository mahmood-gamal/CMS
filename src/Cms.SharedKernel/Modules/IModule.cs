using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Cms.SharedKernel.Modules;

/// <summary>
/// Entry point of a module. Each module exposes exactly one public implementation of this
/// interface; everything else in the module should be internal.
/// </summary>
public interface IModule
{
    /// <summary>Short, unique module name (for example "ContentModeling").</summary>
    string Name { get; }

    /// <summary>Registers the module's services in the host's container.</summary>
    void RegisterServices(IServiceCollection services, IConfiguration configuration);

    /// <summary>Maps the module's HTTP endpoints.</summary>
    void MapEndpoints(IEndpointRouteBuilder endpoints);
}
