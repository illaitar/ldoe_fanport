// PORTED_CLASS: Assets.Core.Models.Users.LocationObjectChecker.ComponentCollectionChecker
using System.Collections.Generic;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.ObjectComponents;
using Assets.Core.Models.Users.Reasoner;
using Extensions;

namespace Assets.Core.Models.Users.LocationObjectChecker
{
    public class ComponentCollectionChecker : LocationObjectCheckerBase
    {
        private readonly string _componentId;

        // PORTED_RVA: 0x6056638
        public ComponentCollectionChecker(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _componentId = descrNode.GetString("component_id", "");
        }

        // PORTED_RVA: 0x60566d4
        protected override bool OnCheck(BattleContext context, ILocationObject owner, ILocationObject target, IReasoner reasoner)
        {
            LocationObjectModel locationObject = (LocationObjectModel)target;
            return !locationObject.Description.Components.Get<PlayerCollectionComponentDescription>(_componentId).GetCollection(context.Player).IsCompleted;
        }
    }
}
