// PORTED_CLASS: Assets.Core.Models.Users.LocationObjectChecker.NowTimeToAttackChecker
using System.Collections.Generic;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.Reasoner;

namespace Assets.Core.Models.Users.LocationObjectChecker
{
    public class NowTimeToAttackChecker : LocationObjectCheckerBase
    {
        // PORTED_RVA: 0x605f4c8
        public NowTimeToAttackChecker(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x605f4cc
        protected override bool OnCheck(BattleContext context, ILocationObject owner, ILocationObject target, IReasoner reasoner)
        {
            return (owner as CharacterModel).NextAttackTs <= context.TsNow.Now;
        }
    }
}
