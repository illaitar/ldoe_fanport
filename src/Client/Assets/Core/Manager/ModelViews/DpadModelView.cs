// PORTED_CLASS: Assets.Core.Manager.ModelViews.DpadModelView
using UnityEngine;

namespace Assets.Core.Manager.ModelViews
{
    public class DpadModelView
    {
        private bool _isInverted;

        // PORTED_RVA: 0x583e174
        public Vector3 Direction { get; private set; }

        // PORTED_RVA: 0x583e18c
        public float Rotation { get; private set; }

        // PORTED_RVA: 0x583e19c
        public float Speed { get; private set; }

        // PORTED_RVA: 0x583e1ac
        public bool IsStopped { get; private set; }

        // PORTED_RVA: 0x583e1bc
        public void SetDpadDirection(Vector3 position)
        {
            Direction = _isInverted ? -position : position;
        }

        // PORTED_RVA: 0x583e1e8
        public void SetDpadAngle(float angle)
        {
            Rotation = _isInverted ? angle + 180f : angle;
        }

        // PORTED_RVA: 0x583e208
        public void SetDpadSpeed(float speed)
        {
            Speed = speed;
        }

        // PORTED_RVA: 0x583e210
        public void SetInversion(bool isInverted)
        {
            _isInverted = isInverted;
        }

        // PORTED_RVA: 0x583e218
        public void Stop()
        {
            IsStopped = true;
        }

        // PORTED_RVA: 0x583e224
        public void Reset()
        {
            Rotation = 0f;
            Speed = 0f;
            IsStopped = false;
            Direction = Vector3.zero;
        }

        // PORTED_RVA: 0x583e284
        public DpadModelView()
        {
        }
    }
}
