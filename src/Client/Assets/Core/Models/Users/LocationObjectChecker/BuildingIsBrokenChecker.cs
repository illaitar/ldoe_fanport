// PORTED_CLASS: Assets.Core.Models.Users.LocationObjectChecker.BuildingIsBrokenChecker
using System.Collections.Generic;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.Reasoner;

namespace Assets.Core.Models.Users.LocationObjectChecker
{
    public class BuildingIsBrokenChecker : LocationObjectCheckerBase
    {
        // PORTED_RVA: 0x6051d88
        public BuildingIsBrokenChecker(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x6051d8c
        protected override bool OnCheck(BattleContext context, ILocationObject owner, ILocationObject target, IReasoner reasoner)
        {
            return ((IBuilding)target).IsBroken;
        }
    }
}
