// PORTED_CLASS: Assets.Core.Manager.ModelViews.QuickUseDroneDefaultButtonModelState
using System.Collections.Generic;
using Assets.Core.Models.Characters;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Manager.ModelViews
{
    public class QuickUseDroneDefaultButtonModelState : QuickEmptyButtonModelState
    {
        // PORTED_RVA: 0x5845320
        public QuickUseDroneDefaultButtonModelState(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x584577c
        public override bool Check(BattleContext context, CharacterModel character)
        {
            if (!TryGetDroneStack(character.TaggedEquip[SlotTag], out _))
            {
                return false;
            }

            return !IsDroneActivated(character);
        }

        // PORTED_RVA: 0x5845438
        protected bool TryGetDroneStack(TagInventoryCell cell, out IDurabilityInventoryStack stack)
        {
            stack = null;
            if (cell.IsEmpty())
            {
                return false;
            }

            if (!cell.Stack.GetDescription().Tags.Contains("drone"))
            {
                return false;
            }

            stack = (IDurabilityInventoryStack)cell.Stack;
            return true;
        }

        // PORTED_RVA: 0x58455c8
        protected bool IsDroneActivated(CharacterModel character)
        {
            return character.States["player_drone_active"].Activated;
        }
    }
}
