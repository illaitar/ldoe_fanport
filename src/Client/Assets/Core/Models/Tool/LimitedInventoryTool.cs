// PORTED_CLASS: Assets.Core.Models.Tool.LimitedInventoryTool
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels.InventoryStack;

namespace Assets.Core.Models.Tool
{
    public class LimitedInventoryTool : Tool<LimitedInventoryStack>
    {
        private bool _isUsed;

        // PORTED_RVA: 0x5b9b9f8
        public override bool IsBroken => _isUsed;

        // PORTED_RVA: 0x5b9b1f8
        public LimitedInventoryTool(ToolDescription description, LimitedInventoryStack stack)
            : base(description, stack)
        {
        }

        // PORTED_RVA: 0x5b9ba00
        public override void Update(double deltaTime)
        {
        }

        // PORTED_RVA: 0x5b9ba04
        public override void Activate()
        {
        }

        // PORTED_RVA: 0x5b9ba08
        public override void Deactivate()
        {
        }

        // PORTED_RVA: 0x5b9ba0c
        protected override void OnUse(IEntity entity, IArguments arguments, float modifier)
        {
            _isUsed = true;
            _stack.ChangeAmount(-1);
        }
    }
}
