// PORTED_CLASS: Assets.Core.Models.Users.LocationObjectChecker.OpenDialogLocationObjectChecker
using System.Collections.Generic;
using Assets.Core.Game.Dialogs;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.Reasoner;

namespace Assets.Core.Models.Users.LocationObjectChecker
{
    public class OpenDialogLocationObjectChecker : LocationObjectCheckerBase
    {
        // PORTED_RVA: 0x6060f10
        public OpenDialogLocationObjectChecker(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x6060f14
        protected override bool OnCheck(BattleContext context, ILocationObject owner, ILocationObject target, IReasoner reasoner)
        {
            DialogController currentDialog = context.ManagerModelView.DialogsModel.Dialogs.CurrentDialog;
            return currentDialog == null || !currentDialog.IsShow;
        }
    }
}
