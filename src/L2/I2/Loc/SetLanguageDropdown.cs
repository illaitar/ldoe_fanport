// PORTED_CLASS: I2.Loc.SetLanguageDropdown
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace I2.Loc
{
    [AddComponentMenu("I2/Localization/SetLanguage Dropdown")]
    public class SetLanguageDropdown : MonoBehaviour
    {
        // PORTED_RVA: 0x8c973dc
        private void OnEnable()
        {
            Dropdown dropdown = GetComponent<Dropdown>();
            if (dropdown == null)
            {
                return;
            }
            string currentLanguage = LocalizationManager.CurrentLanguage;
            if (LocalizationManager.Sources.Count == 0)
            {
                LocalizationManager.UpdateSources();
            }
            List<string> languages = LocalizationManager.GetAllLanguages(true);
            dropdown.ClearOptions();
            dropdown.AddOptions(languages);
            dropdown.value = languages.IndexOf(currentLanguage);
            dropdown.onValueChanged.RemoveListener(OnValueChanged);
            dropdown.onValueChanged.AddListener(OnValueChanged);
        }

        // PORTED_RVA: 0x8c97620
        private void OnValueChanged(int index)
        {
            Dropdown dropdown = GetComponent<Dropdown>();
            if (index < 0)
            {
                index = 0;
                dropdown.value = index;
            }
            LocalizationManager.CurrentLanguage = dropdown.options[index].text;
        }

        // PORTED_RVA: 0x8c97708
        public SetLanguageDropdown()
        {
        }
    }
}
