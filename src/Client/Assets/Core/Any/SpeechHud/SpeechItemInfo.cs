// PORTED_CLASS: Assets.Core.Any.SpeechHud.SpeechItemInfo
using System.Collections.Generic;
using Assets.Core.Any.NotifyHud;

namespace Assets.Core.Any.SpeechHud
{
    public class SpeechItemInfo
    {
        // PORTED_RVA: 0x5340448
        public NotifyHudType Type { get; private set; }

        // PORTED_RVA: 0x5340458
        public NotifyHudPriority Priority { get; private set; }

        // PORTED_RVA: 0x5340468
        public string Text { get; private set; }

        // PORTED_RVA: 0x5340478
        public List<string> TextList { get; private set; }

        // PORTED_RVA: 0x5340488
        public float Duration { get; private set; }

        // PORTED_RVA: 0x5340498
        public float ChangeTime { get; private set; }

        // PORTED_RVA: 0x533fc34
        public bool IsSingleSpeech => TextList == null;

        // PORTED_RVA: 0x53404a8
        public SpeechItemInfo(NotifyHudType type, NotifyHudPriority priority, string text, float duration)
        {
            Type = type;
            Priority = priority;
            Text = text;
            Duration = duration;
        }

        // PORTED_RVA: 0x5340500
        public SpeechItemInfo(NotifyHudType type, NotifyHudPriority priority, List<string> textList, float duration, float changeTime)
        {
            Type = type;
            Priority = priority;
            TextList = textList;
            Duration = duration;
            ChangeTime = changeTime;
        }
    }
}
