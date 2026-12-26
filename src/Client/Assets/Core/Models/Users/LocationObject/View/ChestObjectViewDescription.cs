// PORTED_CLASS: Assets.Core.Models.Users.LocationObject.View.ChestObjectViewDescription
using System.Collections.Generic;
using Assets.Core.Models.Builder.Building;
using Extensions;

namespace Assets.Core.Models.Users.LocationObject.View
{
    public class ChestObjectViewDescription : LocationObjectViewDescription
    {
        private readonly string _siegeIcon;

        // PORTED_RVA: 0x6083b10
        public ChestObjectViewDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _siegeIcon = descrNode.GetString("siege_icon", "");
        }

        // PORTED_RVA: 0x6083bac
        public override string GetUseIcon(BattleContext context, ILocationObject locationObject)
        {
            if (context.Player.GlobalMapMovement.GlobalMapLocationDescription.Id != context.Player.GlobalMapMovement.HomeLocationId
                && !((IBuilding)locationObject).IsBroken)
            {
                return _siegeIcon;
            }

            return _useIcon;
        }
    }
}
