using Cms.SharedKernel.Modules;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Cms.Modules.ContentModeling;

/// <summary>
/// ContentModeling module: Content types, field definitions and schemas.
/// This is the module's only public type; keep everything else internal.
/// </summary>
public sealed class ContentModelingModule : IModule
{
    public string Name => "ContentModeling";

    public void RegisterServices(IServiceCollection services, IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configuration);
    }

    public void MapEndpoints(IEndpointRouteBuilder endpoints)
    {
        ArgumentNullException.ThrowIfNull(endpoints);
    }
}
