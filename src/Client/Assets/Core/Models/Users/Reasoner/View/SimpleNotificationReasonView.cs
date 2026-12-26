// PORTED_CLASS: Assets.Core.Models.Users.Reasoner.View.SimpleNotificationReasonView
using Assets.Core.Any.NotifyHud;
using Assets.Core.Game.Battle;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.Users.Reasoner.View
{
    public class SimpleNotificationReasonView : ReasonView
    {
        // PORTED_RVA: 0x608a5f0
        public SimpleNotificationReasonView(string reasonId, IReasoner reasoner, BattleContext battleContext)
            : base(reasonId, reasoner, battleContext)
        {
        }

        // PORTED_RVA: 0x608a5f4
        public override void Show(BattleController battleController)
        {
            IArguments reasonArguments = _reasoner.GetReasonArguments(_reasonId);
            string message = reasonArguments.GetString("message", string.Empty);
            string type = reasonArguments.GetString("type", string.Empty);
            ShowNotification(battleController, message, GetType(type));
        }

        // PORTED_RVA: 0x608a88c
        private void ShowNotification(BattleController battleController, string message, NotifyHudType notifyType)
        {
            battleController.BattleUiController.FollowNotify(message, notifyType, true);
        }

        // PORTED_RVA: 0x608a800
        private NotifyHudType GetType(string type)
        {
            if (type == "good")
            {
                return NotifyHudType.Good;
            }
            if (type == "neutral")
            {
                return NotifyHudType.Neutral;
            }
            return NotifyHudType.Bad;
        }
    }
}
