// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.Exchange.ExchangeBubble
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.Inventory.Exchange
{
    public class ExchangeBubble : MonoBehaviour
    {
        [SerializeField]
        private Image _image;
        [SerializeField]
        private CustomText _title;
        [SerializeField]
        private CustomText _text;

        // PORTED_RVA: 0x50d2d0c
        public void Draw(Sprite sprite, string title, string text)
        {
            _image.sprite = sprite;
            _title.text = title;
            _text.text = text;
        }

        // PORTED_RVA: 0x50d2d64
        public void Draw(string title, string text)
        {
            _title.text = title;
            _text.text = text;
        }

        // PORTED_RVA: 0x50d2da4
        public ExchangeBubble()
        {
        }
    }
}
