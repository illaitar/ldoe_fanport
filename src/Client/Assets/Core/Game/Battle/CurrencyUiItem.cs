// PORTED_CLASS: Assets.Core.Game.Battle.CurrencyUiItem
using System;
using Assets.Core.Manager;
using Assets.Core.UI.Common.ResourceView;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Battle
{
    public sealed class CurrencyUiItem : MonoBehaviour, IResourceView
    {
        [SerializeField]
        private GameObject _root;

        [SerializeField]
        private CustomText _amount;

        [SerializeField]
        private Image _icon;

        // PORTED_RVA: 0x4a365c0
        public GameObject Root => _root;

        // PORTED_RVA: 0x4a35b9c
        public void InitialDraw(string text, Sprite icon)
        {
            _amount.SetText(text);
            _icon.sprite = icon;
        }

        // PORTED_RVA: 0x4a365c8
        public void InitTooltip(GameManager manager, string caption, string description, bool useLocalization)
        {
            throw new NotImplementedException();
        }

        // PORTED_RVA: 0x4a36600
        public void Draw(string text, bool isGrow)
        {
            _amount.SetText(text);
        }

        // PORTED_RVA: 0x4a36618
        public CurrencyUiItem()
        {
        }
    }
}
