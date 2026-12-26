// PORTED_CLASS: Assets.Core.Game.Dialogs.CurrencyView.CurrencyViewContainer
using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.CurrencyView
{
    [Serializable]
    public sealed class CurrencyViewContainer
    {
        [Space]
        [SerializeField]
        private GameObject _root;

        [SerializeField]
        private Image _currencyIcon;

        [SerializeField]
        private CustomText _currencyAmount;

        // PORTED_RVA: 0x52122cc
        public GameObject Root => _root;

        // PORTED_RVA: 0x52122d4
        public Image CurrencyIcon => _currencyIcon;

        // PORTED_RVA: 0x52122dc
        public CustomText CurrencyAmount => _currencyAmount;

        // PORTED_RVA: 0x52122e4
        public CurrencyViewContainer(Image currencyIcon, CustomText currencyAmount)
        {
            _currencyIcon = currencyIcon;
            _currencyAmount = currencyAmount;
        }
    }
}
