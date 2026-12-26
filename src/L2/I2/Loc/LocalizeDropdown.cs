// PORTED_CLASS: I2.Loc.LocalizeDropdown
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace I2.Loc
{
    [AddComponentMenu("I2/Localization/Localize Dropdown")]
    public class LocalizeDropdown : MonoBehaviour
    {
        public List<string> _Terms = new List<string>();
        private bool _LocalizeOnStart = false;

        // PORTED_RVA: 0x8c85b18
        public void Start()
        {
            if (!IsLdoeLocalizeOnStart())
            {
                return;
            }
            LocalizationManager.OnLocalizeEvent += OnLocalize;
            OnLocalize();
        }

        // PORTED_RVA: 0x8c85e2c
        public void OnDestroy()
        {
            LocalizationManager.OnLocalizeEvent -= OnLocalize;
        }

        // PORTED_RVA: 0x8c85fa4
        private void OnEnable()
        {
            if (!IsLdoeLocalizeOnStart())
            {
                return;
            }
            if (_Terms.Count == 0)
            {
                FillValues();
            }
            OnLocalize();
        }

        // PORTED_RVA: 0x8c85d40
        public void OnLocalize()
        {
            if (!enabled || gameObject == null || !gameObject.activeInHierarchy)
            {
                return;
            }
            if (string.IsNullOrEmpty(LocalizationManager.CurrentLanguage))
            {
                return;
            }
            UpdateLocalization();
        }

        // PORTED_RVA: 0x8c86010
        private void FillValues()
        {
            Dropdown dropdown = GetComponent<Dropdown>();
            if (dropdown == null && I2Utils.IsPlaying())
            {
                FillValuesTMPro();
                return;
            }
            foreach (Dropdown.OptionData option in dropdown.options)
            {
                _Terms.Add(option.text);
            }
        }

        // PORTED_RVA: 0x8c86248
        public void UpdateLocalization()
        {
            Dropdown dropdown = GetComponent<Dropdown>();
            if (dropdown == null)
            {
                UpdateLocalizationTMPro();
                return;
            }
            dropdown.options.Clear();
            foreach (string term in _Terms)
            {
                string translation = LocalizationManager.GetTranslation(term);
                dropdown.options.Add(new Dropdown.OptionData(translation));
            }
            dropdown.RefreshShownValue();
        }

        // PORTED_RVA: 0x8c86798
        public void UpdateLocalizationTMPro()
        {
            TMP_Dropdown dropdown = GetComponent<TMP_Dropdown>();
            if (dropdown == null)
            {
                return;
            }
            dropdown.options.Clear();
            foreach (string term in _Terms)
            {
                string translation = LocalizationManager.GetTranslation(term);
                dropdown.options.Add(new TMP_Dropdown.OptionData(translation));
            }
            dropdown.RefreshShownValue();
        }

        // PORTED_RVA: 0x8c86578
        private void FillValuesTMPro()
        {
            TMP_Dropdown dropdown = GetComponent<TMP_Dropdown>();
            if (dropdown == null)
            {
                return;
            }
            foreach (TMP_Dropdown.OptionData option in dropdown.options)
            {
                _Terms.Add(option.text);
            }
        }

        // PORTED_RVA: 0x8c86aa8
        public void SubscribeToLocalizeEvent()
        {
            LocalizationManager.OnLocalizeEvent += OnLocalize;
        }

        // PORTED_RVA: 0x8c86b44
        public void UnsubscribeFromLocalizeEvent()
        {
            LocalizationManager.OnLocalizeEvent -= OnLocalize;
        }

        // PORTED_RVA: 0x8c86be0
        private bool IsLdoeLocalizeOnStart()
        {
            return _LocalizeOnStart;
        }

        // PORTED_RVA: 0x8c86be8
        public LocalizeDropdown()
        {
        }
    }
}
