// PORTED_CLASS: Assets.Core.Models.Users.LocationObjectChecker.ZoomOutChecker
using System.Collections.Generic;
using Assets.Core.Models.States;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.Reasoner;

namespace Assets.Core.Models.Users.LocationObjectChecker
{
    public class ZoomOutChecker : LocationObjectCheckerBase
    {
        // PORTED_RVA: 0x606f1c8
        public ZoomOutChecker(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x606f1cc
        protected override bool OnCheck(BattleContext context, ILocationObject owner, ILocationObject target, IReasoner reasoner)
        {
            if (context.Player.PerkSlots["left"].CheckUsePerk(context.Player))
            {
                return !owner.GetProperty<IStates>("states")["busy"].Activated;
            }
            return false;
        }
    }
}
