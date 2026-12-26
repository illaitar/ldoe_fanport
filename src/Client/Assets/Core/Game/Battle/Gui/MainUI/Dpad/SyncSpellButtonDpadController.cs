// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.Dpad.SyncSpellButtonDpadController
using Assets.Core.Game.Battle.InputModule;
using Assets.Core.Game.Battle.Touch;
using Assets.Core.Manager;
using Extensions;
using UnityEngine;

namespace Assets.Core.Game.Battle.Gui.MainUI.Dpad
{
    public class SyncSpellButtonDpadController : DpadController
    {
        [SerializeField]
        private Camera _camera;

        private readonly DpadAxesEventSource _axesEventSource;

        // PORTED_RVA: 0x4cea940
        public override void Init(GameManager manager, IDpadProducer dpadProducer)
        {
            base.Init(manager, dpadProducer);
            _isDpadMoveable = false;
        }

        // PORTED_RVA: 0x4cea958
        protected override void UpdateVisibility(bool force = false)
        {
            if (_isVisible == _isUiEnabled && !force)
            {
                return;
            }

            _isVisible = _isUiEnabled;
            DpadContainer.DpadView.SetSafeActive(_isUiEnabled);
            ResetPosition();
        }

        // PORTED_RVA: 0x4cea9ac
        protected override void CalculateScreenArea()
        {
            _startDistance = 0f;
            _defaultPos = DpadContainer.DpadTransform.anchoredPosition;
            ResetPosition();
        }

        // PORTED_RVA: 0x4cea9e4
        protected override bool IsWrongGesturePosition(TouchControllerGesture gesture)
        {
            return !RectTransformUtility.RectangleContainsScreenPoint(DpadContainer.DpadTransform, gesture.Position, _camera);
        }

        // PORTED_RVA: 0x4ceaa78
        protected override DpadAxesEventSource GetDpadAxesEventSource()
        {
            return _axesEventSource;
        }

        // PORTED_RVA: 0x4ceaa80
        public void SetPosition(Vector3 position)
        {
            DpadContainer.DpadTransform.position = position;
        }

        // PORTED_RVA: 0x4ceaaa4
        public SyncSpellButtonDpadController()
        {
            _axesEventSource = new DpadAxesEventSource();
        }
    }
}
