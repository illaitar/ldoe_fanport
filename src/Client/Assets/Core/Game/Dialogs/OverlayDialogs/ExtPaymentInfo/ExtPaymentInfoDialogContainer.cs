// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.ExtPaymentInfo.ExtPaymentInfoDialogContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.UI.State;
using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.ExtPaymentInfo
{
    public class ExtPaymentInfoDialogContainer : MonoBehaviour
    {
        public Localize TitleText;
        public Localize ContentText;
        public Button LicenseButton;
        public CustomText LicenseButtonText;
        public StateGroup DialogVariant;
        public TMP_InputField EmailInput;
        public Button SaveEmailButton;
        public Localize SaveEmailButtonText;
        public Button EmailPrivacyPolicyButton;
        public Localize EmailErrorText;
        public Localize EmailPrivacyPolicyText;

        // PORTED_RVA: 0x4f8d1f4
        public void HideEmail()
        {
            DialogVariant.State = 5;
        }

        // PORTED_RVA: 0x4f8d214
        public void ShowEmailNeutral()
        {
            DialogVariant.State = 0;
        }

        // PORTED_RVA: 0x4f8d234
        public void EmailBeingEditedAndCorrect()
        {
            DialogVariant.State = 1;
        }

        // PORTED_RVA: 0x4f8d254
        public void EmailBeingEditedAndIncorrect()
        {
            DialogVariant.State = 4;
        }

        // PORTED_RVA: 0x4f8d274
        public ExtPaymentInfoDialogContainer()
        {
        }
    }
}
