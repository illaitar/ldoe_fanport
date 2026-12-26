// PORTED_CLASS: Assets.Core.Models.Users.LocationObjectChecker.ShowTutorialLocationLeaveDialogChecker
using System.Collections.Generic;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.Reasoner;

namespace Assets.Core.Models.Users.LocationObjectChecker
{
    public class ShowTutorialLocationLeaveDialogChecker : LocationObjectCheckerBase
    {
        // PORTED_RVA: 0x606572c
        public ShowTutorialLocationLeaveDialogChecker(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x6065730
        protected override bool OnCheck(BattleContext context, ILocationObject owner, ILocationObject target, IReasoner reasoner)
        {
            return false;
        }
    }
}
