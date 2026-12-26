// PORTED_CLASS: Assets.Core.Models.Users.LocationObject.SimpleResolverDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.Users.LocationObject
{
    public class SimpleResolverDescription : LocationActionResolverDescription
    {
        private readonly string _action;

        // PORTED_RVA: 0x607f8d4
        public SimpleResolverDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _action = descrNode.GetString("action", "");
        }

        // PORTED_RVA: 0x608097c
        protected override string GetActionId(BattleContext context, ILocationObject owner, ILocationObject target)
        {
            return _action;
        }
    }
}
