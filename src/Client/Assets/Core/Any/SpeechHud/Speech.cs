// PORTED_CLASS: Assets.Core.Any.SpeechHud.Speech
using System;
using System.Collections.Generic;
using Assets.Core.Any.NotifyHud;

namespace Assets.Core.Any.SpeechHud
{
    public class Speech : IDisposable
    {
        private IList<SpeechItemInfo> _items = new List<SpeechItemInfo>();

        // PORTED_RVA: 0x533e274
        public SpeechHudController Hud { get; private set; }

        // PORTED_RVA: 0x533e284
        public SpeechItemInfo CurrentSpeechInfo { get; private set; }

        // PORTED_RVA: 0x533e294
        public Speech(SpeechHudController hud)
        {
            Hud = hud;
        }

        // PORTED_RVA: 0x533e330
        public void Add(NotifyHudType type, NotifyHudPriority priority, string text, float duration)
        {
            _items.Add(new SpeechItemInfo(type, priority, text, duration));
        }

        // PORTED_RVA: 0x533e438
        public void Add(NotifyHudType type, NotifyHudPriority priority, List<string> texts, float duration, float changeTime)
        {
            _items.Add(new SpeechItemInfo(type, priority, texts, duration, changeTime));
        }

        // PORTED_RVA: 0x533e548
        public bool Pop(out SpeechItemInfo info)
        {
            info = null;
            if (_items.Count == 0)
            {
                CurrentSpeechInfo = null;
                return false;
            }

            info = _items[0];
            CurrentSpeechInfo = info;
            int index = 0;
            for (int i = 1; i < _items.Count; i++)
            {
                if (_items[i].Priority > info.Priority)
                {
                    index = i;
                    info = _items[i];
                    break;
                }
            }

            _items.RemoveAt(index);
            return true;
        }

        // PORTED_RVA: 0x533e8b4
        public void Dispose()
        {
            Hud.Dispose();
            Hud = null;
            _items.Clear();
            _items = null;
        }

        // PORTED_RVA: 0x533e990
        public void SetOffset(float offset)
        {
            Hud.SetOffset(offset);
        }
    }
}
