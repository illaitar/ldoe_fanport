// PORTED_CLASS: LdoeClient.Models.Battle.Entities.Components.WorkbenchComponentModel
using Framework.Legacy.Core.Now;
using Framework.Legacy.Ecs.Timers;
using LdoeClient.Models.Fields;
using LdoeClient.Models.Inventories;
using Models.Model.InventoryInfoAgents;
using Models.Model.WorkbenchDescription;

namespace LdoeClient.Models.Battle.Entities.Components
{
    public class WorkbenchComponentModel : BaseWorkbenchComponentModel
    {
        private readonly ILongField _endTs;

        // PORTED_RVA: 0x8a59560
        public override string WorkbenchType
        {
            get
            {
                return "workbench";
            }
        }

        // PORTED_RVA: 0x8a595a0
        public override IWorkbenchDescription WorkbenchDescription
        {
            get
            {
                return _workbenchDescription;
            }
        }

        // PORTED_RVA: 0x8a56ec4
        public WorkbenchComponentModel(
            IInventoryInfoAgents infoAgents,
            ILongField endTs,
            IWorkbenchDescription workbenchDescription,
            INow battleNow,
            ITimers timers,
            IInventoryModel sourceInventory,
            IInventoryModel resultInventory)
            : base(infoAgents, workbenchDescription, sourceInventory, resultInventory)
        {
            _endTs = endTs;
            _processModel = new WorkbenchProcessModel(timers, SourceInventoryInfoAgent, workbenchDescription.Recipes, endTs);
        }

        // PORTED_RVA: 0x8a595a8
        public override void AddListeners()
        {
            base.AddListeners();
            _endTs.AddListener();
        }

        // PORTED_RVA: 0x8a59650
        public override void RemoveListeners()
        {
            base.RemoveListeners();
            _endTs.RemoveListener();
        }
    }
}
