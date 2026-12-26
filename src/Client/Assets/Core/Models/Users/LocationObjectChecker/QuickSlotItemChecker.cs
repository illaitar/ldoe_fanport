// PORTED_CLASS: Assets.Core.Models.Users.LocationObjectChecker.QuickSlotItemChecker
using System.Collections.Generic;
using Assets.Core.Models.Characters;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.Reasoner;
using Extensions;

namespace Assets.Core.Models.Users.LocationObjectChecker
{
    public class QuickSlotItemChecker : LocationObjectCheckerBase
    {
        private readonly string _stackId;

        // PORTED_RVA: 0x6063d00
        public QuickSlotItemChecker(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _stackId = descrNode.GetString("stack_id", "");
        }

        // PORTED_RVA: 0x6063d9c
        protected override bool OnCheck(BattleContext context, ILocationObject owner, ILocationObject target, IReasoner reasoner)
        {
            CharacterModel characterModel = (CharacterModel)owner;
            if (!characterModel.TaggedEquip.ContainsKey(context.ManagerModelView.ActiveQuickSlotTag))
            {
                return false;
            }
            IInventoryStack stack = characterModel.TaggedEquip[context.ManagerModelView.ActiveQuickSlotTag].Stack;
            if (stack == null)
            {
                return false;
            }
            return stack.Id == _stackId;
        }
    }
}
