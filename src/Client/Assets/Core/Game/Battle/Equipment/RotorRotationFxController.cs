// PORTED_CLASS: Assets.Core.Game.Battle.Equipment.RotorRotationFxController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Equipment
{
    public class RotorRotationFxController : global::Assets.Core.Game.ControllerBase
    {
        public global::UnityEngine.Transform Transform;
        public float SpinAcceleration = 15f;
        public float SpinSpeedMax = 30f;
        public float SpinDeceleration = 3f;
        private float _speed;
        private float _currentSpeed;
        private float _rotationSpeedIncrease;
        private bool _init;
        private global::Assets.Core.Models.InventoryModels.InventoryStack.OverheatInventoryStack _stack;
        private double _rotorStartTime = 1.0;

        // PORTED_RVA: 0x4aabd18
        public void Init(global::Assets.Core.Models.InventoryModels.InventoryStack.OverheatInventoryStack stack)
        {
            if (_init)
            {
                return;
            }

            _stack = stack;
            _init = true;
            _rotorStartTime = _stack.OverheatDescription.RotorStartTime;
            _rotationSpeedIncrease = (float)(1.0 / _rotorStartTime);
            _stack.RotationChanged += RotationChanged;
        }

        // PORTED_RVA: 0x4aac944
        private void RotationChanged(double newRotation)
        {
            _speed = (float)(newRotation / _rotorStartTime);
        }

        // PORTED_RVA: 0x4aac958
        private void Update()
        {
            if (_init)
            {
                Transform.Rotate(0f, 0f, _currentSpeed * SpinSpeedMax);
                _currentSpeed = global::UnityEngine.Mathf.MoveTowards(
                    _currentSpeed,
                    _speed,
                    global::UnityEngine.Time.deltaTime * (_rotationSpeedIncrease * global::UnityEngine.Application.targetFrameRate));
            }
        }

        // PORTED_RVA: 0x4aaca34
        public override void Dispose()
        {
            if (_init)
            {
                _init = false;
                _stack.RotationChanged -= RotationChanged;
            }
        }

        // PORTED_RVA: 0x4aacad4
        public RotorRotationFxController()
        {
        }
    }
}
