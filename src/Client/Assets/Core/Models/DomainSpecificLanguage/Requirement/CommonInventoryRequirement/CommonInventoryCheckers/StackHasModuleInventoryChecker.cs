// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.CommonInventoryRequirement.CommonInventoryCheckers.StackHasModuleInventoryChecker
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.Reward.CommonStackReward;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Identified;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.WeaponSlots;
using Core.Models.Typed;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement.CommonInventoryRequirement.CommonInventoryCheckers
{
    public class StackHasModuleInventoryChecker : TypedDescription, ICommonInventoryChecker, ITypedDescription, IDescription, IIdentified, ITyped
    {
        private readonly string _moduleId;

        // PORTED_RVA: 0x47831d4
        public StackHasModuleInventoryChecker(IDictionary<string, object> descrNode) : base(string.Empty, descrNode)
        {
            _moduleId = descrNode.GetString("module_id", "");
        }

        // PORTED_RVA: 0x4783278
        public bool Check(IEntity entity, IEnumerable<InventoryStackContext> stacks)
        {
            foreach (InventoryStackContext stackContext in stacks)
            {
                if (stackContext.Stack is WeaponInventoryStack weaponStack)
                {
                    foreach (KeyValuePair<string, WeaponSlot> slot in weaponStack.Slots)
                    {
                        if (slot.Value.CurrentModule.Id == _moduleId)
                        {
                            return true;
                        }
                    }
                }
            }
            return false;
        }
    }
}
