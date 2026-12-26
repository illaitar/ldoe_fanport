// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LocationTerrain.MajorMinorPointOfInterestController
using System.Collections.Generic;
using System.Threading.Tasks;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.LootObjects;

namespace Assets.Core.Game.Battle.Location.Generation.LocationTerrain
{
    public sealed class MajorMinorPointOfInterestController : global::Assets.Core.Any.BaseCoreController
    {
        private const string KeyReward = "key_award";
        private const string Inventories = "inventories";
        private readonly global::Assets.Core.Manager.GameManager _manager;
        private readonly global::Assets.Core.Models.Users.MajorMinorPointOfInterestModel _model;
        private readonly global::Assets.Core.Models.Users.LocationModel _locationModel;
        private readonly global::System.Collections.Generic.List<global::Assets.Core.Models.LootObjects.LootObjectModel> _lootObjects = new List<LootObjectModel>();
        private readonly global::System.Collections.Generic.HashSet<string> _keyLootObjects = new HashSet<string>();
        private readonly global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.StackToResourceConverters.IStackToResourceExchange> _converter;

        public string Id
        {
            // PORTED_RVA: 0x4b657b4
            get => _model.Description.Id;
        }

        public global::Assets.Core.Models.Location.MajorMinorPointOfInterestDescription Description
        {
            // PORTED_RVA: 0x4b657d8
            get => _model.Description;
        }

        // PORTED_RVA: 0x4b657f0
        public MajorMinorPointOfInterestController(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Models.Users.MajorMinorPointOfInterestModel majorMinorPointOfInterestModel, global::Assets.Core.Models.Users.LocationModel locationControllerLocationModel)
        {
            _manager = manager;
            _model = majorMinorPointOfInterestModel;
            _locationModel = locationControllerLocationModel;
            _converter = _manager.References.StackToResourceExchanges["exploration_event_exchange_dialog_converter"];
            Activate();
        }

        // PORTED_RVA: 0x4b65984
        protected override void OnActivate()
        {
            _model.OnExplored += OnExplored;
            _model.OnComplete += OnComplete;
            foreach (LootObjectModel lootObject in _locationModel.LootObjects)
            {
                if (_model.LootObjectAllIDs.Contains(lootObject.UId))
                {
                    CheckIsKeyLootObject(lootObject);
                    lootObject.OnUnlock += LocationObjectOnUse;
                    _lootObjects.Add(lootObject);
                }
            }
        }

        // PORTED_RVA: 0x4b66310
        private void LocationObjectOnUse(global::Assets.Core.Models.LootObjects.LootObjectModel lootObjectModel)
        {
            _model.SetLootObjectInteracted();
            foreach (IInventoryCell cell in lootObjectModel.Get<IInventories>(Inventories).Cells)
            {
                IInventoryStack stack = cell.Stack;
                if (stack != null && _converter.ContainsKey(stack.Id))
                {
                    string category = _locationModel.Id == "swamp_atv_location" ? "swamp_atv" : "exploration_2";
                    _manager.AnalyticsManager.CustomTrack(true, true, category, "event_item_get", stack.Id, stack.GetAmount(), _model.Description.Id);
                }
            }
            if (_keyLootObjects.Contains(lootObjectModel.UId))
            {
                _manager.AnalyticsManager.LocationsAnalyticsAggregatorController.CustomTrack("use_loot_objects", 1f, Id);
            }
        }

        // PORTED_RVA: 0x4b66a10
        private void OnExplored()
        {
        }

        // PORTED_RVA: 0x4b66a18
        private async void OnComplete()
        {
            await Task.Delay(2);
            ShowNotification(false);
        }

        // PORTED_RVA: 0x4b66a14
        private void ShowNotification(bool isEntrance)
        {
        }

        // PORTED_RVA: 0x4b65dc8
        private void CheckIsKeyLootObject(global::Assets.Core.Models.LootObjects.LootObjectModel lootObjectModel)
        {
            bool isKey = false;
            foreach (IInventoryCell cell in lootObjectModel.Get<IInventories>(Inventories).Cells)
            {
                IInventoryStack stack = cell.Stack;
                if (stack != null && stack.GetDescription().Tags.Contains(KeyReward))
                {
                    isKey = true;
                    break;
                }
            }
            if (isKey)
            {
                _keyLootObjects.Add(lootObjectModel.UId);
                _manager.AnalyticsManager.LocationsAnalyticsAggregatorController.CustomTrack("total_loot_objects", 1f, Id);
            }
        }

        // PORTED_RVA: 0x4b66ac0
        protected override void OnDeactivate()
        {
            _model.OnExplored -= OnExplored;
            _model.OnComplete -= OnComplete;
            foreach (LootObjectModel lootObject in _lootObjects)
            {
                lootObject.OnUnlock -= LocationObjectOnUse;
            }
            _lootObjects.Clear();
            _keyLootObjects.Clear();
        }
    }
}
