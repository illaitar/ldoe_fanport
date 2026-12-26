// PORTED_CLASS: Assets.Core.Models.Users.LocationObjectChecker.NotLocationObjectChecker
using System.Collections.Generic;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.Reasoner;
using Extensions;

namespace Assets.Core.Models.Users.LocationObjectChecker
{
    public class NotLocationObjectChecker : LocationObjectCheckerBase
    {
        private readonly string _checker;

        // PORTED_RVA: 0x605ee70
        public NotLocationObjectChecker(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _checker = descrNode.GetString("checker", "");
        }

        // PORTED_RVA: 0x605ef0c
        protected override bool OnCheck(BattleContext context, ILocationObject owner, ILocationObject target, IReasoner reasoner)
        {
            return !context.References.LocationObjectCheckers[_checker].Check(context, owner, target, reasoner);
        }
    }
}
