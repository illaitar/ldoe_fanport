// PORTED_CLASS: Assets.Core.Models.Tool.OverheatStackTool
using System;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.InventoryStack;

namespace Assets.Core.Models.Tool
{
    public class OverheatStackTool : Tool<OverheatInventoryStack>
    {
        // PORTED_RVA: 0x5b9ba3c
        public override bool IsBroken => _stack.Durability == 0;

        // PORTED_RVA: 0x5b9b198
        public OverheatStackTool(ToolDescription description, OverheatInventoryStack stack)
            : base(description, stack)
        {
        }

        // PORTED_RVA: 0x5b9ba98
        public override void Update(double deltaTime)
        {
            _stack.AddRotation(deltaTime);
        }

        // PORTED_RVA: 0x5b9bab0
        public override void Activate()
        {
            _stack.ActiveState = true;
        }

        // PORTED_RVA: 0x5b9bacc
        public override void Deactivate()
        {
            _stack.ActiveState = false;
        }

        // PORTED_RVA: 0x5b9bae4
        protected override void OnUse(IEntity entity, IArguments arguments, float modifier)
        {
            int durabilityDiff = (int)Math.Round(-Description.DurabilityPrice * modifier);
            _stack.ChangeDurability(durabilityDiff);
            if (_stack.Durability == 0 && _stack.DurabilityStackDescription.Brokeable)
            {
                IInventories inventories = entity.Get<IInventories>("inventories");
                IInventories equip = entity.Get<IInventories>("equip");
                inventories.RemoveStack(_stack);
                equip.RemoveStack(_stack);
            }
        }
    }
}
