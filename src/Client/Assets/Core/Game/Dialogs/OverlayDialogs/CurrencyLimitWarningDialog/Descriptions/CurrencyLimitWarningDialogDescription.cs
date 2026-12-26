// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.CurrencyLimitWarningDialog.Descriptions.CurrencyLimitWarningDialogDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.CurrencyLimitWarningDialog.Descriptions
{
    public sealed class CurrencyLimitWarningDialogDescription
    {
        // PORTED_RVA: 0x4fa3030
        public string TitleTerm { get; }

        // PORTED_RVA: 0x4fa3038
        public string LostResourceLabelTerm { get; }

        // PORTED_RVA: 0x4fa3040
        // PORTED_RVA: 0x4fa3048
        public string ProbablyLostResourceLabelTerm { get; private set; }

        // PORTED_RVA: 0x4fa3050
        public string LostResourceDescriptionTerm { get; }

        // PORTED_RVA: 0x4fa3058
        public string DontNotifyLabelTerm { get; }

        // PORTED_RVA: 0x4fa3060
        public string DontNotifyCooldownGlobalTimerId { get; }

        // PORTED_RVA: 0x4fa21a8
        public CurrencyLimitWarningDialogDescription(IDictionary<string, object> descrNode)
        {
            TitleTerm = descrNode.GetString("title_term", string.Empty);
            LostResourceLabelTerm = descrNode.GetString("lost_resource_label_term", string.Empty);
            ProbablyLostResourceLabelTerm = descrNode.GetString("probably_lost_resource_label_term", string.Empty);
            LostResourceDescriptionTerm = descrNode.GetString("lost_resource_description_term", string.Empty);
            DontNotifyLabelTerm = descrNode.GetString("dont_notify_label_term", string.Empty);
            DontNotifyCooldownGlobalTimerId = descrNode.GetString("dont_notify_cooldown_global_timer_id", string.Empty);
        }
    }
}
