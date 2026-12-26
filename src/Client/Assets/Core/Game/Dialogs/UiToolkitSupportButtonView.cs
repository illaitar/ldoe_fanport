// PORTED_CLASS: Assets.Core.Game.Dialogs.UiToolkitSupportButtonView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using UnityEngine.Events;
using UnityEngine.UIElements;

namespace Assets.Core.Game.Dialogs
{
    public sealed class UiToolkitSupportButtonView : ISupportButtonView
    {
        private readonly Button _button;

        // PORTED_RVA: 0x4daa7b0
        // PORTED_RVA: 0x4daa7b8
        public bool IsVisible { get; private set; }

        // PORTED_RVA: 0x4daa7c0
        public UiToolkitSupportButtonView(Button button)
        {
            _button = button;
            if (_button != null)
            {
                _button.style.display = DisplayStyle.None;
            }

            IsVisible = false;
        }

        // PORTED_RVA: 0x4daa830
        public void SetVisibility(bool isVisible)
        {
            IsVisible = isVisible;
            if (_button != null)
            {
                _button.style.display = isVisible ? DisplayStyle.Flex : DisplayStyle.None;
            }
        }

        // PORTED_RVA: 0x4daa92c
        public void SetNotificationVisibility(bool isVisible)
        {
        }

        // PORTED_RVA: 0x4daa930
        public void AddClickListener(UnityAction listener)
        {
            if (_button != null && listener != null)
            {
                _button.clicked += listener.Invoke;
            }
        }

        // PORTED_RVA: 0x4daa9c4
        public void RemoveClickListener(UnityAction listener)
        {
            if (_button != null && listener != null)
            {
                _button.clicked -= listener.Invoke;
            }
        }
    }
}
