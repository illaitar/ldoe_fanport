// PORTED_CLASS: Assets.Core.Models.Users.LocationObjectChecker.CheckTargetToAttack
using System.Collections.Generic;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.Reasoner;

namespace Assets.Core.Models.Users.LocationObjectChecker
{
    public class CheckTargetToAttack : LocationObjectCheckerBase
    {
        // PORTED_RVA: 0x6055cd0
        public CheckTargetToAttack(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x6055cd4
        protected override bool OnCheck(BattleContext context, ILocationObject owner, ILocationObject target, IReasoner reasoner)
        {
            LocationObjectDescription description = context.References.LocationObjectDescriptions[target.LocationObjectId];
            var checkers = context.References.LocationObjectCheckers;
            foreach (string checkerId in description.AttackCheckers)
            {
                if (checkers[checkerId].Check(context, owner, target, reasoner))
                {
                    return true;
                }
            }
            return description.AttackCheckers.Count == 0;
        }
    }
}
