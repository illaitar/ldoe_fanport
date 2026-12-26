// PORTED_CLASS: Assets.Core.Models.Users.LocationObject.View.AcidBathLocationObjectViewDescription
using System.Collections.Generic;
using Assets.Core.Models.Builder.Building;
using Extensions;

namespace Assets.Core.Models.Users.LocationObject.View
{
    public class AcidBathLocationObjectViewDescription : LocationObjectViewDescription
    {
        private string _workIcon;

        // PORTED_RVA: 0x6082fac
        public AcidBathLocationObjectViewDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _workIcon = descrNode.GetString("work_icon", "");
        }

        // PORTED_RVA: 0x6083a04
        public override string GetUseIcon(BattleContext context, ILocationObject locationObject)
        {
            return ((WorkbenchFurnitureBuilding)locationObject).Workbench.Working
                ? _workIcon
                : _useIcon;
        }
    }
}
