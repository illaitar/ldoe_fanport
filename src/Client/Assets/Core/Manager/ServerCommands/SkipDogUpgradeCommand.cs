// PORTED_CLASS: Assets.Core.Manager.ServerCommands.SkipDogUpgradeCommand
using System;
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.Builder.Workbench;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Users;
using Extensions;
using Framework.Legacy.Core.Message;
using Framework.Legacy.Core.Value;
using Models.Message;

namespace Assets.Core.Manager.ServerCommands
{
    public class SkipDogUpgradeCommand : ClientCommand
    {
        private string _resourceId;
        private int _skipAmount;
        private readonly string _locationId;
        private readonly string _buildingId;
        private readonly int _inventoryIndex;
        private readonly int _cellIndex;
        private readonly int _stackUid;
        private readonly string _itemAnalytics = "skip_dog_upgrade";
        private readonly string _currency = "coins";
        private readonly string _placeAnalytics;
        private readonly long _ts;

        // PORTED_RVA: 0x57e7bd4
        public event Action<PetInventoryStack> OnPetUpgraded;

        // PORTED_RVA: 0x57e7b94
        public override string Type => "skip_dog_upgrade_command";

        // PORTED_RVA: 0x57e7d34
        public SkipDogUpgradeCommand(Player player, IDictionary<string, object> initNode) : base(player)
        {
            _locationId = initNode.GetString("location", "");
            _buildingId = initNode.GetString("building", "");
            _inventoryIndex = initNode.GetInt("inventory_index", 0);
            _cellIndex = initNode.GetInt("cell_index", 0);
            _stackUid = initNode.GetInt("stack_uid", 0);
            _ts = initNode.GetLong("ts", 0L);
            _placeAnalytics = initNode.GetString("place_analytics", "");
        }

        // PORTED_RVA: 0x57e7f48
        public SkipDogUpgradeCommand(string placeAnalytics, Player player, int skipAmount, string resourceId, string locationId, string buildingId, int inventoryIndex, int cellIndex, int stackUid) : base(player)
        {
            _skipAmount = skipAmount;
            _resourceId = resourceId;
            _locationId = locationId;
            _buildingId = buildingId;
            _placeAnalytics = placeAnalytics;
            _inventoryIndex = inventoryIndex;
            _cellIndex = cellIndex;
            _stackUid = stackUid;
            _ts = (long)player.TsNow.Now;
            CrashlyticsManager.SpendGold(_itemAnalytics);
        }

        // PORTED_RVA: 0x57e8130
        public override void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            writer.WriteKeyValue("type", Type);
            writer.NextValue();
            writer.WriteKeyValue("location", _locationId);
            writer.NextValue();
            writer.WriteKeyValue("building", _buildingId);
            writer.NextValue();
            writer.WriteKeyValue("inventory_index", _inventoryIndex);
            writer.NextValue();
            writer.WriteKeyValue("cell_index", _cellIndex);
            writer.NextValue();
            writer.WriteKeyValue("stack_uid", _stackUid);
            writer.NextValue();
            writer.WriteKeyValue("ts", _ts);
            writer.NextValue();
            writer.WriteKeyValue("place_analytics", _placeAnalytics);
            writer.WriteDictionaryEnd();
        }

        // PORTED_RVA: 0x57e88d8
        protected override bool Check(IValue value)
        {
            return true;
        }

        // PORTED_RVA: 0x57e88e0
        protected override void OnExecute(IValue value)
        {
            if (_player.Context.GlobalMap.TryGetLocation(_locationId, out LocationModel location) && location.BuilderModel.Furnitures.TryGetBuilding(_buildingId, out IBuilding building))
            {
                PetWorkbench petWorkbench = building.TryGet<PetWorkbench>("workbench");
                if (petWorkbench == null)
                {
                    return;
                }
                ChildPetInventoryStack inventoryStack = petWorkbench.GetInventoryStack(_inventoryIndex, _cellIndex);
                if (inventoryStack == null)
                {
                    return;
                }
                if (petWorkbench.CheckSkipUpgrade(_player, _inventoryIndex, _cellIndex) && inventoryStack.Uid == _stackUid)
                {
                    PetInventoryStack obj = petWorkbench.UpgradePet(_player, _inventoryIndex, _cellIndex);
                    OnPetUpgraded?.Invoke(obj);
                }
            }
            _player.Context.AnalyticsManager.SpendGoldEvent(_ts, _currency, _placeAnalytics, _itemAnalytics, _skipAmount);
        }

        // PORTED_RVA: 0x57e8bd8
        protected override void OnFailExecute()
        {
        }

        // PORTED_RVA: 0x57e8bdc
        public override bool CheckValidation(IValue value)
        {
            return value.AsString() == "validation_error";
        }

        // PORTED_RVA: 0x57e8c9c
        public override IMessage GetMessage()
        {
            return new DecreaseResourceMessage(_resourceId, _skipAmount);
        }
    }
}
