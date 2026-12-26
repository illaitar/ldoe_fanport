// PORTED_CLASS: Assets.Core.Models.Users.LocationObjectChecker.BunkerComputerChecker
using System.Collections.Generic;
using Assets.Core.Models.Property;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.Reasoner;

namespace Assets.Core.Models.Users.LocationObjectChecker
{
    public class BunkerComputerChecker : LocationObjectCheckerBase
    {
        // PORTED_RVA: 0x6051e70
        public BunkerComputerChecker(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x6051e74
        protected override bool OnCheck(BattleContext context, ILocationObject owner, ILocationObject target, IReasoner reasoner)
        {
            return !target.GetProperty<PrimitiveProperty<bool>>("unlocked").Value;
        }
    }
}
