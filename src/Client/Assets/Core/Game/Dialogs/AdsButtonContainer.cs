// PORTED_CLASS: Assets.Core.Game.Dialogs.AdsButtonContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System;
using Assets.Core.Game.UI.State;
using Extensions;
using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Utils;

namespace Assets.Core.Game.Dialogs
{
    public sealed class AdsButtonContainer : MonoBehaviour
    {
        private enum TimerLayout
        {
            Disabled = 0,
            Enabled = 1,
        }

        private enum AdImpressionsLayout
        {
            Disabled = 0,
            Enabled = 1,
        }

        private enum AdImpressionsInteractivity
        {
            Interactive = 0,
            NonInteractive = 1,
        }

        private enum SkipAdsLayout
        {
            AdsEnabled = 0,
            SkipAdsEnabled = 1,
        }

        [SerializeField]
        private GameObject _root;
        [SerializeField]
        private Button _button;
        [SerializeField]
        private CustomText _iconLabelAmount;
        [SerializeField]
        private Localize _labelLocalize;
        [SerializeField]
        private StateElementBase _timerLayout;
        [SerializeField]
        private CustomText _timerAmount;
        [SerializeField]
        private StateElementBase _skipAdsLayout;
        [SerializeField]
        private StateElementBase _adImpressionsLayout;
        [SerializeField]
        private StateElementBase _adImpressionsInteractivity;
        [SerializeField]
        private CustomText _adImpressionsAmount;

        // PORTED_RVA: 0x4d20680
        // PORTED_RVA: 0x4d2071c
        public event Action Destroyed;

        // PORTED_RVA: 0x4d207b8
        public Button Button => _button;

        // PORTED_RVA: 0x4d207c0
        public void SetActive(bool isActive)
        {
            _root.SetSafeActive(isActive);
        }

        // PORTED_RVA: 0x4d207cc
        public void SetInteractable(bool isInteractable)
        {
            _button.interactable = isInteractable;
            _adImpressionsInteractivity.State = isInteractable
                ? (int)AdImpressionsInteractivity.Interactive
                : (int)AdImpressionsInteractivity.NonInteractive;
        }

        // PORTED_RVA: 0x4d20818
        public void SetIconLabelAmount(int amount)
        {
            _iconLabelAmount.text = amount.ToString();
        }

        // PORTED_RVA: 0x4d20858
        public void SetLabelTerm(string term)
        {
            if (_labelLocalize != null && !string.IsNullOrEmpty(term))
            {
                _labelLocalize.SetTerm(term);
            }
        }

        // PORTED_RVA: 0x4d20900
        public void SetTimer(bool isActive, double amount)
        {
            _timerLayout.State = isActive ? (int)TimerLayout.Enabled : (int)TimerLayout.Disabled;
            float clamped = (float)amount;
            if (clamped <= 0f)
            {
                clamped = 0f;
            }
            _timerAmount.text = TextHelper.ParsTime(clamped);
        }

        // PORTED_RVA: 0x4d209ac
        public void SetSkipAdsLayout(bool isSkipAdsAvailable)
        {
            _skipAdsLayout.State = isSkipAdsAvailable ? (int)SkipAdsLayout.SkipAdsEnabled : (int)SkipAdsLayout.AdsEnabled;
        }

        // PORTED_RVA: 0x4d209cc
        public void SetImpressions(bool isActive, int amount, int maxAmount)
        {
            _adImpressionsLayout.State = isActive ? (int)AdImpressionsLayout.Enabled : (int)AdImpressionsLayout.Disabled;
            _adImpressionsAmount.text = string.Format("{0}/{1}", amount, maxAmount);
        }

        // PORTED_RVA: 0x4d20aa0
        private void OnDestroy()
        {
            Destroyed?.Invoke();
        }

        // PORTED_RVA: 0x4d20abc
        public AdsButtonContainer()
        {
        }
    }
}
