// PORTED_CLASS: Assets.Core.Game.Dialogs.Overlay.TermsPrivacy.TermsPrivacyDialogModel
using Assets.Core.Game.Dialogs.Base;
using Assets.Core.Models.Dialogs;

namespace Assets.Core.Game.Dialogs.Overlay.TermsPrivacy
{
    public sealed class TermsPrivacyDialogModel : DialogModel
    {
        public const string DialogId = "terms_and_privacy";

        // PORTED_RVA: 0x4dc917c
        public TermsPrivacyDialogModel(OverlayDialogDescription description)
            : base(description)
        {
        }
    }
}
