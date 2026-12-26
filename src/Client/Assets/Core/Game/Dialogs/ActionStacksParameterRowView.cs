// PORTED_CLASS: Assets.Core.Game.Dialogs.ActionStacksParameterRowView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs
{
    public class ActionStacksParameterRowView : MonoBehaviour
    {
        [SerializeField]
        private LayoutElement _layoutElement;
        [SerializeField]
        private Image _iconImage;
        [SerializeField]
        private CustomText _textLabel;

        // PORTED_RVA: 0x4d1ba28
        public void SetHeight(float height)
        {
            _layoutElement.minHeight = height;
            _layoutElement.preferredHeight = height;
        }

        // PORTED_RVA: 0x4d1ba78
        public void SetIcon(Sprite sprite)
        {
            _iconImage.sprite = sprite;
        }

        // PORTED_RVA: 0x4d1ba90
        public void SetText(string text)
        {
            _textLabel.text = text;
        }

        // PORTED_RVA: 0x4d1baa8
        public ActionStacksParameterRowView()
        {
        }
    }
}
