// PORTED_CLASS: I2.Loc.SetLanguage
using UnityEngine;

namespace I2.Loc
{
    [AddComponentMenu("I2/Localization/SetLanguage Button")]
    public class SetLanguage : MonoBehaviour
    {
        public string _Language;

        // PORTED_RVA: 0x8c97340
        private void OnClick()
        {
            ApplyLanguage();
        }

        // PORTED_RVA: 0x8c97344
        public void ApplyLanguage()
        {
            if (LocalizationManager.HasLanguage(_Language, true, true, true))
            {
                LocalizationManager.CurrentLanguage = _Language;
            }
        }

        // PORTED_RVA: 0x8c973d4
        public SetLanguage()
        {
        }
    }
}
