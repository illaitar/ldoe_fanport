// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.CommonStackReward.StacksModifier.SetModulesToStacksModifier
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Identified;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Core.Models.Typed;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward.CommonStackReward.StacksModifier
{
    public class SetModulesToStacksModifier : TypedDescription, IStacksModifier, ITypedDescription, IDescription, IIdentified, ITyped
    {
        private readonly Dictionary<string, string> _slots;

        // PORTED_RVA: 0x4740010
        public SetModulesToStacksModifier(IDictionary<string, object> descrNode)
            : base(string.Empty, descrNode)
        {
            _slots = descrNode.GetDictionaryStringString("slots");
        }

        // PORTED_RVA: 0x474009c
        public void Modify(IEntity entity, ref InventoryStackContext stackContext)
        {
            if (stackContext.Stack is WeaponInventoryStack stack)
            {
                stack.SetModules(_slots);
            }
        }
    }
}
