// PORTED_CLASS: Assets.Core.Manager.LocalCommands.SkipWorkbenchLocalCommand
using System.Collections.Generic;
using Assets.Core.Any;
using Extensions;
using Assets.Core.Manager.ServerCommands;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.Builder.Workbench;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Users;

namespace Assets.Core.Manager.LocalCommands
{
    public class SkipWorkbenchLocalCommand : ClientLocalCommand
    {
        private readonly string _locationId;
        private readonly string _buildingId;
        private readonly string _playerWorkbenchId;

        // PORTED_RVA: 0x585ebb0
        public override string Type => "skip_workbench_local_command";

        // PORTED_RVA: 0x585ebf0
        public SkipWorkbenchLocalCommand(GameManager manager, IDictionary<string, object> initNode) : base(manager, initNode)
        {
            _locationId = initNode.GetString("location", "");
            _buildingId = initNode.GetString("building", "");
            _playerWorkbenchId = initNode.GetString("player_workbench", null) ?? (string.IsNullOrEmpty(_buildingId) ? initNode.GetString("workbench", "") : string.Empty);
        }

        // PORTED_RVA: 0x585ed5c
        public SkipWorkbenchLocalCommand(IEntity entity, IClientCommand clientCommand, IWorkbench workbench, string locationId) : base(entity, clientCommand)
        {
            _locationId = locationId;
            _buildingId = workbench.WorkbenchGuid;
            _playerWorkbenchId = entity.Context.Player.PlayerWorkbenches.GetPlayerWorkbenchId(workbench);
        }

        // PORTED_RVA: 0x585eefc
        protected override void OnExecute()
        {
            var (_, workbench) = GetWorkbench();
            if (workbench != null && workbench.CheckAward())
            {
                workbench.Skip();
            }
        }

        // PORTED_RVA: 0x585f010
        private (LocationModel, IWorkbench) GetWorkbench()
        {
            if (!Entity.Context.GlobalMap.TryGetLocation(_locationId, out LocationModel locationModel))
            {
                return (null, null);
            }
            if (!string.IsNullOrEmpty(_playerWorkbenchId) && Entity.Context.Player.PlayerWorkbenches.TryGetExistingPlayerWorkbench(_playerWorkbenchId, out IWorkbench workbench))
            {
                return (locationModel, workbench);
            }
            if (!locationModel.BuilderModel.Furnitures.TryGetBuilding(_buildingId, out IBuilding building))
            {
                return (null, null);
            }
            return (locationModel, building.TryGet<IWorkbench>("workbench"));
        }

        // PORTED_RVA: 0x585f390
        protected override void OnSerialize(ISerializeWriter writer)
        {
            base.OnSerialize(writer);
            writer.NextValue();
            writer.WriteKeyValue("location", _locationId);
            writer.NextValue();
            writer.WriteKeyValue("building", _buildingId);
            writer.NextValue();
            writer.WriteKeyValue("player_workbench", _playerWorkbenchId);
        }
    }
}
