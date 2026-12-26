// PORTED_CLASS: LdoeClient.Models.Fields.RenewableResourceField
using Framework.Legacy.Ecs.Entity;
using Framework.Legacy.Resource.Renewable;
using LdoeClient.Models.Battle.Updater;

namespace LdoeClient.Models.Fields
{
    public class RenewableResourceField : ResourceField
    {
        private readonly RenewableResource _resource;

        // PORTED_RVA: 0x89ad8e4
        public long Maximum => _resource.Description.Maximum;

        // PORTED_RVA: 0x89ad998
        public long Ts => _resource.Ts;

        // PORTED_RVA: 0x89ad9b0
        public long RecoveryTime => _resource.Description.RecoveryTime;

        // PORTED_RVA: 0x89ad8b8
        public RenewableResourceField(IUpdater<IEntity> updater, RenewableResource resource) : base(updater, resource)
        {
            _resource = resource;
        }
    }
}
