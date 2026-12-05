using Cms.Modules.ContentModeling;
using Cms.Modules.Delivery;
using Cms.Modules.Entries;
using Cms.Modules.Identity;
using Cms.Modules.Media;
using Cms.Modules.Publishing;
using Cms.Modules.Webhooks;
using Cms.SharedKernel.Modules;

namespace Cms.Api;

/// <summary>The modules hosted by the API. Add new modules here.</summary>
public static class ModuleCatalog
{
    public static IReadOnlyList<IModule> All { get; } =
    [
        new IdentityModule(),
        new ContentModelingModule(),
        new EntriesModule(),
        new MediaModule(),
        new PublishingModule(),
        new DeliveryModule(),
        new WebhooksModule(),
    ];
}
