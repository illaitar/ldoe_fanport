// PORTED_CLASS: Assets.Core.Models.Users.LocationObjectChecker.DeconstructBuildingCooldownChecker
using System.Collections.Generic;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.Reasoner;

namespace Assets.Core.Models.Users.LocationObjectChecker
{
    public class DeconstructBuildingCooldownChecker : LocationObjectCheckerBase
    {
        // PORTED_RVA: 0x6057394
        public DeconstructBuildingCooldownChecker(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x6057398
        protected override bool OnCheck(BattleContext context, ILocationObject owner, ILocationObject target, IReasoner reasoner)
        {
            return ((DeconstructForRewardFurnitureBuilding)target).CheckCooldownTimer();
        }
    }
}
