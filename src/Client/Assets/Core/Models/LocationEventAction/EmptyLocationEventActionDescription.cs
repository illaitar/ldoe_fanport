// PORTED_CLASS: Assets.Core.Models.LocationEventAction.EmptyLocationEventActionDescription
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;

namespace Assets.Core.Models.LocationEventAction
{
    public class EmptyLocationEventActionDescription : LocationEventActionDescription
    {
        // PORTED_RVA: 0x5cde520
        public EmptyLocationEventActionDescription(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
        }

        // PORTED_RVA: 0x5cde524
        protected override void OnMake(IEntity player, IEntity location, IArguments arguments)
        {
        }

        // PORTED_RVA: 0x5cde528
        protected override IArguments FillArguments(IEntity player, IEntity location, IArguments arguments)
        {
            return arguments;
        }
    }
}
