// PORTED_CLASS: Assets.Core.Models.Shop.ShopInboxItem.ShopInboxItemDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Shop.ShopInboxItem.ExpiringTs;
using Extensions;

namespace Assets.Core.Models.Shop.ShopInboxItem
{
    public class ShopInboxItemDescription : Description.Description
    {
        private readonly string _stackId;
        private readonly string _groupId;
        private readonly InboxItemExpiringTsDescription _expiringTsDescription;

        // PORTED_RVA: 0x5bd0234
        public string GroupId => _groupId;

        // PORTED_RVA: 0x5bd023c
        public string StackId => _stackId;

        public ICollection<string> InboxFilterTags { get; }
        public IRequirement TakeRequirement { get; }

        // PORTED_RVA: 0x5bd0254
        public ShopInboxItemDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _groupId = descrNode.GetString("group", string.Empty);
            _stackId = descrNode.GetString("stack", string.Empty);
            if (descrNode.ContainsKey("expiring_ts"))
            {
                _expiringTsDescription = BuildTypedDescription<InboxItemExpiringTsDescription>(descrNode.GetNode("expiring_ts"));
            }

            InboxFilterTags = new HashSet<string>(descrNode.GetStringList("inbox_filter_tags"));
            IDictionary<string, object> reqNode = descrNode.TryGetNode("take_requirement");
            TakeRequirement = reqNode != null ? BuildTypedDescription<IRequirement>(reqNode) : null;
        }

        // PORTED_RVA: 0x5bcedb0
        public int GetExpiredTs(IEntity entity, double itemStartTs)
        {
            if (_expiringTsDescription == null)
            {
                return 0;
            }

            return _expiringTsDescription.GetExpiringTs(entity, (int)itemStartTs);
        }
    }
}
