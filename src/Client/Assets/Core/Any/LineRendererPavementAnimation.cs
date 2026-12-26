// PORTED_CLASS: Assets.Core.Any.LineRendererPavementAnimation
using System;
using System.Collections;
using UnityEngine;

namespace Assets.Core.Any
{
    public class LineRendererPavementAnimation : MonoBehaviour
    {
        [SerializeField]
        private LineRenderer _lineRenderer;
        [SerializeField]
        private AnimationCurve _paveAnimationCurve;
        [SerializeField]
        private float _paveDuration;
        private readonly YieldInstruction _waiter = new WaitForEndOfFrame();
        private Coroutine _coroutine;
        private Action _rollback;

        // PORTED_RVA: 0x5322b58
        public void AnimatePavement()
        {
            Stop();
            _coroutine = StartCoroutine(Animate());
        }

        // PORTED_RVA: 0x5322bfc
        private IEnumerator Animate()
        {
            int positionCount = _lineRenderer.positionCount;
            Vector3[] positions = new Vector3[positionCount];
            _lineRenderer.GetPositions(positions);
            _rollback = () =>
            {
                _lineRenderer.positionCount = positionCount;
                _lineRenderer.SetPositions(positions);
            };

            float elapsed = 0f;
            int lastCount = 0;
            while (elapsed <= _paveDuration)
            {
                float evaluated = System.Math.Min(_paveAnimationCurve.Evaluate(elapsed / _paveDuration), 1f);
                int count = System.Math.Max((int)(evaluated * positionCount), 2);
                _lineRenderer.positionCount = count;
                for (int i = lastCount; i < count; i++)
                {
                    _lineRenderer.SetPosition(i, positions[i]);
                }

                lastCount = count;
                yield return _waiter;
                elapsed += Time.deltaTime;
            }

            _lineRenderer.positionCount = positionCount;
            _lineRenderer.SetPositions(positions);
            _rollback = null;
            _coroutine = null;
        }

        // PORTED_RVA: 0x5322b90
        public void Stop()
        {
            if (_coroutine == null)
            {
                return;
            }

            StopCoroutine(_coroutine);
            _rollback?.Invoke();
            _coroutine = null;
            _rollback = null;
        }

        // PORTED_RVA: 0x5322c90
        public LineRendererPavementAnimation()
        {
        }
    }
}
