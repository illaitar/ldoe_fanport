// PORTED_CLASS: Assets.Core.Models.Tool.DefaultTool
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels.InventoryStack;

namespace Assets.Core.Models.Tool
{
    public class DefaultTool : Tool<IInventoryStack>
    {
        // PORTED_RVA: 0x5b9b464
        public override bool IsBroken => false;

        // PORTED_RVA: 0x5b9a954
        public DefaultTool(ToolDescription description, IInventoryStack stack)
            : base(description, stack)
        {
        }

        // PORTED_RVA: 0x5b9b46c
        public override void Update(double deltaTime)
        {
        }

        // PORTED_RVA: 0x5b9b470
        public override void Activate()
        {
        }

        // PORTED_RVA: 0x5b9b474
        public override void Deactivate()
        {
        }

        // PORTED_RVA: 0x5b9b478
        protected override void OnUse(IEntity entity, IArguments arguments, float modifier)
        {
        }
    }
}
