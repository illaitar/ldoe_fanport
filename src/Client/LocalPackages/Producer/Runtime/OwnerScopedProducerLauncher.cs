// PORTED_CLASS: LocalPackages.Producer.Runtime.OwnerScopedProducerLauncher
using Assets.Core.Models.Entity;

namespace LocalPackages.Producer.Runtime
{
    public static class OwnerScopedProducerLauncher
    {
        // PORTED_RVA: 0x5c2f990
        public static ProducerHandle Start(IProducerContext context, string nodeId, string producerId, ProducerScope scope, string ownerUid)
        {
            if (context == null || string.IsNullOrEmpty(producerId))
                return default;

            IEntityContext entityContext = context.EntityContext;
            if (entityContext == null)
                return default;

            ProducerManager manager = entityContext.ProducerManager;
            if (manager == null || scope == null)
                return default;

            return manager.Start(producerId, scope, new ProducerStartArgs(null, ownerUid));
        }
    }
}
