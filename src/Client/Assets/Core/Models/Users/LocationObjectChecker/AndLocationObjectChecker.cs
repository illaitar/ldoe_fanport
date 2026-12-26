// PORTED_CLASS: Assets.Core.Models.Users.LocationObjectChecker.AndLocationObjectChecker
using System.Collections.Generic;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.Reasoner;
using Extensions;

namespace Assets.Core.Models.Users.LocationObjectChecker
{
    public class AndLocationObjectChecker : LocationObjectCheckerBase
    {
        private readonly List<string> _checkers;

        // PORTED_RVA: 0x604e308
        public AndLocationObjectChecker(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _checkers = descrNode.GetStringList("checkers");
        }

        // PORTED_RVA: 0x604e388
        protected override bool OnCheck(BattleContext context, ILocationObject owner, ILocationObject target, IReasoner reasoner)
        {
            var checkers = context.References.LocationObjectCheckers;
            for (int i = 0; i < _checkers.Count; i++)
            {
                if (!checkers[_checkers[i]].Check(context, owner, target, reasoner))
                {
                    return false;
                }
            }
            return true;
        }
    }
}
