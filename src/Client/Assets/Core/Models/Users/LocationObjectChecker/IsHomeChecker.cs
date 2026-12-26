// PORTED_CLASS: Assets.Core.Models.Users.LocationObjectChecker.IsHomeChecker
using System.Collections.Generic;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.Reasoner;

namespace Assets.Core.Models.Users.LocationObjectChecker
{
    public class IsHomeChecker : LocationObjectCheckerBase
    {
        // PORTED_RVA: 0x605c0f8
        public IsHomeChecker(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x605c0fc
        protected override bool OnCheck(BattleContext context, ILocationObject owner, ILocationObject target, IReasoner reasoner)
        {
            return CheckIsHome(context);
        }

        // PORTED_RVA: 0x605c100
        private bool CheckIsHome(BattleContext context)
        {
            return context.Player.GlobalMapMovement.IsHomeLocation;
        }
    }
}
