// PORTED_CLASS: Assets.Core.Models.Shop.ShopInboxItem.ExpiringTs.InboxItemSpecificExpiringTsDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.Entity;
using Extensions;

namespace Assets.Core.Models.Shop.ShopInboxItem.ExpiringTs
{
    public class InboxItemSpecificExpiringTsDescription : InboxItemExpiringTsDescription
    {
        private readonly IAmount _expiringTs;

        // PORTED_RVA: 0x5bd351c
        public InboxItemSpecificExpiringTsDescription(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _expiringTs = BuildTypedDescription<IAmount>(descrNode.GetValue("ts", 0));
        }

        // PORTED_RVA: 0x5bd3644
        public override int GetExpiringTs(IEntity entity, int itemStartTs)
        {
            return (int)_expiringTs.Generate(entity);
        }
    }
}
