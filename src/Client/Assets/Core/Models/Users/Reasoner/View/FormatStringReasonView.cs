// PORTED_CLASS: Assets.Core.Models.Users.Reasoner.View.FormatStringReasonView
using System.Collections.Generic;
using Assets.Core.Any.NotifyHud;
using Assets.Core.Game.Battle;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Users.LocationObject;
using I2.Loc;

namespace Assets.Core.Models.Users.Reasoner.View
{
    public class FormatStringReasonView : ReasonView
    {
        // PORTED_RVA: 0x6089af4
        public FormatStringReasonView(string reasonId, IReasoner reasoner, BattleContext battleContext)
            : base(reasonId, reasoner, battleContext)
        {
        }

        // PORTED_RVA: 0x6089af8
        public override void Show(BattleController battleController)
        {
            IArguments reasonArguments = _reasoner.GetReasonArguments(_reasonId);
            string mainTerm = reasonArguments.GetString("main_term", string.Empty);
            string hudType = reasonArguments.GetString("hud_type", string.Empty);
            NotifyHudType type = hudType == "good"
                ? NotifyHudType.Good
                : (hudType == "neutral" ? NotifyHudType.Neutral : NotifyHudType.Bad);
            string text = string.Format(LocalizationManager.GetTermTranslation(mainTerm), GetFormatObjects(reasonArguments));
            battleController.BattleUiController.FollowNotify(text, type, true);
        }

        // PORTED_RVA: 0x6089dec
        private object[] GetFormatObjects(IArguments arguments)
        {
            List<object> list = new List<object>();
            foreach (object item in (IList<object>)arguments.GetObject("terms"))
            {
                list.Add(LocalizationManager.GetTermTranslation(item.ToString()));
            }
            return list.ToArray();
        }
    }
}
