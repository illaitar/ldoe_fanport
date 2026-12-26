// PORTED_CLASS: Assets.Core.Any.Tween.RotateAnimation
using UnityEngine;

namespace Assets.Core.Any.Tween
{
    public class RotateAnimation : TweenVector3Animation
    {
        // PORTED_RVA: 0x5336604
        protected override void OnProcessImmediately()
        {
            Quaternion rot = Quaternion.Euler(_to);
            if (InLocal)
            {
                _transform.localRotation = rot;
            }
            else
            {
                _transform.rotation = rot;
            }
        }

        // PORTED_RVA: 0x5336698
        protected override void OnProcessUpdate()
        {
            Quaternion rot = Quaternion.Euler(Evaluate());
            if (InLocal)
            {
                _transform.localRotation = rot;
            }
            else
            {
                _transform.rotation = rot;
            }
        }

        // PORTED_RVA: 0x5336730
        protected override void Reset()
        {
            base.Reset();
            if (_transform != null)
            {
                Quaternion rot = Quaternion.Euler(From);
                if (InLocal)
                {
                    _transform.localRotation = rot;
                }
                else
                {
                    _transform.rotation = rot;
                }
            }
        }

        // PORTED_RVA: 0x5336840
        public RotateAnimation()
        {
        }
    }
}
