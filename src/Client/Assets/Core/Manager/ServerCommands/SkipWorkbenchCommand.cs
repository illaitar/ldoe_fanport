// PORTED_CLASS: Assets.Core.Manager.ServerCommands.SkipWorkbenchCommand
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Assets.Core.Any;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.Builder.Workbench;
using Assets.Core.Models.PlayerInventories;
using Assets.Core.Models.Users;
using Extensions;
using Framework.Legacy.Core.Message;
using Framework.Legacy.Core.Value;
using Models.Message;

namespace Assets.Core.Manager.ServerCommands
{
    public class SkipWorkbenchCommand : ClientCommand
    {
        private string _actionGuid;
        private readonly string _resourceId;
        private readonly int _skipAmount;
        private readonly string _locationId;
        private readonly string _buildingId;
        private readonly string _workbenchId;
        private readonly string _playerWorkbenchId;
        private readonly int _workbenchIndex;
        private readonly string _currency = "coins";
        private readonly string _itemAnalytics;
        private readonly string _placeAnalytics;
        private readonly long _ts;

        // PORTED_RVA: 0x57e9508
        public override string Type => "skip_workbench_command";

        // PORTED_RVA: 0x57e9548
        public SkipWorkbenchCommand(Player player, IDictionary<string, object> initNode) : base(player)
        {
            _resourceId = initNode.GetString("resource_id", null);
            _skipAmount = initNode.GetInt("skip_amount", 0);
            _locationId = initNode.GetString("location", "");
            _buildingId = initNode.GetString("building", "");
            _ts = initNode.GetLong("ts", 0L);
            _placeAnalytics = initNode.GetString("place_analytics", "");
            _itemAnalytics = initNode.GetString("item_analytics", "");
            _workbenchId = initNode.GetString("workbench_id", _itemAnalytics);
            _playerWorkbenchId = initNode.GetString("player_workbench", null);
            _actionGuid = initNode.GetString("action_guid", "");
            _workbenchIndex = initNode.GetInt("workbench_index", -1);
        }

        // PORTED_RVA: 0x57e982c
        public SkipWorkbenchCommand(string placeAnalytics, IWorkbench workbench, Player player, int skipAmount, string locationId, string buildingId, int workbenchIndex = -1) : base(player)
        {
            _skipAmount = skipAmount;
            _locationId = locationId;
            _buildingId = buildingId;
            _playerWorkbenchId = player.PlayerWorkbenches.GetPlayerWorkbenchId(workbench);
            _resourceId = workbench.SkipResourceId;
            _placeAnalytics = placeAnalytics;
            _workbenchIndex = workbenchIndex;
            _workbenchId = workbench.Description.Id;
            _itemAnalytics = _workbenchId;
            _ts = (long)player.TsNow.Now;
            _actionGuid = Guid.NewGuid().ToString();
            CrashlyticsManager.SpendGold("skip_workbench:" + _workbenchId);
        }

        // PORTED_RVA: 0x57e9bc4
        protected override bool Check(IValue value)
        {
            return true;
        }

        // PORTED_RVA: 0x57e9bcc
        protected override async void OnExecute(IValue value)
        {
            (_, IWorkbench workbench) = GetWorkbench();
            if (workbench != null && workbench.CheckAward())
            {
                await Task.Yield();
                await workbench.Skip();
            }
            _player.Context.AnalyticsManager.SpendGoldEvent(_ts, _currency, _placeAnalytics, _itemAnalytics, _skipAmount);
        }

        // PORTED_RVA: 0x57e9c74
        private (LocationModel, IWorkbench) GetWorkbench()
        {
            if (!_player.Context.GlobalMap.TryGetLocation(_locationId, out LocationModel location))
            {
                return (null, null);
            }
            PlayerWorkbenchesModel playerWorkbenches = _player.PlayerWorkbenches;
            if (!string.IsNullOrEmpty(_playerWorkbenchId) && playerWorkbenches.TryGetExistingPlayerWorkbench(_playerWorkbenchId, out IWorkbench workbench))
            {
                return (location, workbench);
            }
            if (location.BuilderModel.Furnitures.TryGetBuilding(_buildingId, out IBuilding building))
            {
                string id = _workbenchIndex < 0 ? "workbench" : $"workbench_{_workbenchIndex}";
                workbench = building.TryGet<IWorkbench>(id);
                if (workbench != null)
                {
                    return (location, workbench);
                }
            }
            if (_playerWorkbenchId == null && playerWorkbenches.TryGetExistingPlayerWorkbench(_workbenchId, out workbench))
            {
                return (location, workbench);
            }
            return (null, null);
        }

        // PORTED_RVA: 0x57e9fdc
        protected override void OnFailExecute()
        {
        }

        // PORTED_RVA: 0x57e9fe0
        public override bool CheckValidation(IValue value)
        {
            return value.AsString() == "validation_error";
        }

        // PORTED_RVA: 0x57ea0a0
        public override IMessage GetMessage()
        {
            (LocationModel location, IWorkbench workbench) = GetWorkbench();
            if (workbench == null)
            {
                return new DecreaseResourceMessage(_resourceId, _skipAmount);
            }
            return workbench.ServerWorkbenchAdapter.GetSkipMessage(location.Id, workbench.WorkbenchGuid, _resourceId, _skipAmount, _actionGuid);
        }

        // PORTED_RVA: 0x57ea2ac
        public override void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            writer.WriteKeyValue("type", Type);
            writer.NextValue();
            writer.WriteKeyValue("resource_id", _resourceId);
            writer.NextValue();
            writer.WriteKeyValue("skip_amount", _skipAmount);
            writer.NextValue();
            writer.WriteKeyValue("location", _locationId);
            writer.NextValue();
            writer.WriteKeyValue("building", _buildingId);
            writer.NextValue();
            writer.WriteKeyValue("ts", _ts);
            writer.NextValue();
            writer.WriteKeyValue("place_analytics", _placeAnalytics);
            writer.NextValue();
            writer.WriteKeyValue("item_analytics", _itemAnalytics);
            writer.NextValue();
            writer.WriteKeyValue("workbench_id", _workbenchId);
            if (_playerWorkbenchId != null)
            {
                writer.NextValue();
                writer.WriteKeyValue("player_workbench", _playerWorkbenchId);
            }
            writer.NextValue();
            writer.WriteKeyValue("action_guid", _actionGuid);
            writer.NextValue();
            writer.WriteKeyValue("workbench_index", _workbenchIndex);
            writer.WriteDictionaryEnd();
        }
    }
}
