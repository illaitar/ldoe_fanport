// PORTED_CLASS: Assets.Core.Models.LocationEventAction.WrappedLocationEventActionDescription
using System.Collections.Generic;
using Assets.Core.Factory;
using Extensions;

namespace Assets.Core.Models.LocationEventAction
{
    public abstract class WrappedLocationEventActionDescription : LocationEventActionDescription
    {
        protected ILocationEventActionDescription Action;

        // PORTED_RVA: 0x5ce7fe4
        protected WrappedLocationEventActionDescription(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            IDictionary<string, object> node = descrNode.GetNode("action");
            Action = FactoryManager.Factory.Build<ILocationEventActionDescription>(node.GetString("type", ""), new object[] { node });
        }
    }
}
