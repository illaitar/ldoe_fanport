// PORTED_CLASS: Assets.Core.Game.GlobalMap.Models.GlobalMapEvent.GlobalMapEventDescription
using System.Linq;
using Extensions;

namespace Assets.Core.Game.GlobalMap.Models.GlobalMapEvent
{
    public abstract class GlobalMapEventDescription : global::Assets.Core.Models.Description.TypedDescription, global::Assets.Core.Game.GlobalMap.Models.GlobalMapEvent.IGlobalMapEventDescription, global::Assets.Core.Models.Description.ITypedDescription, global::Assets.Core.Models.Description.IDescription, global::Assets.Core.Models.Identified.IIdentified, global::Core.Models.Typed.ITyped
    {
        // PORTED_RVA: 0x4849b58
        public global::System.Collections.Generic.IList<string> Locations { get; }

        // PORTED_RVA: 0x4849b60
        public string PointsGroup { get; }

        // PORTED_RVA: 0x4849b68
        public global::Assets.Core.Models.DomainSpecificLanguage.Requirement.IRequirement PlayerRequirement { get; }

        // PORTED_RVA: 0x4849b70
        public global::Assets.Core.Models.DomainSpecificLanguage.Reward.IReward PlayerReward { get; }

        // PORTED_RVA: 0x4849b78
        public global::Assets.Core.Models.DomainSpecificLanguage.Reward.IReward CompletePlayerReward { get; }

        // PORTED_RVA: 0x4849b80
        public int Level { get; }

        // PORTED_RVA: 0x4849b88
        // PORTED_RVA: 0x4849b90
        public bool IsPreset { get; protected set; }

        // PORTED_RVA: 0x4849b98
        public bool ShowOnce { get; }

        // PORTED_RVA: 0x4849ba0
        protected GlobalMapEventDescription(string id, global::System.Collections.Generic.IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Locations = descrNode.GetStringList("locations");
            PointsGroup = descrNode.GetString("points_group", "");
            PlayerRequirement = BuildTypedDescription<global::Assets.Core.Models.DomainSpecificLanguage.Requirement.IRequirement>(descrNode.TryGetNode("player_requirement"));
            PlayerReward = BuildTypedDescription<global::Assets.Core.Models.DomainSpecificLanguage.Reward.IReward>(descrNode.TryGetNode("player_reward"));
            CompletePlayerReward = BuildTypedDescription<global::Assets.Core.Models.DomainSpecificLanguage.Reward.IReward>(descrNode.TryGetNode("complete_player_reward"));
            Level = descrNode.GetInt("level", 0);
            ShowOnce = descrNode.GetBool("show_once", false);
        }

        // PORTED_RVA: 0x4849dc0
        public global::System.Collections.Generic.IList<global::Assets.Core.Game.GlobalMap.Models.GlobalMapLocationDescription> GetPossibleLocations(global::Assets.Core.Models.Entity.IEntity player)
        {
            global::Assets.Core.Game.GlobalMap.Models.GlobalMapDescription globalMapDescription = player.Get<global::Assets.Core.Models.GlobalMapMovementModel.GlobalMapMovement>("global_map").GlobalMapDescription;
            return Locations.Select(locationId => globalMapDescription.Locations[locationId]).ToList();
        }

        // PORTED_RVA: 0x4849f74
        public virtual bool Check(global::Assets.Core.Models.Entity.IEntity player)
        {
            return PlayerRequirement.Check(player, null);
        }

        // PORTED_RVA: 0x484a020
        public virtual global::System.Collections.Generic.IList<int> GetPossiblePoints(global::Assets.Core.Models.Entity.IEntity player)
        {
            global::Assets.Core.Game.GlobalMap.Models.GlobalMapEvent.GlobalMapPointsModel mapPoints = player.Get<global::Assets.Core.Models.GlobalMapMovementModel.GlobalMapMovement>("global_map").MapPoints;
            return mapPoints.GetFreePoints(PointsGroup).Where(pointIndex => mapPoints.CheckEnable(pointIndex)).ToList();
        }

        public abstract double CalculateEventTime(global::Assets.Core.Models.Entity.IEntity player, int eventPointId);
    }
}
