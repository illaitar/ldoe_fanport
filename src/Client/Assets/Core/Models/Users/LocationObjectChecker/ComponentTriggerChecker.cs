// PORTED_CLASS: Assets.Core.Models.Users.LocationObjectChecker.ComponentTriggerChecker
using System.Collections.Generic;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.ObjectComponents;
using Assets.Core.Models.Users.Reasoner;
using Extensions;

namespace Assets.Core.Models.Users.LocationObjectChecker
{
    public class ComponentTriggerChecker : LocationObjectCheckerBase
    {
        private readonly string _componentId;

        // PORTED_RVA: 0x6056824
        public ComponentTriggerChecker(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _componentId = descrNode.GetString("component_id", "");
        }

        // PORTED_RVA: 0x60568c0
        protected override bool OnCheck(BattleContext context, ILocationObject owner, ILocationObject target, IReasoner reasoner)
        {
            LocationObjectModel locationObject = (LocationObjectModel)target;
            return locationObject.Description.Components.Get<ITriggerComponentDescription>(_componentId).CheckTrigger(context.LocationModel, locationObject);
        }
    }
}
