using Cms.SharedKernel.Modules;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Cms.Modules.Webhooks;

/// <summary>
/// Webhooks module: Outgoing webhooks and event dispatch.
/// This is the module's only public type; keep everything else internal.
/// </summary>
public sealed class WebhooksModule : IModule
{
    public string Name => "Webhooks";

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
