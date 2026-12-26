// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions.SpeechLocationActionViewDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using Assets.Core.Any.NotifyHud;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions
{
    public class SpeechLocationActionViewDescription : LocationActionViewDescriptionBase
    {
        // PORTED_RVA: 0x466de68
        public NotifyHudType NotifyType { get; }

        // PORTED_RVA: 0x466de70
        public NotifyHudPriority NotifyPriority { get; }

        // PORTED_RVA: 0x466de78
        public string Text { get; }

        // PORTED_RVA: 0x466de80
        public float Duration { get; }

        // PORTED_RVA: 0x466de88
        public float Offset { get; }

        // PORTED_RVA: 0x466de90
        public SpeechLocationActionViewDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            NotifyType = GetNotifyType(descrNode.GetInt("notify_type", 0));
            NotifyPriority = GetNotifyPriority(descrNode.GetInt("notify_priority", 0));
            Text = descrNode.GetString("text", string.Empty);
            Duration = descrNode.GetFloat("duration", 2f);
            Offset = descrNode.GetFloat("offset", 2.3f);
        }

        // PORTED_RVA: 0x466e018
        private static NotifyHudType GetNotifyType(int notifyType)
        {
            switch (notifyType)
            {
                case 0:
                    return NotifyHudType.Bad;
                case 1:
                    return NotifyHudType.Good;
                default:
                    return NotifyHudType.Neutral;
            }
        }

        // PORTED_RVA: 0x466e028
        private static NotifyHudPriority GetNotifyPriority(int notifyType)
        {
            switch (notifyType)
            {
                case 0:
                    return NotifyHudPriority.Low;
                case 2:
                    return NotifyHudPriority.Great;
                default:
                    return NotifyHudPriority.Normal;
            }
        }
    }
}
