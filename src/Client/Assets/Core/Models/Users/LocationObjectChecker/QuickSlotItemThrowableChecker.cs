// PORTED_CLASS: Assets.Core.Models.Users.LocationObjectChecker.QuickSlotItemThrowableChecker
using System.Collections.Generic;
using Assets.Core.Models.Characters;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.Reasoner;
using Extensions;

namespace Assets.Core.Models.Users.LocationObjectChecker
{
    public class QuickSlotItemThrowableChecker : LocationObjectCheckerBase
    {
        private readonly string _slot;

        // PORTED_RVA: 0x6063f08
        public QuickSlotItemThrowableChecker(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _slot = descrNode.GetString("slot", "");
        }

        // PORTED_RVA: 0x6063fa4
        protected override bool OnCheck(BattleContext context, ILocationObject owner, ILocationObject target, IReasoner reasoner)
        {
            TagInventoryCell cell = ((CharacterModel)owner).TaggedEquip[_slot];
            if (!cell.IsEmpty() && cell.Stack.GetDescription().ThrowData != null)
            {
                return true;
            }
            reasoner.AddReason(1, "equip item is not throwable or cell empty", null);
            return false;
        }
    }
}
