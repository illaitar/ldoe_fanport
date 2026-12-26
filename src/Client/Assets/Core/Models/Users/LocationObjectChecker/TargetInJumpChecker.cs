// PORTED_CLASS: Assets.Core.Models.Users.LocationObjectChecker.TargetInJumpChecker
using System.Collections.Generic;
using Assets.Core.Models.Property;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.Reasoner;

namespace Assets.Core.Models.Users.LocationObjectChecker
{
    public class TargetInJumpChecker : LocationObjectCheckerBase
    {
        // PORTED_RVA: 0x6068410
        public TargetInJumpChecker(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x6068414
        protected override bool OnCheck(BattleContext context, ILocationObject owner, ILocationObject target, IReasoner reasoner)
        {
            if (target.TryGetProperty("jump_in_process", out NonSerializableProperty<bool> property))
            {
                return property.Value;
            }
            return false;
        }
    }
}
