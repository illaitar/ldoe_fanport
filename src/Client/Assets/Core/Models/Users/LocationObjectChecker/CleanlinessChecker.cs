// PORTED_CLASS: Assets.Core.Models.Users.LocationObjectChecker.CleanlinessChecker
using System.Collections.Generic;
using Assets.Core.Manager.ModelViews;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.Reasoner;

namespace Assets.Core.Models.Users.LocationObjectChecker
{
    public class CleanlinessChecker : LocationObjectCheckerBase
    {
        // PORTED_RVA: 0x6056340
        public CleanlinessChecker(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x6056344
        protected override bool OnCheck(BattleContext context, ILocationObject owner, ILocationObject target, IReasoner reasoner)
        {
            GameManagerModelView managerModelView = context.ManagerModelView;
            return !managerModelView.DialogsModel.OverlayDialogs.IsShow("complete_cleanliness") && managerModelView.DialogsModel.Dialogs.CurrentDialog == null;
        }
    }
}
