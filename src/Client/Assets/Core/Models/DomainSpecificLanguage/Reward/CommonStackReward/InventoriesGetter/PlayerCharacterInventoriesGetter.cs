// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.CommonStackReward.InventoriesGetter.PlayerCharacterInventoriesGetter
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.Reward.CommonStackReward.InventoriesContext;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Identified;
using Assets.Core.Models.Users;
using Core.Models.Typed;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward.CommonStackReward.InventoriesGetter
{
    public class PlayerCharacterInventoriesGetter : TypedDescription, IInventoriesGetter, ITypedDescription, IDescription, IIdentified, ITyped
    {
        // PORTED_RVA: 0x4747b18
        public PlayerCharacterInventoriesGetter(IDictionary<string, object> descrNode)
            : base("", descrNode)
        {
        }

        // PORTED_RVA: 0x4747b74
        // PORTED_RVA: 0x4747c2c
        public IEnumerable<CommonInventoriesContext> GetInventories(IEntity entity)
        {
            Player player = entity.Context.Player;
            yield return CommonInventoriesContext.BuildSimpleInventoriesContext(InventoriesContextTypes.PlayerCharacterInventories, player.Character.Inventories, player);
        }
    }
}
