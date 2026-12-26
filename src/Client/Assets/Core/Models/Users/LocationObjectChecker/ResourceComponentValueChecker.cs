// PORTED_CLASS: Assets.Core.Models.Users.LocationObjectChecker.ResourceComponentValueChecker
using System.Collections.Generic;
using Assets.Core.Models.Resources;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.ObjectComponents;
using Assets.Core.Models.Users.Reasoner;
using Extensions;

namespace Assets.Core.Models.Users.LocationObjectChecker
{
    public class ResourceComponentValueChecker : LocationObjectCheckerBase
    {
        private readonly int _value;
        private readonly string _resourceComponentId;

        // PORTED_RVA: 0x60649b8
        public ResourceComponentValueChecker(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _value = descrNode.GetInt("value", 0);
            _resourceComponentId = descrNode.GetString("resource_component_id", "");
        }

        // PORTED_RVA: 0x6064a80
        protected override bool OnCheck(BattleContext context, ILocationObject owner, ILocationObject target, IReasoner reasoner)
        {
            ResourceComponentDescription component = ((LocationObjectModel)target).Description.Components.Get<ResourceComponentDescription>(_resourceComponentId);
            IResource resource = context.LocationModel.Resources.Get<IResource>(component.GetResourceId());
            return (int)resource.GetAmount() == _value;
        }
    }
}
