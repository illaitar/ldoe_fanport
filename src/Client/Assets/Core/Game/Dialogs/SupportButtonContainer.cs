// PORTED_CLASS: Assets.Core.Game.Dialogs.SupportButtonContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs
{
    public sealed class SupportButtonContainer : MonoBehaviour, ISupportButtonView
    {
        [SerializeField]
        private GameObject _root;
        [SerializeField]
        private Button _supportButton;
        [SerializeField]
        private GameObject _notificationRoot;

        // PORTED_RVA: 0x4d39514
        public Button SupportButton => _supportButton;

        // PORTED_RVA: 0x4d3951c
        public bool IsVisible => _root.activeSelf;

        // PORTED_RVA: 0x4d39534
        public void SetVisibility(bool isVisible)
        {
            if (_root.activeSelf != isVisible)
            {
                _root.SetActive(isVisible);
            }
        }

        // PORTED_RVA: 0x4d39540
        public void SetNotificationVisibility(bool isVisible)
        {
            if (_notificationRoot != null && _notificationRoot.activeSelf != isVisible)
            {
                _notificationRoot.SetActive(isVisible);
            }
        }

        // PORTED_RVA: 0x4d395d0
        public void AddClickListener(UnityAction listener)
        {
            _supportButton.onClick.AddListener(listener);
        }

        // PORTED_RVA: 0x4d395f4
        public void RemoveClickListener(UnityAction listener)
        {
            _supportButton.onClick.RemoveListener(listener);
        }

        // PORTED_RVA: 0x4d39618
        public SupportButtonContainer()
        {
        }
    }
}
