// PORTED_CLASS: Assets.Core.Game.Dialogs.BanDialogViewDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Game.Dialogs
{
    public class BanDialogViewDescription
    {
        // PORTED_RVA: 0x4d219d4
        public IDictionary<string, string> BanReasonLabels { get; }
        // PORTED_RVA: 0x4d219dc
        public string DefaultBanReasonLabel { get; }
        // PORTED_RVA: 0x4d219e4
        public string PermanentBanLabel { get; }

        // PORTED_RVA: 0x4d219ec
        public BanDialogViewDescription(IDictionary<string, object> descrNode)
        {
            BanReasonLabels = descrNode.GetDictionaryStringString("ban_reason_labels");
            DefaultBanReasonLabel = descrNode.GetString("default_ban_reason_label", string.Empty);
            PermanentBanLabel = descrNode.GetString("permanent_ban_label", string.Empty);
        }

        // PORTED_RVA: 0x4d21aec
        public string GetReasonLabel(string reason)
        {
            return BanReasonLabels.ContainsKey(reason) ? BanReasonLabels[reason] : DefaultBanReasonLabel;
        }
    }
}
