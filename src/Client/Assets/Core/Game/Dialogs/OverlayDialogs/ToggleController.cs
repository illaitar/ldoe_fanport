// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.ToggleController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Assets.Core.Game.Dialogs.OverlayDialogs
{
    public class ToggleController : ControllerBase, IInitializePotentialDragHandler, IEventSystemHandler, IDragHandler, IEndDragHandler, IPointerClickHandler
    {
        public RectTransform ToggletTransform;
        public CustomText ToggleLabel;
        public Localize ToggleLabelLocalize;
        public Vector3 OnPos;
        public Vector3 OffPos;
        public Action<bool> ChangeState;

        private bool _dragResult;
        private Vector2 _beginDragPoint;

        private const string OnStr = "ui_settings_dialog_toggle_on";
        private const string OffStr = "ui_settings_dialog_toggle_off";

        // PORTED_RVA: 0x4f1bdd4
        // PORTED_RVA: 0x4f1bddc
        public bool CurrentState { get; private set; }

        // PORTED_RVA: 0x4f1bde4
        public void Init(bool state)
        {
            CurrentState = state;
            SetToggleState();
        }

        // PORTED_RVA: 0x4f1be98
        private void CallChanged()
        {
            CurrentState = !CurrentState;
            SetToggleState();
            ChangeState?.Invoke(CurrentState);
        }

        // PORTED_RVA: 0x4f1bdec
        private void SetToggleState()
        {
            ToggletTransform.anchoredPosition = CurrentState ? OnPos : OffPos;
            ToggleLabelLocalize.Term = CurrentState ? OnStr : OffStr;
        }

        // PORTED_RVA: 0x4f1bed8
        public void OnPointerClick(PointerEventData eventData)
        {
            CallChanged();
        }

        // PORTED_RVA: 0x4f1bedc
        public void OnEndDrag(PointerEventData eventData)
        {
            eventData.eligibleForClick = true;
            if (_dragResult != CurrentState)
            {
                CallChanged();
            }
            else
            {
                SetToggleState();
            }
        }

        // PORTED_RVA: 0x4f1bf08
        public void OnDrag(PointerEventData eventData)
        {
            var anchoredPosition = ToggletTransform.anchoredPosition;
            anchoredPosition.x = Mathf.Clamp(
                eventData.position.x - _beginDragPoint.x + anchoredPosition.x,
                OffPos.x,
                OnPos.x);
            ToggletTransform.anchoredPosition = anchoredPosition;
            _dragResult = anchoredPosition.x > 0f;
            ToggleLabelLocalize.Term = anchoredPosition.x > 0f ? OnStr : OffStr;
            _beginDragPoint = eventData.position;
        }

        // PORTED_RVA: 0x4f1bff0
        public void OnInitializePotentialDrag(PointerEventData eventData)
        {
            eventData.eligibleForClick = false;
            _beginDragPoint = eventData.position;
        }

        // PORTED_RVA: 0x4f1c010
        public override void Dispose()
        {
            ChangeState = null;
        }

        // PORTED_RVA: 0x4f1c01c
        public ToggleController()
        {
        }
    }
}
