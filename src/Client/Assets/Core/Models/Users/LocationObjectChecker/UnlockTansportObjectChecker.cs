// PORTED_CLASS: Assets.Core.Models.Users.LocationObjectChecker.UnlockTansportObjectChecker
using System.Collections.Generic;
using Assets.Core.Models.Transport;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.Reasoner;

namespace Assets.Core.Models.Users.LocationObjectChecker
{
    public class UnlockTansportObjectChecker : UnlockChestChecker
    {
        // PORTED_RVA: 0x606a024
        public UnlockTansportObjectChecker(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x606a028
        protected override bool OnCheck(BattleContext context, ILocationObject owner, ILocationObject target, IReasoner reasoner)
        {
            if (CheckForUnlocked(target))
            {
                return false;
            }
            return !CheckIsSelf(context, owner, target);
        }

        // PORTED_RVA: 0x606a06c
        private bool CheckIsSelf(BattleContext context, ILocationObject owner, ILocationObject target)
        {
            return context.Player.Transport.Contains((TransportModel)target);
        }
    }
}
