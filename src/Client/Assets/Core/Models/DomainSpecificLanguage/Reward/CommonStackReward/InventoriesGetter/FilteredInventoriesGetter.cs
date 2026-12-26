// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.CommonStackReward.InventoriesGetter.FilteredInventoriesGetter
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.Reward.CommonStackReward.InventoriesContext;
using Assets.Core.Models.DomainSpecificLanguage.Reward.CommonStackReward.InventoriesFilter;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Identified;
using Core.Models.Typed;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward.CommonStackReward.InventoriesGetter
{
    public class FilteredInventoriesGetter : TypedDescription, IInventoriesGetter, ITypedDescription, IDescription, IIdentified, ITyped
    {
        private readonly IInventoriesFilter _filter;
        private readonly IInventoriesGetter _inventoriesGetter;

        // PORTED_RVA: 0x47449e0
        public FilteredInventoriesGetter(IDictionary<string, object> descrNode)
            : base(string.Empty, descrNode)
        {
            _filter = BuildTypedDescription<IInventoriesFilter>(descrNode.GetNode("filter"));
            _inventoriesGetter = BuildTypedDescription<IInventoriesGetter>(descrNode.GetNode("inventories_getter"));
        }

        // PORTED_RVA: 0x4744ae0
        // PORTED_RVA: 0x4744bcc
        public IEnumerable<CommonInventoriesContext> GetInventories(IEntity entity)
        {
            foreach (CommonInventoriesContext context in _inventoriesGetter.GetInventories(entity))
            {
                CommonInventoriesContext copy = context;
                if (_filter.Check(ref copy))
                {
                    yield return context;
                }
            }
        }
    }
}
