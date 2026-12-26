// PORTED_CLASS: LocalPackages.Producer.Tasks.ProducerMovementRetry
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using LocalPackages.Producer.Runtime;
using UnityEngine;

namespace LocalPackages.Producer.Tasks
{
    internal struct ProducerMovementRetry
    {
        private const float RetryDelay = 0.1f;
        private bool _armed;
        private float _nextAttemptTime;
        private Vector3 _origin;

        // PORTED_RVA: 0x47aaec4
        public bool TryStart(IProducerContext context, Vector3 position)
        {
            if (context == null || context.Clock == null)
            {
                return true;
            }

            float now = context.Clock.Now;
            if (_armed && now < _nextAttemptTime && !HasLeft(position))
            {
                return false;
            }

            _origin = position;
            _armed = true;
            _nextAttemptTime = now + RetryDelay;
            return true;
        }

        // PORTED_RVA: 0x47ab0ac
        public void Reset()
        {
            _armed = false;
        }

        // PORTED_RVA: 0x47ab070
        private bool HasLeft(Vector3 position)
        {
            return (position - _origin).sqrMagnitude > 0.0001f;
        }
    }
}
