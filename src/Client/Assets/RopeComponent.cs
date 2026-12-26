// PORTED_CLASS: Assets.RopeComponent
using UnityEngine;

namespace Assets
{
    [RequireComponent(typeof(LineRenderer))]
    public class RopeComponent : MonoBehaviour
    {
        public float Length = 5f;
        public Vector3 From;
        public Vector3 To;
        public Transform HookFrom;
        public Transform HookTo;
        public float SlowSpeedFactor = 1f;
        public float ShakeFactor = 0.5f;
        [SerializeField]
        private int _dotsAmount = 15;
        [SerializeField]
        private float _vibrationPowerTreshold = 3f;
        private LineRenderer _lineRenderer;
        private Vector3 _fadingFrom;
        private Vector3 _fadingTo;
        private Vector3[] _points;
        private float _shakeFactor;
        private Vector3 _shakeDirection;

        // PORTED_RVA: 0x53c8d2c
        private void Awake()
        {
            _lineRenderer = GetComponent<LineRenderer>();
            _points = new Vector3[_dotsAmount];
            _lineRenderer.positionCount = _dotsAmount;
        }

        // PORTED_RVA: 0x53c8dd8
        private void Start()
        {
        }

        // PORTED_RVA: 0x53c8ddc
        public void ResetRope()
        {
            if (HookFrom != null)
            {
                From = HookFrom.position;
            }
            if (HookTo != null)
            {
                To = HookTo.position;
            }

            _fadingFrom = From;
            _fadingTo = To;
            Recalculate();
        }

        // PORTED_RVA: 0x53c9468
        private void Update()
        {
            if (HookFrom != null)
            {
                From = HookFrom.position;
            }
            if (HookTo != null)
            {
                To = HookTo.position;
            }

            Recalculate();
        }

        // PORTED_RVA: 0x53c8ec4
        private void Recalculate()
        {
            _shakeDirection = Vector3.Lerp(_shakeDirection, (From - _fadingFrom) + (To - _fadingTo), Time.deltaTime);
            float movementMagnitude = Vector3.Distance(From, _fadingFrom) + Vector3.Distance(To, _fadingTo);
            _shakeFactor = Mathf.Lerp(_shakeFactor, movementMagnitude * ShakeFactor, Time.deltaTime * SlowSpeedFactor);
            Vector3 normalizedShakeDir = _shakeDirection.normalized;

            float dist = Vector3.Distance(From, To);
            float sag = 0f;
            if (dist < Length)
            {
                sag = Mathf.Sqrt(Length * Length - dist * dist) * 0.5f;
            }

            float vibration = 0f;
            if (dist > Length + 0.3f)
            {
                float stretch = (dist - (Length + 0.3f)) * 2f;
                if (stretch > _vibrationPowerTreshold)
                {
                    stretch = _vibrationPowerTreshold;
                }
                float amplitude = Mathf.Min(stretch, 1f);
                vibration = amplitude * Mathf.Sin(Time.realtimeSinceStartup * 50f * stretch) * 0.125f;
            }

            float sinWave = Mathf.Sin(Time.realtimeSinceStartup * 2f * Mathf.PI) * _shakeFactor;
            float cosWave = Mathf.Cos(Time.realtimeSinceStartup * 2f * Mathf.PI) * _shakeFactor;

            float halfDots = (_dotsAmount - 1) / 2f;
            for (int i = 0; i < _dotsAmount; i++)
            {
                float t = (float)i / (_dotsAmount - 1);
                Vector3 basePos = Vector3.Lerp(From, To, t);
                float normalizedIndex = (i - halfDots) / halfDots;
                float curveFactor = (sag + vibration) * (1f - normalizedIndex * normalizedIndex);
                _points[i] = basePos - Vector3.up * curveFactor + Vector3.up * cosWave * curveFactor + normalizedShakeDir * sinWave * curveFactor;
            }

            _lineRenderer.SetPositions(_points);
            _fadingFrom = Vector3.Lerp(_fadingFrom, From, Time.deltaTime * 3f);
            _fadingTo = Vector3.Lerp(_fadingTo, To, Time.deltaTime * 3f);
        }

        // PORTED_RVA: 0x53c9530
        public RopeComponent()
        {
        }
    }
}
