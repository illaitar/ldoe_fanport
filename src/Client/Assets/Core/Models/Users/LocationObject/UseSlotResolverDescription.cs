// PORTED_CLASS: Assets.Core.Models.Users.LocationObject.UseSlotResolverDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.Users.LocationObject
{
    public class UseSlotResolverDescription : LocationCharacterUseSlotResolverDescription
    {
        private readonly string _useSlotAction;
        private readonly string _action;

        // PORTED_RVA: 0x60827ac
        public UseSlotResolverDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _useSlotAction = descrNode.GetString("use_slot_action", "");
            _action = descrNode.GetString("action", "");
        }

        // PORTED_RVA: 0x6082880
        protected override string GetActionId(BattleContext context, ILocationObject owner, ILocationObject target)
        {
            return _action;
        }

        // PORTED_RVA: 0x6082888
        protected override string GetUseActionId(BattleContext context, ILocationObject owner, ILocationObject target)
        {
            return _useSlotAction;
        }
    }
}
