// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.CommonStackReward.InventoriesGetter.PlayerCharacterEquipGetter
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.Reward.CommonStackReward.InventoriesContext;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Identified;
using Assets.Core.Models.Users;
using Core.Models.Typed;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward.CommonStackReward.InventoriesGetter
{
    public class PlayerCharacterEquipGetter : TypedDescription, IInventoriesGetter, ITypedDescription, IDescription, IIdentified, ITyped
    {
        // PORTED_RVA: 0x4747760
        public PlayerCharacterEquipGetter(IDictionary<string, object> descrNode)
            : base("", descrNode)
        {
        }

        // PORTED_RVA: 0x47477bc
        // PORTED_RVA: 0x4747874
        public IEnumerable<CommonInventoriesContext> GetInventories(IEntity entity)
        {
            Player player = entity.Context.Player;
            yield return CommonInventoriesContext.BuildSimpleInventoriesContext(InventoriesContextTypes.PlayerCharacterInventories, player.Character.Equip, player);
        }
    }
}
