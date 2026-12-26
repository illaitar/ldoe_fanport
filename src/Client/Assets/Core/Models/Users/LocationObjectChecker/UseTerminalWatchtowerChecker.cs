// PORTED_CLASS: Assets.Core.Models.Users.LocationObjectChecker.UseTerminalWatchtowerChecker
using System.Collections.Generic;
using Assets.Core.Models.Property;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.Reasoner;

namespace Assets.Core.Models.Users.LocationObjectChecker
{
    public class UseTerminalWatchtowerChecker : LocationObjectCheckerBase
    {
        // PORTED_RVA: 0x606d1f0
        public UseTerminalWatchtowerChecker(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x606d1f4
        protected override bool OnCheck(BattleContext context, ILocationObject owner, ILocationObject target, IReasoner reasoner)
        {
            return target.GetProperty<PrimitiveProperty<bool>>("usable").Value;
        }
    }
}
