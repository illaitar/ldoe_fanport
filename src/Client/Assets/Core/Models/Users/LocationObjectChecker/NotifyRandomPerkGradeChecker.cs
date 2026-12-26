// PORTED_CLASS: Assets.Core.Models.Users.LocationObjectChecker.NotifyRandomPerkGradeChecker
using System.Collections.Generic;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.ObjectComponents;
using Extensions;

namespace Assets.Core.Models.Users.LocationObjectChecker
{
    public class NotifyRandomPerkGradeChecker : NotifyPerkGradeChecker
    {
        private readonly string _componentId;

        // PORTED_RVA: 0x605f340
        public NotifyRandomPerkGradeChecker(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _componentId = descrNode.GetString("component_id", "");
        }

        // PORTED_RVA: 0x605f3dc
        protected override int LockPerkGrade(BattleContext context, ILocationObject owner, ILocationObject target)
        {
            LocationObjectModel locationObject = (LocationObjectModel)target;
            return locationObject.Description.Components.Get<LocationDataItemObjectComponentDescription<sbyte>>(_componentId).GetAmount(context.LocationModel, locationObject);
        }
    }
}
