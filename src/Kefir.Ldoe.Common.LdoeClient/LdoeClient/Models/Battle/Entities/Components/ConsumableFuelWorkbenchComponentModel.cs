// PORTED_CLASS: LdoeClient.Models.Battle.Entities.Components.ConsumableFuelWorkbenchComponentModel
using Framework.Legacy.Core.Now;
using Framework.Legacy.Ecs.Timers;
using LdoeClient.Models.Fields;
using LdoeClient.Models.Inventories;
using Models.Model.InventoryInfoAgents;
using Models.Model.WorkbenchDescription;
using Models.Workbench;

namespace LdoeClient.Models.Battle.Entities.Components
{
    public class ConsumableFuelWorkbenchComponentModel : BaseWorkbenchComponentModel
    {
        private readonly ILongField _ts;
        private readonly ILongField _fuelPeriod;
        private readonly ILongField _fuelTime;
        private readonly ILongField _processedTime;
        private readonly IInventoryModel _fuelInventory;
        private readonly FuelWorkbenchUtils _fuelWorkbenchUtils;
        private readonly ConsumableFuelProcessModel _fuelProcessModel;

        // PORTED_RVA: 0x8a51b08
        public override string WorkbenchType
        {
            get
            {
                return "consumable_fuel_workbench";
            }
        }

        // PORTED_RVA: 0x8a51b48
        public IInventoryModel FuelInventory
        {
            get
            {
                return _fuelInventory;
            }
        }

        // PORTED_RVA: 0x8a51b50
        public ConsumableFuelProcessModel FuelProcessModel
        {
            get
            {
                return _fuelProcessModel;
            }
        }

        // PORTED_RVA: 0x8a51b58
        public override IWorkbenchDescription WorkbenchDescription
        {
            get
            {
                return _workbenchDescription;
            }
        }

        // PORTED_RVA: 0x8a517d0
        public ConsumableFuelWorkbenchComponentModel(
            IInventoryInfoAgents infoAgents,
            ILongField ts,
            ILongField fuelPeriod,
            ILongField fuelTime,
            ILongField processedTime,
            IFuelWorkbenchDescription workbenchDescription,
            INow battleNow,
            ITimers timers,
            IInventoryModel sourceInventory,
            IInventoryModel resultInventory,
            IInventoryModel fuelInventory)
            : base(infoAgents, workbenchDescription, sourceInventory, resultInventory)
        {
            _ts = ts;
            _fuelPeriod = fuelPeriod;
            _fuelTime = fuelTime;
            _processedTime = processedTime;
            _fuelInventory = fuelInventory;
            _fuelWorkbenchUtils = new FuelWorkbenchUtils(
                workbenchDescription,
                _fuelInventory.InventoryForServerModel,
                SourceInventoryInfoAgent,
                ResultInventory.InventoryForServerModel);
            _processModel = new ConsumableFuelWorkbenchProcessModel(timers, _fuelWorkbenchUtils, ts, fuelTime, processedTime);
            _fuelProcessModel = new ConsumableFuelProcessModel(timers, ts, fuelTime, fuelPeriod);
        }

        // PORTED_RVA: 0x8a51b60
        public override void AddListeners()
        {
            base.AddListeners();
            _ts.AddListener();
            _fuelTime.AddListener();
            _processedTime.AddListener();
            _fuelPeriod.AddListener();
            _fuelProcessModel.AddListener();
        }

        // PORTED_RVA: 0x8a51d40
        public override void RemoveListeners()
        {
            base.RemoveListeners();
            _ts.RemoveListener();
            _fuelTime.RemoveListener();
            _processedTime.RemoveListener();
            _fuelPeriod.RemoveListener();
            _fuelProcessModel.RemoveListener();
        }
    }
}
