// PORTED_CLASS: Assets.Core.Any.Tween.TweenVector3Animation
using UnityEngine;

namespace Assets.Core.Any.Tween
{
    public abstract class TweenVector3Animation : TweenAnimation, IInvertedTweenAnimation
    {
        public Vector3 From;
        public Vector3 To;
        protected Vector3 _from;
        protected Vector3 _to;
        protected Transform _transform;

        // PORTED_RVA: 0x53389a0
        [ContextMenu("Play")]
        public override void Play(bool immediately = false, MonoBehaviour hostGameObject = null)
        {
            _transform = transform;
            _from = From;
            _to = To;
            base.Play(immediately, hostGameObject);
        }

        // PORTED_RVA: 0x5338a04
        public void UpdateFromToValues(Vector3 from, Vector3 to)
        {
            From = from;
            To = to;
            _from = from;
            _to = to;
        }

        // PORTED_RVA: 0x5338a20
        public void PlayInvert(bool immediately = false, MonoBehaviour hostGameObject = null)
        {
            _transform = transform;
            _from = To;
            _to = From;
            base.Play(immediately, hostGameObject);
        }

        // PORTED_RVA: 0x5335de0
        protected Vector3 Evaluate()
        {
            return _from + (_to - _from) * EvaluateCurrentProgress();
        }

        // PORTED_RVA: 0x5338a84
        protected override void PinPongReset()
        {
            Vector3 temp = _from;
            _from = _to;
            _to = temp;
        }

        // PORTED_RVA: 0x5335f00
        protected override void Reset()
        {
            _from = From;
            _to = To;
        }

        // PORTED_RVA: 0x5335f5c
        protected TweenVector3Animation()
        {
        }
    }
}
