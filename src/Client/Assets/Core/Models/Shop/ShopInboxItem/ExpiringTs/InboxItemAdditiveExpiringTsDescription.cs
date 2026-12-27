// PORTED_CLASS: Assets.Core.Models.Shop.ShopInboxItem.ExpiringTs.InboxItemAdditiveExpiringTsDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.Entity;
using Extensions;

namespace Assets.Core.Models.Shop.ShopInboxItem.ExpiringTs
{
    public class InboxItemAdditiveExpiringTsDescription : InboxItemExpiringTsDescription
    {
        private readonly IAmount _addition;

        // PORTED_RVA: 0x5bd328c
        public InboxItemAdditiveExpiringTsDescription(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _addition = BuildTypedDescription<IAmount>(descrNode.GetValue("addition", 0));
        }

        // PORTED_RVA: 0x5bd33c4
        public override int GetExpiringTs(IEntity entity, int itemStartTs)
        {
            return (int)_addition.Generate(entity) + itemStartTs;
        }
    }
}
