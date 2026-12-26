// PORTED_CLASS: Assets.Core.Any.Tween.SplineAnimation
using UnityEngine;

namespace Assets.Core.Any.Tween
{
    public class SplineAnimation : TweenAnimation, IInvertedTweenAnimation
    {
        public Vector3 From;
        public Vector3 To;
        public Vector3 Point;
        protected Vector3 _from;
        protected Vector3 _point;
        protected Vector3 _to;
        protected Transform _transform;

        // PORTED_RVA: 0x5335928
        [ContextMenu("Play")]
        public override void Play(bool immediately = false, MonoBehaviour hostGameObject = null)
        {
            _transform = transform;
            _from = From;
            _point = Point;
            _to = To;
            base.Play(immediately, hostGameObject);
        }

        // PORTED_RVA: 0x53370ec
        public void PlayInvert(bool immediately = false, MonoBehaviour hostGameObject = null)
        {
            _transform = transform;
            _from = To;
            _point = Point;
            _to = From;
            base.Play(immediately, hostGameObject);
        }

        // PORTED_RVA: 0x5337160
        protected override void OnProcessImmediately()
        {
            if (InLocal)
            {
                _transform.localPosition = _to;
            }
            else
            {
                _transform.position = _to;
            }
        }

        // PORTED_RVA: 0x53371a8
        protected override void OnProcessUpdate()
        {
            Vector3 pos = SquareSplineDraw3D(_from, _point, _to, EvaluateCurrentProgress());
            if (InLocal)
            {
                _transform.localPosition = pos;
            }
            else
            {
                _transform.position = pos;
            }
        }

        // PORTED_RVA: 0x5335b58
        protected override void PinPongReset()
        {
            Vector3 temp = _from;
            _from = _to;
            _to = temp;
        }

        // PORTED_RVA: 0x53372cc
        protected override void Reset()
        {
            _from = From;
            _to = To;
            if (_transform != null)
            {
                if (InLocal)
                {
                    _transform.localPosition = From;
                }
                else
                {
                    _transform.position = From;
                }
            }
        }

        // PORTED_RVA: 0x533739c
        public void SetAsLine()
        {
            Point = LineMiddle(From, To);
        }

        // PORTED_RVA: 0x5335a6c
        public static Vector3 CubicSplineDraw3D(Vector3 start, Vector3 first, Vector3 second, Vector3 finish, float time)
        {
            float inv = 1f - time;
            return start * inv * inv * inv
                + first * inv * time * 3f * inv
                + second * inv * time * 3f * time
                + finish * time * time * time;
        }

        // PORTED_RVA: 0x5337268
        public static Vector3 SquareSplineDraw3D(Vector3 start, Vector3 first, Vector3 finish, float time)
        {
            float inv = 1f - time;
            return start * inv * inv
                + first * inv * time * 2f
                + finish * time * time;
        }

        // PORTED_RVA: 0x53373d0
        public static Vector3 LineMiddle(Vector3 start, Vector3 finish)
        {
            return (start + finish) / 2f;
        }

        // PORTED_RVA: 0x5335b88
        public SplineAnimation()
        {
        }
    }
}
