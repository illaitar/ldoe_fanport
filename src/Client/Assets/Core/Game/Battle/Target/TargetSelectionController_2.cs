// PORTED_CLASS: Assets.Core.Game.Battle.Target.TargetSelectionController`2
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Target
{
    public abstract class TargetSelectionController<TTarget, TDetector> : global::UnityEngine.MonoBehaviour where TTarget : global::Assets.Core.Game.Battle.Target.ISimpleTargetController<TTarget> where TDetector : global::Assets.Core.Game.Battle.Target.ITargetDetector<TTarget>
    {
        [global::UnityEngine.SerializeField]
        protected TDetector _detector;
        protected global::Assets.Core.Game.Battle.Target.SimpleTargetSelector<TTarget> _selector;
        private bool _suspended;

        // PORTED_RVA: 0x7bafd14
        // PORTED_RVA: 0x7bafdb0
        public event global::System.Action TargetChanged;

        // PORTED_RVA: 0x7bafe4c
        // PORTED_RVA: 0x7bafee8
        public event global::System.Action Disabled;

        // PORTED_RVA: 0x7baff84
        // PORTED_RVA: 0x7baff8c
        public TTarget Target { get; private set; }

        protected abstract global::Assets.Core.Game.Battle.Target.ISelectionRankCalculator<TTarget> Calculator { get; }

        // PORTED_RVA: 0x7baff94
        private void Awake()
        {
            _selector = new global::Assets.Core.Game.Battle.Target.SimpleTargetSelector<TTarget>(_detector, Calculator);
            _selector.TargetChanged += OnTargetChanged;
            AwakeInternal();
        }

        // PORTED_RVA: 0x7bb009c
        protected virtual void AwakeInternal()
        {
        }

        // PORTED_RVA: 0x7bb00a0
        protected virtual void OnTargetChanged(TTarget controller)
        {
            Target = _selector.Target;
            if (TargetChanged != null)
            {
                TargetChanged();
            }
        }

        // PORTED_RVA: 0x7bb00e8
        public virtual void Suspend()
        {
            _suspended = true;
            _detector.Suspend();
            _selector.SetEnabled(false);
        }

        // PORTED_RVA: 0x7bb01b0
        public virtual void Resume()
        {
            _suspended = false;
            _detector.Resume();
            _selector.SetEnabled(true);
        }

        // PORTED_RVA: 0x7bb0274
        private void Update()
        {
            if (!_suspended)
            {
                _selector.Update();
            }
            UpdateInternal();
        }

        // PORTED_RVA: 0x7bb02b4
        protected virtual void UpdateInternal()
        {
        }

        // PORTED_RVA: 0x7bb02b8
        private void OnEnable()
        {
            Resume();
            Enable();
        }

        // PORTED_RVA: 0x7bb02e0
        protected virtual void Enable()
        {
        }

        // PORTED_RVA: 0x7bb02e4
        private void OnDisable()
        {
            Disable();
            Suspend();
            if (Disabled != null)
            {
                Disabled();
            }
        }

        // PORTED_RVA: 0x7bb032c
        protected virtual void Disable()
        {
        }

        // PORTED_RVA: 0x7bb0330
        private void OnDestroy()
        {
            TargetChanged = null;
            Disabled = null;
            _selector.Dispose();
            Dispose();
        }

        // PORTED_RVA: 0x7bb0394
        protected virtual void Dispose()
        {
        }

        // PORTED_RVA: 0x7bb0398
        protected TargetSelectionController()
        {
        }
    }
}
