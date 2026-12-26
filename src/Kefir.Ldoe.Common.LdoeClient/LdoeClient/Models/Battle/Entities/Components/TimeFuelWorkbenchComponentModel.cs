// PORTED_CLASS: LdoeClient.Models.Battle.Entities.Components.TimeFuelWorkbenchComponentModel
using Framework.Legacy.Core.Now;
using Framework.Legacy.Ecs.Timers;
using LdoeClient.Models.Fields;
using LdoeClient.Models.Inventories;
using Models.Model.InventoryInfoAgents;
using Models.Model.WorkbenchDescription;
using Models.Workbench;

namespace LdoeClient.Models.Battle.Entities.Components
{
    public class TimeFuelWorkbenchComponentModel : BaseWorkbenchComponentModel
    {
        private readonly ILongField _ts;
        private readonly ILongField _fuelTs;
        private readonly ILongField _fuelPeriod;
        private readonly IInventoryModel _fuelInventory;
        private readonly FuelWorkbenchUtils _fuelWorkbenchUtils;
        private readonly TimeFuelProcessModel _fuelProcessModel;

        // PORTED_RVA: 0x8a58670
        public override string WorkbenchType
        {
            get
            {
                return "time_fuel_workbench";
            }
        }

        // PORTED_RVA: 0x8a586b0
        public IInventoryModel FuelInventory
        {
            get
            {
                return _fuelInventory;
            }
        }

        // PORTED_RVA: 0x8a586b8
        public TimeFuelProcessModel FuelProcessModel
        {
            get
            {
                return _fuelProcessModel;
            }
        }

        // PORTED_RVA: 0x8a586c0
        public override IWorkbenchDescription WorkbenchDescription
        {
            get
            {
                return _workbenchDescription;
            }
        }

        // PORTED_RVA: 0x8a57010
        public TimeFuelWorkbenchComponentModel(
            IInventoryInfoAgents infoAgents,
            ILongField ts,
            ILongField fuelTs,
            ILongField fuelPeriod,
            IFuelWorkbenchDescription workbenchDescription,
            INow battleNow,
            ITimers timers,
            IInventoryModel sourceInventory,
            IInventoryModel resultInventory,
            IInventoryModel fuelInventory)
            : base(infoAgents, workbenchDescription, sourceInventory, resultInventory)
        {
            _ts = ts;
            _fuelTs = fuelTs;
            _fuelPeriod = fuelPeriod;
            _fuelInventory = fuelInventory;
            _fuelWorkbenchUtils = new FuelWorkbenchUtils(
                workbenchDescription,
                _fuelInventory.InventoryForServerModel,
                SourceInventoryInfoAgent,
                ResultInventory.InventoryForServerModel);
            _processModel = new TimeFuelWorkbenchProcessModel(timers, _fuelWorkbenchUtils, ts, fuelTs);
            _fuelProcessModel = new TimeFuelProcessModel(timers, fuelTs, fuelPeriod);
        }

        // PORTED_RVA: 0x8a586c8
        public override void AddListeners()
        {
            base.AddListeners();
            _ts.AddListener();
            _fuelTs.AddListener();
            _fuelPeriod.AddListener();
            _fuelProcessModel.AddListener();
        }

        // PORTED_RVA: 0x8a58848
        public override void RemoveListeners()
        {
            base.RemoveListeners();
            _ts.RemoveListener();
            _fuelTs.RemoveListener();
            _fuelPeriod.RemoveListener();
            _fuelProcessModel.RemoveListener();
        }
    }
}
