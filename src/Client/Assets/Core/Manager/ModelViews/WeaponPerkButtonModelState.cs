// PORTED_CLASS: Assets.Core.Manager.ModelViews.WeaponPerkButtonModelState
using System.Collections.Generic;
using Assets.Core.Models.Characters;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Users.LocationObject;
using Extensions;

namespace Assets.Core.Manager.ModelViews
{
    public class WeaponPerkButtonModelState : ButtonModelState
    {
        // PORTED_RVA: 0x5856d9c
        public string Icon { get; }

        // PORTED_RVA: 0x5856da4
        public string PerkId { get; }

        // PORTED_RVA: 0x5856dac
        public WeaponPerkButtonModelState(string id, IDictionary<string, object> descrNode) : base(id, descrNode)
        {
            PerkId = descrNode.GetString("perk_id", "");
            Icon = descrNode.GetString("icon", "");
        }

        // PORTED_RVA: 0x5856e84
        public override bool Check(BattleContext context, CharacterModel character)
        {
            if (character.WeaponStack is WeaponInventoryStack weaponInventoryStack)
            {
                string perkId = weaponInventoryStack.GetPerkId(context.Player, character.Context.Arguments);
                if (!string.IsNullOrEmpty(perkId))
                {
                    return perkId == PerkId;
                }
            }
            return false;
        }

        // PORTED_RVA: 0x5856f78
        protected override ILocationObject GetTarget(ILocationObject owner)
        {
            return ((CharacterModel)owner).EnemyTarget.Item;
        }
    }
}
