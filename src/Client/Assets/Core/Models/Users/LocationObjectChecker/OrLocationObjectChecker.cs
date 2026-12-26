// PORTED_CLASS: Assets.Core.Models.Users.LocationObjectChecker.OrLocationObjectChecker
using System.Collections.Generic;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.Reasoner;
using Extensions;

namespace Assets.Core.Models.Users.LocationObjectChecker
{
    public class OrLocationObjectChecker : LocationObjectCheckerBase
    {
        private List<string> _checkers;

        // PORTED_RVA: 0x606286c
        public OrLocationObjectChecker(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _checkers = descrNode.GetStringList("checkers");
        }

        // PORTED_RVA: 0x60628e8
        protected override bool OnCheck(BattleContext context, ILocationObject owner, ILocationObject target, IReasoner reasoner)
        {
            var checkers = context.References.LocationObjectCheckers;
            foreach (string checkerId in _checkers)
            {
                if (checkers[checkerId].Check(context, owner, target, reasoner))
                {
                    return true;
                }
            }
            return _checkers.Count == 0;
        }
    }
}
