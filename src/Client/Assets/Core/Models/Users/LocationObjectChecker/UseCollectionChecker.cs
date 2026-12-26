// PORTED_CLASS: Assets.Core.Models.Users.LocationObjectChecker.UseCollectionChecker
using System.Collections.Generic;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.Reasoner;

namespace Assets.Core.Models.Users.LocationObjectChecker
{
    public class UseCollectionChecker : LocationObjectCheckerBase
    {
        // PORTED_RVA: 0x606a618
        public UseCollectionChecker(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x606ac3c
        protected override bool OnCheck(BattleContext context, ILocationObject owner, ILocationObject target, IReasoner reasoner)
        {
            if (target == null)
            {
                return false;
            }
            return !((IBuilding)target).IsBroken;
        }

        // PORTED_RVA: 0x606ad30
        private bool CheckIsHome(BattleContext context)
        {
            return context.Player.GlobalMapMovement.IsHomeLocation;
        }
    }
}
