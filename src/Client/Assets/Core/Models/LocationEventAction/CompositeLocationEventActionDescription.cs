// PORTED_CLASS: Assets.Core.Models.LocationEventAction.CompositeLocationEventActionDescription
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Extensions;

namespace Assets.Core.Models.LocationEventAction
{
    public class CompositeLocationEventActionDescription : LocationEventActionDescription
    {
        // PORTED_RVA: 0x5cdc050
        public IList<ILocationEventActionDescription> Actions { get; } = new List<ILocationEventActionDescription>();

        // PORTED_RVA: 0x5cdc058
        public CompositeLocationEventActionDescription(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            foreach (IDictionary<string, object> node in descrNode.GetNodeList("actions"))
            {
                Actions.Add(FactoryManager.Factory.Build<ILocationEventActionDescription>(node.GetString("type", ""), new object[] { node }));
            }
        }

        // PORTED_RVA: 0x5cdc530
        protected override void OnMake(IEntity player, IEntity location, IArguments arguments)
        {
            foreach (ILocationEventActionDescription action in Actions)
            {
                action.Make(player, location, arguments);
            }
        }
    }
}
