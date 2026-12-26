// PORTED_CLASS: Assets.Core.Game.Battle.Builder.BuilderRotationController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Builder
{
    public class BuilderRotationController : global::UnityEngine.MonoBehaviour
    {
        public global::UnityEngine.Transform Transform;
        private float _nextAngle;
        private float _currentAngle;
        private float _rotationSpeed;
        private global::UnityEngine.Coroutine _rotate;
        // PORTED_RVA: 0x4c18bb4
        public event global::System.Action<float> OnSetRotation;
        // PORTED_RVA: 0x4c18d14
        public event global::System.Action OnRotateComplete;

        // PORTED_RVA: 0x4c18bac
        public float CurrentAngle => _currentAngle;

        // PORTED_RVA: 0x4c18e4c
        public float NextAngle => _nextAngle;

        // PORTED_RVA: 0x4c18e54
        public virtual void SetRotation(float angle, bool instant = false, float speed = 5f)
        {
            _nextAngle = angle;
            if (instant)
            {
                _currentAngle = angle;
                Transform.rotation = global::UnityEngine.Quaternion.Euler(0f, angle, 0f);
            }
            else
            {
                _rotationSpeed = speed;
                if (_rotate != null)
                {
                    StopCoroutine(_rotate);
                }

                _rotate = StartCoroutine(Rotate());
            }

            CallOnRotate(angle);
        }

        // PORTED_RVA: 0x4c18f98
        private void CallOnRotate(float angle)
        {
            OnSetRotation?.Invoke(angle);
        }

        // PORTED_RVA: 0x4c18f2c
        private global::System.Collections.IEnumerator Rotate()
        {
            while (true)
            {
                _currentAngle = global::UnityEngine.Mathf.MoveTowardsAngle(_currentAngle, _nextAngle, _rotationSpeed * global::UnityEngine.Time.deltaTime * 60f);
                Transform.rotation = global::UnityEngine.Quaternion.Euler(0f, _currentAngle, 0f);
                if (global::UnityEngine.Mathf.Approximately(_currentAngle, _nextAngle))
                {
                    OnRotateComplete?.Invoke();
                    yield break;
                }

                yield return null;
            }
        }

        // PORTED_RVA: 0x4c18fdc
        public BuilderRotationController()
        {
        }
    }
}
