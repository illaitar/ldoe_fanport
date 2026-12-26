// PORTED_CLASS: Assets.Core.Manager.ModelViews.HasWeaponPerkButtonModelState
using System.Collections.Generic;
using Assets.Core.Models.Characters;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Items;
using Assets.Core.Models.Users.LocationObject;
using Extensions;

namespace Assets.Core.Manager.ModelViews
{
    public class HasWeaponPerkButtonModelState : ButtonModelState
    {
        public readonly string Icon;
        public readonly string MessageKey;
        public readonly float MessageTime;

        // PORTED_RVA: 0x583fef8
        public HasWeaponPerkButtonModelState(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Icon = descrNode.GetString("icon", "");
            MessageKey = descrNode.GetString("message", "");
            MessageTime = descrNode.GetFloat("message_time", 0f);
        }

        // PORTED_RVA: 0x5840004
        public override bool Check(BattleContext context, CharacterModel character)
        {
            if (!(character.WeaponStack is WeaponInventoryStack weaponStack))
            {
                return false;
            }

            var weaponId = context.References.Items.Get<WeaponItemDescription>(weaponStack.Id).WeaponId;
            if (!string.IsNullOrEmpty(weaponStack.GetPerkId(context.Player, character.Context.Arguments)))
            {
                return false;
            }

            return context.References.WeaponViews[weaponId].HasPerk;
        }
    }
}
