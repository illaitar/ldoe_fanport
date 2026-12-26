// PORTED_CLASS: Client.UI.Common.TabView.View.TabView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using Assets.Core.Extensions;
using Assets.Core.Game.UI.State;
using Assets.Core.UI.Common;
using Assets.Core.UI.Common.NotificationBubleView;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Extensions;

namespace Client.UI.Common.TabView.View
{
    public class TabView : ViewBase, ITabView
    {
        [Space]
        [SerializeField]
        private ButtonWithEvents _button;

        [SerializeField]
        private Image _image;

        [SerializeField]
        private StateElementBase _state;

        [Space]
        [SerializeField]
        private NotificationBubbleView _notificationBubbleView;

        [SerializeField]
        private NotificationSimpleView _notificationSimpleView;

        [SerializeField]
        private StateElementBase _completedState;

        // PORTED_RVA: 0x48ef0d0
        // PORTED_RVA: 0x48ef16c
        public event Action TabClicked;

        // PORTED_RVA: 0x48ef208
        public void SetActive(bool isActive)
        {
            GameObject.SetSafeActive(isActive);
        }

        // PORTED_RVA: 0x48ef228
        public void SetImage(Sprite spriteItem)
        {
            _image.sprite = spriteItem;
        }

        // PORTED_RVA: 0x48ef240
        public Vector2 GetScreenPosition()
        {
            Canvas rootCanvas = GetComponentInParent<Canvas>().rootCanvas;
            Camera worldCamera = rootCanvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : rootCanvas.worldCamera;
            return RectTransformUtility.WorldToScreenPoint(worldCamera, transform.position);
        }

        // PORTED_RVA: 0x48ef334
        public void SetSelected(bool isSelected)
        {
            _state.State = isSelected ? 2 : 1;
        }

        // PORTED_RVA: 0x48ef35c
        public void SetBlocked(bool isBlocked)
        {
            _state.State = isBlocked ? 0 : 1;
        }

        // PORTED_RVA: 0x48ef380
        public void SetCompleted(bool isCompleted)
        {
            _completedState.State = isCompleted ? 1 : 0;
        }

        // PORTED_RVA: 0x48ef3a0
        public void DrawNotification(bool isNew, int notificationsCount, bool showIcon)
        {
            _notificationSimpleView.Draw(isNew);
            if (!isNew)
            {
                _notificationBubbleView.Draw(notificationsCount, showIcon);
            }
        }

        // PORTED_RVA: 0x48ef40c
        private void OnButtonDown(PointerEventData pointerEventData)
        {
            TabClicked?.Invoke();
        }

        // PORTED_RVA: 0x48ef428
        protected override void OnInit()
        {
            _button.PointerDown += OnButtonDown;
        }

        // PORTED_RVA: 0x48ef4b4
        protected override void OnDispose()
        {
            _button.PointerDown -= OnButtonDown;
        }

        // PORTED_RVA: 0x48ef540
        public TabView()
        {
        }
    }
}
