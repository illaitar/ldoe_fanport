// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.CommonStackReward.InventoriesGetter.InboxItemsInventoriesGetter
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.Reward.CommonStackReward.InventoriesContext;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Identified;
using Assets.Core.Models.Users;
using Core.Models.Typed;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward.CommonStackReward.InventoriesGetter
{
    public sealed class InboxItemsInventoriesGetter : TypedDescription, IInventoriesGetter, ITypedDescription, IDescription, IIdentified, ITyped
    {
        // PORTED_RVA: 0x4745230
        public InboxItemsInventoriesGetter(IDictionary<string, object> descrNode)
            : base(string.Empty, descrNode)
        {
        }

        // PORTED_RVA: 0x4745254
        // PORTED_RVA: 0x474530c
        public IEnumerable<CommonInventoriesContext> GetInventories(IEntity entity)
        {
            Player player = entity.Context.Player;
            if (player?.ShopInbox?.Items == null)
            {
                yield break;
            }
            yield return CommonInventoriesContext.BuildInboxItemsContext(player.ShopInbox.Items, player);
        }
    }
}
