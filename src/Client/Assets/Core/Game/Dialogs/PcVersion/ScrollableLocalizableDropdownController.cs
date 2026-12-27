// PORTED_CLASS: Assets.Core.Game.Dialogs.PcVersion.ScrollableLocalizableDropdownController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using Assets.Core.Extensions;
using Extensions;
using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.PcVersion
{
    public class ScrollableLocalizableDropdownController : MonoBehaviour
    {
        public TMP_Dropdown Dropdown;
        [SerializeField]
        private LocalizeDropdown _localizeDropdown;
        [SerializeField]
        private RectTransform _dropdownViewport;
        [SerializeField]
        private RectTransform _dropdownItem;
        [SerializeField]
        private RectTransform _dropdownTemplate;
        [SerializeField]
        private RectTransform _content;
        [SerializeField]
        private ScrollRect _dropdownScrollRect;
        [SerializeField]
        private Scrollbar _dropdownScrollbar;
        [SerializeField]
        private Image _expandedArrowImage;
        private bool _dropdownCreated;

        // PORTED_RVA: 0x4eff214
        public void Init()
        {
            ForceDropdownTemplateLayoutRebuild(_dropdownTemplate, _content);
            AdjustScrollEnabled();
        }

        // PORTED_RVA: 0x4eff86c
        public void Dispose()
        {
            Dropdown.onValueChanged.RemoveAllListeners();
            Dropdown.options.Clear();
            _localizeDropdown._Terms.Clear();
        }

        // PORTED_RVA: 0x4eff2b0
        public void EnableAutoLocalization()
        {
        }

        // PORTED_RVA: 0x4eff238
        public void AddLocalizableTerms(List<string> terms)
        {
            _localizeDropdown._Terms.AddRange(terms);
        }

        // PORTED_RVA: 0x4eff298
        public void UpdateLocalization()
        {
            _localizeDropdown.UpdateLocalization();
        }

        // PORTED_RVA: 0x4f0299c
        public void OnDropdownCreated()
        {
            _dropdownCreated = true;
            OnVisibilityChanged(true);
        }

        // PORTED_RVA: 0x4f02a44
        public void OnSelect()
        {
            if (_dropdownCreated)
            {
                OnVisibilityChanged(false);
            }
        }

        // PORTED_RVA: 0x4f02a58
        public void OnDropdownDestroyed()
        {
            _dropdownCreated = false;
        }

        // PORTED_RVA: 0x4f029ac
        private void OnVisibilityChanged(bool isVisible)
        {
            float z = isVisible ? 270f : 90f;
            _expandedArrowImage.rectTransform.rotation = Quaternion.Euler(0f, 0f, z);
        }

        // PORTED_RVA: 0x4f028dc
        private void AdjustScrollEnabled()
        {
            float itemHeight = _dropdownItem.GetHeight();
            float viewportHeight = _dropdownViewport.GetHeight();
            bool needScroll = viewportHeight < itemHeight * Dropdown.options.Count;
            _dropdownScrollRect.enabled = needScroll;
            _dropdownScrollbar.gameObject.SetSafeActive(needScroll);
        }

        // PORTED_RVA: 0x4f027c0
        private void ForceDropdownTemplateLayoutRebuild(RectTransform dropdownTemplate, RectTransform content)
        {
            if (dropdownTemplate == null || content == null)
            {
                return;
            }

            dropdownTemplate.gameObject.SetActive(true);
            LayoutRebuilder.ForceRebuildLayoutImmediate(dropdownTemplate);
            LayoutRebuilder.ForceRebuildLayoutImmediate(content);
            dropdownTemplate.gameObject.SetSafeActive(false);
        }

        // PORTED_RVA: 0x4f02a60
        public ScrollableLocalizableDropdownController()
        {
        }
    }
}
