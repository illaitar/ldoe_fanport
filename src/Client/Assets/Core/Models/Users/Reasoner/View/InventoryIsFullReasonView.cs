// PORTED_CLASS: Assets.Core.Models.Users.Reasoner.View.InventoryIsFullReasonView
using Assets.Core.Any.NotifyHud;
using Assets.Core.Game.Battle;
using Assets.Core.Models.Users.LocationObject;
using I2.Loc;

namespace Assets.Core.Models.Users.Reasoner.View
{
    public class InventoryIsFullReasonView : ReasonView
    {
        // PORTED_RVA: 0x608a2b8
        public InventoryIsFullReasonView(string reasonId, IReasoner reasoner, BattleContext context)
            : base(reasonId, reasoner, context)
        {
        }

        // PORTED_RVA: 0x608a2bc
        public override void Show(BattleController battleController)
        {
            battleController.BattleUiController.FollowNotify(LocalizationManager.GetTermTranslation("ui_notify_inventory_is_full"), NotifyHudType.Bad, true);
        }
    }
}
