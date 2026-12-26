// PORTED_CLASS: Assets.Core.Models.Users.LocationObjectChecker.CooldownCompletedChecker
using System.Collections.Generic;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.Reasoner;

namespace Assets.Core.Models.Users.LocationObjectChecker
{
    public class CooldownCompletedChecker : LocationObjectCheckerBase
    {
        public static int count;

        // PORTED_RVA: 0x6056d9c
        public CooldownCompletedChecker(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x6056da0
        protected override bool OnCheck(BattleContext context, ILocationObject owner, ILocationObject target, IReasoner reasoner)
        {
            double now = context.TsNow.Now;
            double nextAttackTs = ((CharacterModel)owner).NextAttackTs;
            if (nextAttackTs <= now)
            {
                count = count + 1 < 4 ? count + 1 : 0;
            }
            return nextAttackTs <= now;
        }

        // PORTED_RVA: 0x6056ec0
        private static void ResetStatics()
        {
            count = 0;
        }
    }
}
