// PORTED_CLASS: Assets.Core.Any.Tween.LineAnimation
using UnityEngine;

namespace Assets.Core.Any.Tween
{
    public class LineAnimation : TweenVector3Animation
    {
        // PORTED_RVA: 0x5335d4c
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

        // PORTED_RVA: 0x5335d94
        protected override void OnProcessUpdate()
        {
            Vector3 pos = Evaluate();
            if (InLocal)
            {
                _transform.localPosition = pos;
            }
            else
            {
                _transform.position = pos;
            }
        }

        // PORTED_RVA: 0x5335e30
        protected override void Reset()
        {
            base.Reset();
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

        // PORTED_RVA: 0x5335f24
        public Vector3 GetCurrentPosition()
        {
            return InLocal ? _transform.localPosition : _transform.position;
        }

        // PORTED_RVA: 0x5335f58
        public LineAnimation()
        {
        }
    }
}
