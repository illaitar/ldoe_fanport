// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.GraphicStateToggleController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Location.SunLight;
using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.OverlayDialogs
{
    public class GraphicStateToggleController : ControllerBase, IInitializePotentialDragHandler, IEventSystemHandler, IDragHandler, IEndDragHandler, IPointerClickHandler
    {
        public RectTransform ToggletTransform;
        public CustomText ToggleLabel;
        public Localize ToggleLabelLocalize;

        [Space]
        public Color UltraMinColor;
        public Color MinColor;
        public Color MidColor;
        public Color MaxColor;

        [Space]
        public Image ToggleBackground;

        [Space]
        public Sprite UltraMinBack;
        public Sprite MinBack;
        public Sprite MidBack;
        public Sprite MaxBack;

        [Space]
        public Vector3 UltraMinPos;
        public Vector3 MinPos;
        public Vector3 MidPos;
        public Vector3 MaxPos;

        public Action<GraphicsQuality> ChangeState;

        private Vector2 _beginDragPoint;
        private const string UltraMinStr = "ui_settings_dialog_graphics_ultralow";
        private const string MinStr = "ui_settings_dialog_graphics_low";
        private const string MidStr = "ui_settings_dialog_graphics_high";
        private const string MaxStr = "ui_settings_dialog_graphics_ultra";
        private bool _isDragged;
        private IMainSceneController _sceneController;

        public GraphicsQuality CurrentState { get; private set; }

        // PORTED_RVA: 0x4f11b94
        public void Init(GraphicsQuality state, IMainSceneController sceneController)
        {
            CurrentState = state;
            SetTogglePos(CurrentState);
            SetToggleVisual(CurrentState);
            _sceneController = sceneController;
        }

        // PORTED_RVA: 0x4f11c10
        private void CallChanged()
        {
            GraphicsQuality state = CalcToggleState();
            SetTogglePos(state);
            SetToggleVisual(state);
            if (CurrentState != state)
            {
                CurrentState = state;
                ChangeState?.Invoke(CurrentState);
            }
        }

        // PORTED_RVA: 0x4f11be8
        private void SetToggleState(GraphicsQuality state)
        {
            SetTogglePos(state);
            SetToggleVisual(state);
        }

        // PORTED_RVA: 0x4f1214c
        public void SetCurrentState(GraphicsQuality state)
        {
            CurrentState = state;
            SetTogglePos(CurrentState);
            SetToggleVisual(CurrentState);
        }

        // PORTED_RVA: 0x4f11de4
        private void SetTogglePos(GraphicsQuality state)
        {
            if (state == GraphicsQuality.UltraLow)
            {
                ToggletTransform.anchoredPosition = UltraMinPos;
            }
            else if (state == GraphicsQuality.Low)
            {
                ToggletTransform.anchoredPosition = MinPos;
            }
            else if (state == GraphicsQuality.High)
            {
                ToggletTransform.anchoredPosition = MidPos;
            }
            else if (state == GraphicsQuality.Ultra)
            {
                ToggletTransform.anchoredPosition = MaxPos;
            }
        }

        // PORTED_RVA: 0x4f11f24
        private void SetToggleVisual(GraphicsQuality state)
        {
            if (state == GraphicsQuality.UltraLow)
            {
                ToggleLabelLocalize.Term = UltraMinStr;
                ToggleLabel.color = UltraMinColor;
                ToggleBackground.sprite = UltraMinBack;
            }
            else if (state == GraphicsQuality.Low)
            {
                ToggleLabelLocalize.Term = MinStr;
                ToggleLabel.color = MinColor;
                ToggleBackground.sprite = MinBack;
            }
            else if (state == GraphicsQuality.High)
            {
                ToggleLabelLocalize.Term = MidStr;
                ToggleLabel.color = MidColor;
                ToggleBackground.sprite = MidBack;
            }
            else if (state == GraphicsQuality.Ultra)
            {
                ToggleLabelLocalize.Term = MaxStr;
                ToggleLabel.color = MaxColor;
                ToggleBackground.sprite = MaxBack;
            }
        }

        // PORTED_RVA: 0x4f11c8c
        private GraphicsQuality CalcToggleState()
        {
            float x = ToggletTransform.anchoredPosition.x;
            if (x <= (UltraMinPos.x + MinPos.x) * 0.5f)
            {
                return GraphicsQuality.UltraLow;
            }

            if (x <= (MinPos.x + MidPos.x) * 0.5f)
            {
                return GraphicsQuality.Low;
            }

            if (x <= (MidPos.x + MaxPos.x) * 0.5f)
            {
                return GraphicsQuality.High;
            }

            return GraphicsQuality.Ultra;
        }

        // PORTED_RVA: 0x4f1218c
        public void OnPointerClick(PointerEventData eventData)
        {
            if (_isDragged)
            {
                return;
            }

            Vector2 anchoredPosition = ToggletTransform.anchoredPosition;
            Vector3 worldPoint = _sceneController.UiController.MainCanvas.worldCamera.ScreenToWorldPoint(eventData.position);
            Vector3 localPoint = ToggletTransform.parent.InverseTransformPoint(worldPoint);
            ToggletTransform.anchoredPosition = new Vector2(Mathf.Clamp(localPoint.x, UltraMinPos.x, MaxPos.x), anchoredPosition.y);
            eventData.Use();
            CallChanged();
        }

        // PORTED_RVA: 0x4f12384
        public void OnEndDrag(PointerEventData eventData)
        {
            _isDragged = false;
            eventData.Use();
            CallChanged();
        }

        // PORTED_RVA: 0x4f123a0
        public void OnDrag(PointerEventData eventData)
        {
            _isDragged = true;
            Vector2 anchoredPosition = ToggletTransform.anchoredPosition;
            float dx = eventData.position.x - _beginDragPoint.x;
            ToggletTransform.anchoredPosition = new Vector2(Mathf.Clamp(anchoredPosition.x + dx, UltraMinPos.x, MaxPos.x), anchoredPosition.y);
            _beginDragPoint = eventData.position;
            SetToggleVisual(CalcToggleState());
        }

        // PORTED_RVA: 0x4f12434
        public void OnInitializePotentialDrag(PointerEventData eventData)
        {
            eventData.useDragThreshold = false;
            _beginDragPoint = eventData.position;
        }

        // PORTED_RVA: 0x4f12454
        public override void Dispose()
        {
            ChangeState = null;
            _sceneController = null;
        }
    }
}
