// PORTED_CLASS: Assets.Core.Models.Tool.TagDurabilityTool
using System;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.InventoryStack;

namespace Assets.Core.Models.Tool
{
    public class TagDurabilityTool : Tool<IDurabilityInventoryStack>
    {
        // PORTED_RVA: 0x5b9bed8
        public override bool IsBroken => _stack.Durability == 0;

        // PORTED_RVA: 0x5b9b258
        public TagDurabilityTool(ToolDescription description, IDurabilityInventoryStack stack)
            : base(description, stack)
        {
        }

        // PORTED_RVA: 0x5b9bf88
        public override void Update(double deltaTime)
        {
        }

        // PORTED_RVA: 0x5b9bf8c
        public override void Activate()
        {
        }

        // PORTED_RVA: 0x5b9bf90
        public override void Deactivate()
        {
        }

        // PORTED_RVA: 0x5b9bf94
        protected override void OnUse(IEntity entity, IArguments arguments, float modifier)
        {
            int durabilityDiff = (int)Math.Round(-Description.DurabilityPrice * modifier);
            _stack.ChangeDurability(durabilityDiff);
            if (_stack.Durability == 0 && _stack.DurabilityStackDescription.Brokeable)
            {
                IInventories inventories = entity.Get<IInventories>("inventories");
                IInventories equip = entity.Get<IInventories>("equip");
                if (!inventories.RemoveStack(_stack))
                {
                    equip.RemoveStack(_stack);
                }
            }
        }
    }
}
