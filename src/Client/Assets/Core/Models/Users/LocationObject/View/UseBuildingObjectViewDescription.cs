// PORTED_CLASS: Assets.Core.Models.Users.LocationObject.View.UseBuildingObjectViewDescription
using System.Collections.Generic;
using Assets.Core.Models.Builder.Building;
using Extensions;

namespace Assets.Core.Models.Users.LocationObject.View
{
    public class UseBuildingObjectViewDescription : LocationObjectViewDescription
    {
        private readonly string _repairIcon;
        private readonly string _enemyUseIcon;
        private readonly string _siegeIcon;

        // PORTED_RVA: 0x60842c4
        public UseBuildingObjectViewDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _repairIcon = descrNode.GetString("repair_icon", "UI/Icon_Interact");
            _enemyUseIcon = descrNode.GetString("enemy_use_icon", "UI/Icon_Interact");
            _siegeIcon = descrNode.GetString("siege_icon", "UI/Icon_Interact");
        }

        // PORTED_RVA: 0x60843d8
        public override string GetUseIcon(BattleContext context, ILocationObject locationObject)
        {
            if (context.Player.GlobalMapMovement.GlobalMapLocationDescription.Id == context.Player.GlobalMapMovement.HomeLocationId)
            {
                return GetHomeIcon(locationObject);
            }

            return GetEnemyIcon(locationObject);
        }

        // PORTED_RVA: 0x608454c
        protected string GetHomeIcon(ILocationObject locationObject)
        {
            return ((IBuilding)locationObject).IsBroken
                ? _repairIcon
                : _useIcon;
        }

        // PORTED_RVA: 0x6084444
        protected string GetEnemyIcon(ILocationObject locationObject)
        {
            return ((IBuilding)locationObject).IsBroken
                ? _enemyUseIcon
                : _siegeIcon;
        }
    }
}
