// PORTED_CLASS: Assets.Core.Extensions.ResourceProviderExtension
namespace Assets.Core.Extensions
{
    public static class ResourceProviderExtension
    {
        // PORTED_RVA: 0x5b60264
        public static global::Assets.Core.UI.Common.ResourceView.ResourceProviders.IResourceProviderController AsResourceProvider(this global::Assets.Core.Models.Resources.IResource resource)
        {
            return new global::Assets.Core.UI.Common.ResourceView.ResourceProviders.ResourceProviderController(resource);
        }

        // PORTED_RVA: 0x5b602c0
        public static global::Assets.Core.UI.Common.ResourceView.ResourceProviders.IResourceProviderController AsStatProvider(this global::Assets.Core.Models.Resources.IResource resource)
        {
            return new global::Assets.Core.UI.Common.ResourceView.ResourceProviders.StatProviderController(resource);
        }

        // PORTED_RVA: 0x5b6031c
        public static global::Assets.Core.UI.Common.ResourceView.ResourceProviders.IResourceProviderController AsResourceProvider(this global::Assets.Core.Models.DomainSpecificLanguage.Amount.IAmount amount, string id, global::Assets.Core.Models.Entity.IEntity entity, global::Assets.Core.Models.Arguments.IArguments arguments)
        {
            return new global::Assets.Core.UI.Common.ResourceView.ResourceProviders.AmountToResourceProviderController(id, entity, amount, arguments);
        }

        // PORTED_RVA: 0x5b603a0
        public static global::Assets.Core.UI.Common.ResourceView.ResourceProviders.IResourceProviderController AsResourceProvider(this global::Framework.Legacy.Ecs.Resource.IResource resource)
        {
            return new global::Assets.Core.UI.Common.ResourceView.ResourceProviders.SyncResourceProviderController(resource);
        }
    }
}
