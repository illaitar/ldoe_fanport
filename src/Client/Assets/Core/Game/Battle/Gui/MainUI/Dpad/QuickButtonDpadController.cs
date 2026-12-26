// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.Dpad.QuickButtonDpadController
using Assets.Core.Game.Battle.InputModule;
using Assets.Core.Game.Battle.Touch;
using Assets.Core.Manager;
using UnityEngine;

namespace Assets.Core.Game.Battle.Gui.MainUI.Dpad
{
    public class QuickButtonDpadController : DpadController
    {
        // PORTED_RVA: 0x4ce8c04
        public override void Init(GameManager manager, IDpadProducer dpadProducer)
        {
            base.Init(manager, dpadProducer);
            _isDpadMoveable = false;
        }

        // PORTED_RVA: 0x4ce8c1c
        protected override void UpdateVisibility(bool force = false)
        {
            if (_isVisible == _isUiEnabled && !force)
            {
                return;
            }

            _isVisible = _isUiEnabled;
            ResetPosition();
        }

        // PORTED_RVA: 0x4ce8c3c
        protected override (Vector2, float, Vector2) CalculateSwipeData(TouchControllerGesture gesture, Vector2 startPosition, DpadContainer container)
        {
            Vector2 delta = gesture.Position - startPosition;
            float radius = container.DpadTransform.sizeDelta.x * 0.5f;
            float t = Mathf.Clamp01(Mathf.Min(delta.magnitude, radius) / radius);
            Vector2 scaled = delta * (t * 0.2f + 0.05f);
            Vector2 joystickPos = scaled.normalized * Mathf.Min(scaled.magnitude, radius);
            Vector2 direction = (gesture.Position - startPosition).normalized;
            float speed = joystickPos.magnitude / radius;
            return (direction, speed, joystickPos);
        }

        // PORTED_RVA: 0x4ce8e78
        protected override void CalculateScreenArea()
        {
            _defaultPos = DpadContainer.DpadTransform.anchoredPosition;
            ResetPosition();
            _startDistance = 0f;
        }

        // PORTED_RVA: 0x4ce8ed8
        protected override bool IsWrongGesturePosition(TouchControllerGesture gesture)
        {
            return RectTransformUtility.RectangleContainsScreenPoint(DpadContainer.DpadTransform, gesture.StartPosition);
        }

        // PORTED_RVA: 0x4ce8f58
        protected override DpadAxesEventSource GetDpadAxesEventSource()
        {
            return _manager.InputController.InputModel.QuickButtonDpadAxesEventSource;
        }

        // PORTED_RVA: 0x4ce8f84
        public QuickButtonDpadController()
        {
        }
    }
}
