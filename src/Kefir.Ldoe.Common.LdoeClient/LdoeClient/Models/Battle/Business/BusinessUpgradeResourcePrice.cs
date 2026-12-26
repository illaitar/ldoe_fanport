// PORTED_CLASS: LdoeClient.Models.Battle.Business.BusinessUpgradeResourcePrice
using Framework.Legacy.Ecs.Resource;

namespace LdoeClient.Models.Battle.Business
{
    public class BusinessUpgradeResourcePrice : BusinessUpgradePrice, IBusinessUpgradeResourcePrice, IBusinessUpgradePrice
    {
        private readonly IResourceDescription _description;
        private readonly int _amount;

        // PORTED_RVA: 0x8a5d968
        public IResourceDescription Description => _description;

        // PORTED_RVA: 0x8a5d970
        public override int Amount => _amount;

        // PORTED_RVA: 0x8a5d38c
        public BusinessUpgradeResourcePrice(IResourceDescription description, int amount, bool isPayed)
            : base(isPayed)
        {
            _description = description;
            _amount = amount;
        }
    }
}
