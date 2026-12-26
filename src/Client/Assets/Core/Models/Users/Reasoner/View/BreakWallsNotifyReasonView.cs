// PORTED_CLASS: Assets.Core.Models.Users.Reasoner.View.BreakWallsNotifyReasonView
using Assets.Core.Game.Battle;
using Assets.Core.Game.Dialogs.OverlayDialogs;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.Users.Reasoner.View
{
    public class BreakWallsNotifyReasonView : ReasonView
    {
        // PORTED_RVA: 0x6089a30
        public BreakWallsNotifyReasonView(string reasonId, IReasoner reasoner, BattleContext battleContext)
            : base(reasonId, reasoner, battleContext)
        {
        }

        // PORTED_RVA: 0x6089a34
        public override void Show(BattleController battleController)
        {
            CustomNotifyDialog dialog = battleController.BattleContext.ManagerModelView.DialogsModel.OverlayDialogs.Get<CustomNotifyDialog>("custom_notify");
            dialog.Setup("break_walls_notify_dialog");
            dialog.Show();
        }
    }
}
