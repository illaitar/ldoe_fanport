// PORTED_CLASS: Assets.Core.Models.Users.Reasoner.View.SimplesSpeechReasonView
using Assets.Core.Any.NotifyHud;
using Assets.Core.Game.Battle;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users.LocationObject;
using UnityEngine;

namespace Assets.Core.Models.Users.Reasoner.View
{
    public class SimplesSpeechReasonView : ReasonView
    {
        private static double _delay;

        // PORTED_RVA: 0x608a8bc
        public SimplesSpeechReasonView(string reasonId, IReasoner reasoner, BattleContext battleContext)
            : base(reasonId, reasoner, battleContext)
        {
        }

        // PORTED_RVA: 0x608a8c0
        public override void Show(BattleController battleController)
        {
            if (_battleContext.TsNow.Now < _delay)
            {
                return;
            }
            IArguments reasonArguments = _reasoner.GetReasonArguments(_reasonId);
            string type = reasonArguments.GetString("type", string.Empty);
            string speech = reasonArguments.GetString("speech", string.Empty);
            long duration = reasonArguments.GetLong("duration", 0L);
            string priority = reasonArguments.GetString("priority", string.Empty);
            object speaker = reasonArguments.GetObject("speaker");
            _delay = _battleContext.TsNow.Now + duration;
            ShowSpeech(battleController, (CharacterModel)speaker, GetType(type), GetPriority(priority), speech, duration);
        }

        // PORTED_RVA: 0x608aefc
        private void ShowSpeech(BattleController battleController, CharacterModel speaker, NotifyHudType notifyType, NotifyHudPriority notifyPriority, string speech, long duration)
        {
            battleController.BattleUiController.Speech(
                battleController.Characters[speaker].CachedTransform,
                notifyType,
                notifyPriority,
                speech,
                duration,
                2f,
                false);
        }

        // PORTED_RVA: 0x608ade4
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

        // PORTED_RVA: 0x608ae70
        private NotifyHudPriority GetPriority(string type)
        {
            if (type == "low")
            {
                return NotifyHudPriority.Low;
            }
            if (type == "great")
            {
                return NotifyHudPriority.Great;
            }
            return NotifyHudPriority.Normal;
        }

        // PORTED_RVA: 0x608b014
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            _delay = 0.0;
        }
    }
}
