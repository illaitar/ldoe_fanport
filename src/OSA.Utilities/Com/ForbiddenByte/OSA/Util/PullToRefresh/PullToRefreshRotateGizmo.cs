// PORTED_CLASS: Com.ForbiddenByte.OSA.Util.PullToRefresh.PullToRefreshRotateGizmo
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Com.ForbiddenByte.OSA.Util.PullToRefresh
{
    public class PullToRefreshRotateGizmo : global::Com.ForbiddenByte.OSA.Util.PullToRefresh.PullToRefreshGizmo
    {
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.RectTransform _PullFromStartInitial;
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.RectTransform _PullFromStartTarget;
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.RectTransform _PullFromEndInitial;
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.RectTransform _PullFromEndTarget;
        [global::UnityEngine.SerializeField]
        [global::UnityEngine.RangeAttribute(0f, 1f)]
        private float _ExcessPullRotationDamping = 0.95f;
        [global::UnityEngine.SerializeField]
        private float _AutoRotationDegreesPerSec = 200f;
        [global::UnityEngine.TooltipAttribute("Will also interpolate its own scale between the Initial's and Target's scale")]
        [global::UnityEngine.SerializeField]
        private bool _ScaleWithTarget = true;
        [global::UnityEngine.TooltipAttribute("If true, it won't be affected by Time.timeScale")]
        [global::UnityEngine.SerializeField]
        private bool _UseUnscaledTime = true;
        private bool _WaitingForManualHide;
        private global::UnityEngine.Vector3 _InitialLocalRotation;
        private global::UnityEngine.Vector3 _InitialLocalScale;
        private global::UnityEngine.Transform _TR;

        public override bool IsShown
        {
            // PORTED_RVA: 0x9040028
            get => base.IsShown;
            // PORTED_RVA: 0x9040030
            set
            {
                base.IsShown = value;
                transform.localRotation = global::UnityEngine.Quaternion.Euler(_InitialLocalRotation);
                if (!value)
                    _WaitingForManualHide = false;
            }
        }

        // PORTED_RVA: 0x90400bc
        public override void Awake()
        {
            _TR = transform;
            _InitialLocalRotation = _TR.localRotation.eulerAngles;
            _InitialLocalScale = _TR.localScale;
        }

        // PORTED_RVA: 0x9040160
        private void Update()
        {
            if (!_WaitingForManualHide)
                return;

            float dt = _UseUnscaledTime ? global::UnityEngine.Time.unscaledDeltaTime : global::UnityEngine.Time.deltaTime;
            SetLocalZRotation((_TR.localEulerAngles.z - dt * _AutoRotationDegreesPerSec) % 360f);
        }

        // PORTED_RVA: 0x904028c
        public override void OnPull(double power)
        {
            int sign = global::System.Math.Sign(power);
            float absPower = (float)global::System.Math.Abs(power);
            float power01 = global::UnityEngine.Mathf.Min(1f, absPower);
            float excess = global::UnityEngine.Mathf.Max(0f, absPower - 1f);

            SetLocalZRotation((_InitialLocalRotation.z - (power01 + excess * (1f - _ExcessPullRotationDamping)) * 360f) % 360f);

            global::UnityEngine.RectTransform initial;
            global::UnityEngine.RectTransform target;
            if (sign < 0 && _PullFromEndInitial && _PullFromEndTarget)
            {
                initial = _PullFromEndInitial;
                target = _PullFromEndTarget;
            }
            else
            {
                initial = _PullFromStartInitial;
                target = _PullFromStartTarget;
            }

            float t = 2f - 2f / (power01 + 1f);
            _TR.position = LerpUnclamped(initial.position, target.position, t);
            _TR.localScale = _ScaleWithTarget ? LerpUnclamped(initial.localScale, target.localScale, t) : _InitialLocalScale;
        }

        // PORTED_RVA: 0x9040570
        public override void OnRefreshCancelled()
        {
            base.OnRefreshCancelled();
            _WaitingForManualHide = false;
        }

        // PORTED_RVA: 0x9040594
        public override void OnRefreshed(bool autoHide)
        {
            base.OnRefreshed(autoHide);
            _WaitingForManualHide = !autoHide;
        }

        // PORTED_RVA: 0x9040540
        private global::UnityEngine.Vector3 LerpUnclamped(global::UnityEngine.Vector3 from, global::UnityEngine.Vector3 to, float t)
        {
            return (1f - t) * from + t * to;
        }

        // PORTED_RVA: 0x90401d8
        private void SetLocalZRotation(float zRotation)
        {
            var euler = _TR.localRotation.eulerAngles;
            euler.z = zRotation;
            _TR.localRotation = global::UnityEngine.Quaternion.Euler(euler);
        }

        // PORTED_RVA: 0x90405d4
        public PullToRefreshRotateGizmo()
        {
        }
    }
}
