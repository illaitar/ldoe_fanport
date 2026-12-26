// PORTED_CLASS: Assets.Core.Any.Tween.CubicSplineAnimation
using UnityEngine;

namespace Assets.Core.Any.Tween
{
    public class CubicSplineAnimation : SplineAnimation, IInvertedTweenAnimation
    {
        public Vector3 Point2;
        private Vector3 _point2;

        // PORTED_RVA: 0x5335914
        [ContextMenu("Play")]
        public override void Play(bool immediately = false, MonoBehaviour hostGameObject = null)
        {
            _point2 = Point2;
            base.Play(immediately, hostGameObject);
        }

        // PORTED_RVA: 0x533599c
        protected override void OnProcessUpdate()
        {
            Vector3 pos = CubicSplineDraw3D(_from, _point, _point2, _to, EvaluateCurrentProgress());
            if (InLocal)
            {
                _transform.localPosition = pos;
            }
            else
            {
                _transform.position = pos;
            }
        }

        // PORTED_RVA: 0x5335b08
        protected override void PinPongReset()
        {
            Vector3 temp = _point;
            _point = _point2;
            _point2 = temp;
            base.PinPongReset();
        }

        // PORTED_RVA: 0x5335b84
        public CubicSplineAnimation()
        {
        }
    }
}
