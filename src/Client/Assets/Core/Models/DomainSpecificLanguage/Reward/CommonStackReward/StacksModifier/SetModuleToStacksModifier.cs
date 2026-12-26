// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.CommonStackReward.StacksModifier.SetModuleToStacksModifier
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Identified;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Core.Models.Typed;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward.CommonStackReward.StacksModifier
{
    public class SetModuleToStacksModifier : TypedDescription, IStacksModifier, ITypedDescription, IDescription, IIdentified, ITyped
    {
        private readonly string _slot;
        private readonly string _module;

        // PORTED_RVA: 0x473fea0
        public SetModuleToStacksModifier(IDictionary<string, object> descrNode)
            : base(string.Empty, descrNode)
        {
            _slot = descrNode.GetString("slot", "");
            _module = descrNode.GetString("module", "");
        }

        // PORTED_RVA: 0x473ff84
        public void Modify(IEntity entity, ref InventoryStackContext stackContext)
        {
            if (stackContext.Stack is WeaponInventoryStack stack)
            {
                stack.SetModule(_slot, _module);
            }
        }
    }
}
