// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.DangerLevelBar.DangerLevelBarSpringAnimator
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Gui.MainUI.DangerLevelBar
{
    public class DangerLevelBarSpringAnimator : global::UnityEngine.MonoBehaviour
    {
        [global::UnityEngine.SpaceAttribute]
        public float MinimumNoiseLevelAngle;
        public float MaximumNoiseLevelAngle;
        [global::UnityEngine.RangeAttribute(0f, 1f)]
        public float Damping;
        public float ElasticCoeffitient;
        [global::UnityEngine.SpaceAttribute]
        public global::UnityEngine.RectTransform Arrow;
        private float _targetNoiseLevel;
        private float _currentNoiseLevel;
        private float _currentSpeed;
        private bool _init;

        // PORTED_RVA: 0x4cf1760
        public void Init(float currentNoiseLevel)
        {
            _targetNoiseLevel = currentNoiseLevel;
            _currentNoiseLevel = currentNoiseLevel;
            UpdateArrow();
            _init = true;
        }

        // PORTED_RVA: 0x4cf1c34
        private void Update()
        {
            if (!_init)
            {
                return;
            }

            CalculateSpring();
            UpdateArrow();
        }

        // PORTED_RVA: 0x4cf1c6c
        private void CalculateSpring()
        {
            _currentSpeed += (_targetNoiseLevel - _currentNoiseLevel) * ElasticCoeffitient;
            _currentSpeed -= _currentSpeed * Damping;
            _currentNoiseLevel += _currentSpeed;
        }

        // PORTED_RVA: 0x4cf1b78
        private void UpdateArrow()
        {
            float angle = global::UnityEngine.Mathf.LerpAngle(MinimumNoiseLevelAngle, MaximumNoiseLevelAngle, _currentNoiseLevel);
            Arrow.localRotation = global::UnityEngine.Quaternion.Euler(0f, 0f, angle);
        }

        // PORTED_RVA: 0x4cf1c98
        public void SetAmount(float amount)
        {
            _targetNoiseLevel = amount;
        }

        // PORTED_RVA: 0x4cf1b68
        public void Dispose()
        {
            _init = false;
        }

        // PORTED_RVA: 0x4cf1ca0
        public DangerLevelBarSpringAnimator()
        {
            MinimumNoiseLevelAngle = 40f;
            MaximumNoiseLevelAngle = -40f;
            Damping = 0.8f;
            ElasticCoeffitient = 2f;
        }
    }
}
