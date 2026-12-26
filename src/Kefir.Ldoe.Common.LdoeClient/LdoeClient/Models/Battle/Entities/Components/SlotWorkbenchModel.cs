// PORTED_CLASS: LdoeClient.Models.Battle.Entities.Components.SlotWorkbenchModel
using Framework.Legacy.Core.Now;
using Framework.Legacy.Ecs.Timers;
using LdoeClient.Models.Battle.ItemsCollection;
using LdoeClient.Models.Battle.Updater;
using LdoeClient.Models.Fields;
using LdoeClient.Models.Inventories;
using LdoeClient.Utils;
using Models.Entities;
using Models.Model.Business;
using Models.Model.CharacterDescription;
using Models.Model.DescribedLong;
using Models.Model.InventoryInfoAgents;
using Models.Model.WorkbenchDescription;

namespace LdoeClient.Models.Battle.Entities.Components
{
    public class SlotWorkbenchModel : ISlotWorkbenchModel
    {
        private readonly ISlotWorkbenchEntity _entity;
        private readonly INow _battleNow;
        private readonly ITimers _timers;
        private readonly IInventoriesModel _inventories;
        private readonly InfoAgentsComponent _infoAgentsComponent;
        private readonly IWorkbenchComponentModel _workbenchComponent;
        private readonly ItemsCollectionModels _itemsCollectionModels;

        // PORTED_RVA: 0x8a557bc
        public ICharacterDescription Character
        {
            get
            {
                return _entity.Character.Value;
            }
        }

        // PORTED_RVA: 0x8a56e20
        public IInventoryInfoAgents InventoryInfoAgents
        {
            get
            {
                return _entity.InventoryInfoAgents;
            }
        }

        // PORTED_RVA: 0x8a572b8
        public string Id
        {
            get
            {
                return _entity.Id;
            }
        }

        // PORTED_RVA: 0x8a57358
        public IWorkbenchComponentModel WorkbenchComponent
        {
            get
            {
                return _workbenchComponent;
            }
        }

        // PORTED_RVA: 0x8a57360
        public ItemsCollectionModels ItemsCollectionModels
        {
            get
            {
                return _itemsCollectionModels;
            }
        }

        // PORTED_RVA: 0x8a55058
        public SlotWorkbenchModel(IUpdater<IBattleCharacterEntity> mainUpdater, ISlotWorkbenchEntity entity, INow battleNow, ITimers timers)
        {
            _entity = entity;
            _battleNow = battleNow;
            _timers = timers;
            _inventories = new InventoriesModel(
                _entity.Id,
                mainUpdater,
                _entity.Inventories,
                LogChannel.SYNC_INVENTORIES,
                new EmptyBusinessGradeChecker());
            _infoAgentsComponent = new InfoAgentsComponent(_entity.Id, _entity.Inventories, _entity.InventoryInfoAgents, Character);
            _infoAgentsComponent.Init();
            ICharacterDescription character = _entity.Character.Value;
            if (character.WorkbenchDescription != null)
            {
                _workbenchComponent = CreateWorkbenchComponentModel(mainUpdater, character.WorkbenchDescription);
            }
            else if (character.TimeFuelWorkbenchDescription != null)
            {
                _workbenchComponent = CreateTimeFuelWorkbenchComponentModel(mainUpdater, character.TimeFuelWorkbenchDescription);
            }
            else
            {
                _workbenchComponent = CreateConsumableFuelWorkbenchComponentModel(mainUpdater, character.ConsumableFuelWorkbenchDescription);
            }

            _itemsCollectionModels = new ItemsCollectionModels(_entity.ItemsCollections);
        }

        // PORTED_RVA: 0x8a568b8
        private IWorkbenchComponentModel CreateWorkbenchComponentModel(IUpdater<IBattleCharacterEntity> mainUpdater, IWorkbenchDescription workbenchDescription)
        {
            LongField endTs = new LongField(mainUpdater, GetLongByKey(workbenchDescription.Ts.Id));
            IInventoryModel sourceInventory = _inventories.GetInventory(workbenchDescription.SourceInventory.Id);
            IInventoryModel resultInventory = _inventories.GetInventory(workbenchDescription.ResultInventory.Id);
            return new WorkbenchComponentModel(
                InventoryInfoAgents,
                endTs,
                workbenchDescription,
                _battleNow,
                _timers,
                sourceInventory,
                resultInventory);
        }

        // PORTED_RVA: 0x8a56140
        private IWorkbenchComponentModel CreateTimeFuelWorkbenchComponentModel(IUpdater<IBattleCharacterEntity> mainUpdater, ITimeFuelWorkbenchDescription fuelDescription)
        {
            LongField ts = new LongField(mainUpdater, GetLongByKey(fuelDescription.Ts.Id));
            LongField fuelTs = new LongField(mainUpdater, GetLongByKey(fuelDescription.FuelTs.Id));
            LongField fuelPeriod = new LongField(mainUpdater, GetLongByKey(fuelDescription.FuelPeriod.Id));
            IInventoryModel sourceInventory = _inventories.GetInventory(fuelDescription.SourceInventory.Id);
            IInventoryModel resultInventory = _inventories.GetInventory(fuelDescription.ResultInventory.Id);
            IInventoryModel fuelInventory = _inventories.GetInventory(fuelDescription.FuelInventory.Id);
            return new TimeFuelWorkbenchComponentModel(
                InventoryInfoAgents,
                ts,
                fuelTs,
                fuelPeriod,
                fuelDescription,
                _battleNow,
                _timers,
                sourceInventory,
                resultInventory,
                fuelInventory);
        }

        // PORTED_RVA: 0x8a558d4
        private IWorkbenchComponentModel CreateConsumableFuelWorkbenchComponentModel(IUpdater<IBattleCharacterEntity> mainUpdater, IConsumableFuelWorkbenchDescription fuelDescription)
        {
            LongField ts = new LongField(mainUpdater, GetLongByKey(fuelDescription.Ts.Id));
            LongField fuelTime = new LongField(mainUpdater, GetLongByKey(fuelDescription.FuelTime.Id));
            LongField processedTime = new LongField(mainUpdater, GetLongByKey(fuelDescription.ProcessedTime.Id));
            LongField fuelPeriod = new LongField(mainUpdater, GetLongByKey(fuelDescription.FuelPeriod.Id));
            IInventoryModel sourceInventory = _inventories.GetInventory(fuelDescription.SourceInventory.Id);
            IInventoryModel resultInventory = _inventories.GetInventory(fuelDescription.ResultInventory.Id);
            IInventoryModel fuelInventory = _inventories.GetInventory(fuelDescription.FuelInventory.Id);
            return new ConsumableFuelWorkbenchComponentModel(
                InventoryInfoAgents,
                ts,
                fuelPeriod,
                fuelTime,
                processedTime,
                fuelDescription,
                _battleNow,
                _timers,
                sourceInventory,
                resultInventory,
                fuelInventory);
        }

        // PORTED_RVA: 0x8a56cfc
        public IDescribedLong GetLongByKey(string key)
        {
            return _entity.Longs[key];
        }

        // PORTED_RVA: 0x8a57368
        public void AddListener()
        {
            _inventories.Init();
            _workbenchComponent.AddListeners();
            _itemsCollectionModels.AddListeners();
        }

        // PORTED_RVA: 0x8a57490
        public void RemoveListener()
        {
            _inventories.Dispose();
            _infoAgentsComponent.Dispose();
            _workbenchComponent.RemoveListeners();
            _itemsCollectionModels.RemoveListeners();
        }
    }
}
