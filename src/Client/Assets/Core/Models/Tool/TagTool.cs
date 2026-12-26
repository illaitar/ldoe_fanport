// PORTED_CLASS: Assets.Core.Models.Tool.TagTool
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.InventoryStack;

namespace Assets.Core.Models.Tool
{
    public class TagTool : Tool<IInventoryStack>
    {
        private bool _isUsed;

        // PORTED_RVA: 0x5b9c458
        public override bool IsBroken => _isUsed;

        // PORTED_RVA: 0x5b9c460
        public TagTool(ToolDescription description, IInventoryStack stack)
            : base(description, stack)
        {
        }

        // PORTED_RVA: 0x5b9c4c0
        public override void Update(double deltaTime)
        {
        }

        // PORTED_RVA: 0x5b9c4c4
        public override void Activate()
        {
        }

        // PORTED_RVA: 0x5b9c4c8
        public override void Deactivate()
        {
        }

        // PORTED_RVA: 0x5b9c4cc
        protected override void OnUse(IEntity entity, IArguments arguments, float modifier)
        {
            _isUsed = true;
            IInventories inventories = entity.Get<IInventories>("inventories");
            IInventories equip = entity.Get<IInventories>("equip");
            if (!inventories.RemoveStack(_stack))
            {
                equip.RemoveStack(_stack);
            }
        }
    }
}
