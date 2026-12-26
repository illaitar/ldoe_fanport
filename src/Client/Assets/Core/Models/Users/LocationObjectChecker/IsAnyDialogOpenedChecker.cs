// PORTED_CLASS: Assets.Core.Models.Users.LocationObjectChecker.IsAnyDialogOpenedChecker
using System.Collections.Generic;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.Reasoner;

namespace Assets.Core.Models.Users.LocationObjectChecker
{
    public class IsAnyDialogOpenedChecker : LocationObjectCheckerBase
    {
        // PORTED_RVA: 0x605c0cc
        public IsAnyDialogOpenedChecker(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x605c0d0
        protected override bool OnCheck(BattleContext context, ILocationObject owner, ILocationObject target, IReasoner reasoner)
        {
            return context.ManagerModelView.DialogsModel.IsAnyDialogOpened;
        }
    }
}
