// PORTED_CLASS: Assets.Core.Game.GlobalMap.MapUI.Pointers.MapFollowPointer
using System;
using Assets.Core.Any;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Assets.Core.Game.GlobalMap.MapUI.Pointers
{
    public class MapFollowPointer : FollowPointer
    {
        [Space]
        public Button Button;

        [Space]
        public Image Icon;

        public RectTransform IconTransform;

        private CameraDrag _mapCameraDrag;

        // PORTED_RVA: 0x4850f2c
        // PORTED_RVA: 0x4850fc8
        public event Action OnClickEvent;

        // PORTED_RVA: 0x4851064
        public override void Init(Canvas canvas, Camera targetCamera)
        {
            base.Init(canvas, targetCamera);
            Button.onClick.AddListener(OnFocusButtonClick);
        }

        // PORTED_RVA: 0x4850d68
        public void Setup(CameraDrag mapCameraDrag)
        {
            _mapCameraDrag = mapCameraDrag;
            _mapCameraDrag.ZoomChanged += OnZoomChanged;
        }

        // PORTED_RVA: 0x4851118
        private void OnFocusButtonClick()
        {
            if (_mapCameraDrag != null)
            {
                _mapCameraDrag.Focus(TargetPoint);
            }
            OnClickEvent?.Invoke();
        }

        // PORTED_RVA: 0x48511c4
        protected override void ActivateIcons(bool state)
        {
            base.ActivateIcons(state);
            Icon.enabled = state;
        }

        // PORTED_RVA: 0x48511fc
        protected override void OnUpdatePosition()
        {
            base.OnUpdatePosition();
            IconTransform.rotation = Quaternion.identity;
        }

        // PORTED_RVA: 0x4851268
        protected override void OnButtonUp(PointerEventData eventData)
        {
            OnFocusButtonClick();
        }

        // PORTED_RVA: 0x485126c
        private void OnZoomChanged()
        {
            RecalculateScreenRect();
        }

        // PORTED_RVA: 0x4851274
        public override void Dispose()
        {
            _mapCameraDrag.ZoomChanged -= OnZoomChanged;
            Button.onClick.RemoveListener(OnFocusButtonClick);
            base.Dispose();
        }

        // PORTED_RVA: 0x4851374
        public MapFollowPointer()
        {
        }
    }
}
