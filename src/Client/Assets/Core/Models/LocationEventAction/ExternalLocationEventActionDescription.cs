// PORTED_CLASS: Assets.Core.Models.LocationEventAction.ExternalLocationEventActionDescription
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Client.Models.References;
using Extensions;

namespace Assets.Core.Models.LocationEventAction
{
    public class ExternalLocationEventActionDescription : LocationEventActionDescription
    {
        private readonly string _id;

        // PORTED_RVA: 0x5cde530
        public ILocationEventActionDescription Action { get; }

        // PORTED_RVA: 0x5cde538
        public ExternalLocationEventActionDescription(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _id = descrNode.GetString("id", "");
            Action = References.Instance.LocationEventActions[_id].LocationEventActionDescription;
        }

        // PORTED_RVA: 0x5cde6b0
        protected override void OnMake(IEntity player, IEntity location, IArguments arguments)
        {
            Action.Make(player, location, arguments);
        }
    }
}
