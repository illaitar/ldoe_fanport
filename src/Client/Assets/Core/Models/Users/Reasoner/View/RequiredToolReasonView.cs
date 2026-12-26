// PORTED_CLASS: Assets.Core.Models.Users.Reasoner.View.RequiredToolReasonView
using Assets.Core.Any.NotifyHud;
using Assets.Core.Game.Battle;
using Assets.Core.Models.InventoryModels.InventoryStack.View;
using Assets.Core.Models.Users.LocationObject;
using I2.Loc;

namespace Assets.Core.Models.Users.Reasoner.View
{
    public class RequiredToolReasonView : ReasonView
    {
        // PORTED_RVA: 0x608a378
        public RequiredToolReasonView(string reasonId, IReasoner reasoner, BattleContext battleContext)
            : base(reasonId, reasoner, battleContext)
        {
        }

        // PORTED_RVA: 0x608a37c
        public override void Show(BattleController battleController)
        {
            string tool = _reasoner.GetReasonArguments(_reasonId).GetString("tool", string.Empty);
            InventoryStackView stackView = _battleContext.References.InventoryStackViews[tool];
            string text = string.Format(
                LocalizationManager.GetTermTranslation("ui_notify_required_tool"),
                LocalizationManager.GetTermTranslation(stackView.Name));
            battleController.BattleUiController.FollowNotify(text, NotifyHudType.Bad, true);
        }
    }
}
