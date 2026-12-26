// PORTED_CLASS: Assets.Core.Models.LocationEvent.GlobalTimerLocationEventDescription
using System.Collections.Generic;
using Assets.Core.Models.LocationEventAction;
using Extensions;

namespace Assets.Core.Models.LocationEvent
{
    public sealed class GlobalTimerLocationEventDescription : LocationEventDescription
    {
        public string GlobalTimerId { get; }
        public ILocationEventActionDescription Action { get; }

        // PORTED_RVA: 0x5ce8ca4
        public GlobalTimerLocationEventDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            GlobalTimerId = descrNode.GetString("global_timer_id", "");
            Action = BuildTypedDescription<ILocationEventActionDescription>(descrNode.GetNode("action"));
        }
    }
}
