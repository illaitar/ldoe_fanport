// PORTED_CLASS: Assets.Core.Models.Users.LocationObjectChecker.UseBunkerCollectionDoorChecker
using System.Collections.Generic;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.Reasoner;

namespace Assets.Core.Models.Users.LocationObjectChecker
{
    public class UseBunkerCollectionDoorChecker : UseCollectionChecker
    {
        // PORTED_RVA: 0x606a614
        public UseBunkerCollectionDoorChecker(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x606a61c
        protected override bool OnCheck(BattleContext context, ILocationObject owner, ILocationObject target, IReasoner reasoner)
        {
            return !((IBuilding)target).IsBroken;
        }
    }
}
