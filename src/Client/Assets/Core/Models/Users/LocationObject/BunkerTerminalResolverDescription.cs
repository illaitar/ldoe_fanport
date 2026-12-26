// PORTED_CLASS: Assets.Core.Models.Users.LocationObject.BunkerTerminalResolverDescription
using System.Collections.Generic;
using Assets.Core.Models.Property;

namespace Assets.Core.Models.Users.LocationObject
{
    public class BunkerTerminalResolverDescription : SimpleResolverDescription
    {
        // PORTED_RVA: 0x60702bc
        public BunkerTerminalResolverDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x60702c4
        protected override string GetActionId(BattleContext context, ILocationObject owner, ILocationObject target)
        {
            string triggerId = target.GetProperty<IPrimitiveProperty<string>>("trigger_id").Value;
            return context.References.Actions.ContainsKey(triggerId)
                ? "bunker_terminal_show_dialog"
                : "bunker_terminal";
        }
    }
}
