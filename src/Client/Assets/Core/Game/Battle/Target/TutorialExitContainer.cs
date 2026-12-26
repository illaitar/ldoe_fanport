// PORTED_CLASS: Assets.Core.Game.Battle.Target.TutorialExitContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Extensions;

namespace Assets.Core.Game.Battle.Target
{
    public class TutorialExitContainer : global::Assets.Core.Game.Battle.Target.TargetContainer
    {
        public float Distance;
        public global::UnityEngine.Transform ArrowTransform;
        private global::UnityEngine.Vector2 _size;
        private float _currentAngle;
        private float _targetAngle;
        private global::Assets.Core.Game.Battle.Target.IAngleRotator _currentAngleRotator;

        // PORTED_RVA: 0x4a754d8
        public void SetAngleRotator(global::Assets.Core.Game.Battle.Target.IAngleRotator angleRotator)
        {
            _currentAngleRotator = angleRotator;
        }

        // PORTED_RVA: 0x4a754e0
        public void ChangeAngle()
        {
            if (_currentAngleRotator != null)
            {
                _targetAngle = _currentAngleRotator.UpdateAngle(Transform.position);
            }
            _currentAngle = _targetAngle;
            ArrowTransform.localRotation = global::UnityEngine.Quaternion.Euler(0f, _currentAngle, 0f);
        }

        // PORTED_RVA: 0x4a7560c
        private void Update()
        {
            if (_currentAngleRotator != null)
            {
                _targetAngle = _currentAngleRotator.UpdateAngle(Transform.position);
                float distance = _currentAngleRotator.GetDistance(Transform.position);
                ArrowTransform.gameObject.SetSafeActive(distance > Distance);
            }
            if (global::UnityEngine.Mathf.Abs(_currentAngle - _targetAngle) > 0.001f)
            {
                _currentAngle = global::UnityEngine.Mathf.MoveTowardsAngle(_currentAngle, _targetAngle, global::UnityEngine.Time.deltaTime * 100f);
                ArrowTransform.localRotation = global::UnityEngine.Quaternion.Euler(0f, _currentAngle, 0f);
            }
        }

        // PORTED_RVA: 0x4a758b4
        public TutorialExitContainer()
        {
        }
    }
}
