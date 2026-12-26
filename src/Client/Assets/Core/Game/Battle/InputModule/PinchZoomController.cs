// PORTED_CLASS: Assets.Core.Game.Battle.InputModule.PinchZoomController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.InputModule
{
    public class PinchZoomController : global::Assets.Core.Any.BaseCoreController
    {
        private readonly global::Assets.Core.Game.Battle.InputModule.InputModel _inputContext;
        private const float PinchStep = 200f;
        private float _cachedPinchValue;

        // PORTED_RVA: 0x4aa1450
        // PORTED_RVA: 0x4aa1458
        public bool IsPinching { get; private set; }

        // PORTED_RVA: 0x4a9b930
        public PinchZoomController(global::Assets.Core.Game.Battle.InputModule.InputModel inputContext)
        {
            _inputContext = inputContext;
        }

        // PORTED_RVA: 0x4aa1460
        protected override void OnActivate()
        {
            AttachPinchListeners();
        }

        // PORTED_RVA: 0x4aa1464
        private void AttachPinchListeners()
        {
            global::Assets.Core.Game.Battle.Touch.TouchController.OnPinchProceed += OnPinchProceed;
            global::Assets.Core.Game.Battle.Touch.TouchController.OnPinchStart += OnPinchStart;
            global::Assets.Core.Game.Battle.Touch.TouchController.OnPinchEnd += OnPinchEnd;
        }

        // PORTED_RVA: 0x4aa1588
        private void DetachPinchListeners()
        {
            global::Assets.Core.Game.Battle.Touch.TouchController.OnPinchProceed -= OnPinchProceed;
            global::Assets.Core.Game.Battle.Touch.TouchController.OnPinchStart -= OnPinchStart;
            global::Assets.Core.Game.Battle.Touch.TouchController.OnPinchEnd -= OnPinchEnd;
        }

        // PORTED_RVA: 0x4aa16ac
        private void OnPinchStart(global::Assets.Core.Game.Battle.Touch.TouchControllerPinch pinch)
        {
            IsPinching = true;
            _cachedPinchValue = pinch.TotalMagnitudePinch;
        }

        // PORTED_RVA: 0x4aa16dc
        private void OnPinchProceed(global::Assets.Core.Game.Battle.Touch.TouchControllerPinch pinch)
        {
            float delta = 0f;
            if (global::UnityEngine.Mathf.Abs(_cachedPinchValue - pinch.TotalMagnitudePinch) > PinchStep)
            {
                delta = _cachedPinchValue - pinch.TotalMagnitudePinch;
                _cachedPinchValue = pinch.TotalMagnitudePinch;
            }

            _inputContext.SetZoomScrollDelta(delta);
        }

        // PORTED_RVA: 0x4aa1768
        private void OnPinchEnd(global::Assets.Core.Game.Battle.Touch.TouchControllerPinch pinch)
        {
            IsPinching = false;
            _inputContext.SetZoomScrollDelta(0f);
        }

        // PORTED_RVA: 0x4aa1790
        protected override void OnDeactivate()
        {
            DetachPinchListeners();
        }
    }
}
