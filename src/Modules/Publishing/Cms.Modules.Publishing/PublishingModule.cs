using Cms.SharedKernel.Modules;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Cms.Modules.Publishing;

/// <summary>
/// Publishing module: Publish/unpublish, review workflow and scheduling.
/// This is the module's only public type; keep everything else internal.
/// </summary>
public sealed class PublishingModule : IModule
{
    public string Name => "Publishing";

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
