// PORTED_CLASS: Assets.Core.Models.LocationEventAction.RequirementElseLocationEventActionDescription
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Extensions;

namespace Assets.Core.Models.LocationEventAction
{
    public class RequirementElseLocationEventActionDescription : RequirementLocationEventActionDescription
    {
        private readonly ILocationEventActionDescription _elseAction;

        // PORTED_RVA: 0x5ce0104
        public RequirementElseLocationEventActionDescription(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            IDictionary<string, object> node = descrNode.GetNode("else_action");
            _elseAction = FactoryManager.Factory.Build<ILocationEventActionDescription>(node.GetString("type", ""), new object[] { node });
        }

        // PORTED_RVA: 0x5ce0700
        protected override void OnMake(IEntity player, IEntity location, IArguments arguments)
        {
            if (Check(player, location, arguments))
            {
                _action.Make(player, location, arguments);
            }
            else
            {
                _elseAction.Make(player, location, arguments);
            }
        }
    }
}
