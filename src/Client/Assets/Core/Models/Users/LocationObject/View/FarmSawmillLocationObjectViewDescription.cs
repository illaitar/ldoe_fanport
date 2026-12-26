// PORTED_CLASS: Assets.Core.Models.Users.LocationObject.View.FarmSawmillLocationObjectViewDescription
using System.Collections.Generic;
using Assets.Core.Models.Builder.Building;
using Extensions;

namespace Assets.Core.Models.Users.LocationObject.View
{
    public class FarmSawmillLocationObjectViewDescription : LocationObjectViewDescription
    {
        private string _hasChestIcon;

        // PORTED_RVA: 0x6083ce8
        public FarmSawmillLocationObjectViewDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _hasChestIcon = descrNode.GetString("has_chest_icon", "");
        }

        // PORTED_RVA: 0x6083d84
        public override string GetUseIcon(BattleContext context, ILocationObject locationObject)
        {
            return ((WorkbenchFurnitureBuilding)locationObject).Workbench.OutputInventories.IsEmpty()
                ? _useIcon
                : _hasChestIcon;
        }
    }
}
