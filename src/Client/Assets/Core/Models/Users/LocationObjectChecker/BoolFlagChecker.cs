// PORTED_CLASS: Assets.Core.Models.Users.LocationObjectChecker.BoolFlagChecker
using System.Collections.Generic;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.Reasoner;
using Extensions;

namespace Assets.Core.Models.Users.LocationObjectChecker
{
    public class BoolFlagChecker : LocationObjectCheckerBase
    {
        private readonly string _boolFlag;

        // PORTED_RVA: 0x6050370
        public BoolFlagChecker(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _boolFlag = descrNode.GetString("bool_flag", "");
        }

        // PORTED_RVA: 0x605040c
        protected override bool OnCheck(BattleContext context, ILocationObject owner, ILocationObject target, IReasoner reasoner)
        {
            return context.Player.BoolFlags[_boolFlag].IsActive;
        }
    }
}
