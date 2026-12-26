// PORTED_CLASS: Assets.Core.Models.Users.LocationObjectChecker.TargetIsAliveChecker
using System.Collections.Generic;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.Reasoner;

namespace Assets.Core.Models.Users.LocationObjectChecker
{
    public class TargetIsAliveChecker : LocationObjectCheckerBase
    {
        // PORTED_RVA: 0x606851c
        public TargetIsAliveChecker(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x6068520
        protected override bool OnCheck(BattleContext context, ILocationObject owner, ILocationObject target, IReasoner reasoner)
        {
            return !((CharacterModel)target).IsDead;
        }
    }
}
