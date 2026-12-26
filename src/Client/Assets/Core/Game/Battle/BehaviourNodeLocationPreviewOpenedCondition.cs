// PORTED_CLASS: Assets.Core.Game.Battle.BehaviourNodeLocationPreviewOpenedCondition
using System.Collections.Generic;
using Assets.Core.Game.Dialogs;
using Assets.Core.Game.Dialogs.GoToLocation;
using Assets.Core.Models.Description;
using Assets.Core.Models.Users;
using Extensions;

namespace Assets.Core.Game.Battle
{
    public class BehaviourNodeLocationPreviewOpenedCondition : TypedDescription, IBehaviourConditionDescription
    {
        public string MapPointId;

        // PORTED_RVA: 0x4a475b8
        public BehaviourNodeLocationPreviewOpenedCondition(IDictionary<string, object> descrNode)
            : base(descrNode.GetString("id", ""), descrNode)
        {
            MapPointId = descrNode.GetString("map_point_id", "");
        }

        // PORTED_RVA: 0x4a4767c
        public bool Check(Player player)
        {
            if (string.IsNullOrEmpty(MapPointId))
            {
                return false;
            }

            if (BehaviourNodeDialogHelper.TryGetCurrentDialog(player, "go_to_location", out DialogController dialog) &&
                dialog is GoToLocationDialog goToLocationDialog)
            {
                return goToLocationDialog.CurrentMapPointId == MapPointId;
            }

            return false;
        }
    }
}
