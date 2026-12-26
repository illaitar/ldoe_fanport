// PORTED_CLASS: Assets.Core.Manager.ModelViews.EmptyWeaponPerkButtonModelState
using System.Collections.Generic;
using Assets.Core.Models.Characters;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Items;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Manager.ModelViews
{
    public class EmptyWeaponPerkButtonModelState : ButtonModelState
    {
        // PORTED_RVA: 0x583ed20
        public EmptyWeaponPerkButtonModelState(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x583ed24
        public override bool Check(BattleContext context, CharacterModel character)
        {
            if (!(character.WeaponStack is WeaponInventoryStack weaponStack))
            {
                return true;
            }

            var weaponId = context.References.Items.Get<WeaponItemDescription>(weaponStack.Id).WeaponId;
            if (!string.IsNullOrEmpty(weaponStack.GetPerkId(context.Player, character.Context.Arguments)))
            {
                return false;
            }

            return !context.References.WeaponViews[weaponId].HasPerk;
        }
    }
}
