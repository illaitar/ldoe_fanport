// PORTED_CLASS: Assets.Core.Game.Battle.Target.TargetDetector`1
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Target
{
    public abstract class TargetDetector<TTarget> : global::UnityEngine.MonoBehaviour, global::Assets.Core.Game.Battle.Target.ITargetDetector<TTarget> where TTarget : class, global::Assets.Core.Game.Battle.Target.ISimpleTargetController<TTarget>
    {
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.Collider _collider;
        private readonly global::System.Collections.Generic.HashSet<TTarget> _targets =
            new global::System.Collections.Generic.HashSet<TTarget>();

        // PORTED_RVA: 0x7baf358
        // PORTED_RVA: 0x7baf3f4
        public event global::System.Action ListChanged;

        // PORTED_RVA: 0x7baf490
        // PORTED_RVA: 0x7baf52c
        public event global::System.Action ForceChange;

        // PORTED_RVA: 0x7baf5c8
        public global::UnityEngine.Transform Self
        {
            get => transform;
        }

        // PORTED_RVA: 0x7baf5dc
        public global::System.Collections.Generic.HashSet<TTarget> Targets
        {
            get => _targets;
        }

        // PORTED_RVA: 0x7baf5e4
        private void Awake()
        {
            if (_collider == null)
            {
                throw new global::System.NullReferenceException("Set Collider to TargetDetector");
            }
            OnAwake();
        }

        // PORTED_RVA: 0x7baf6a0
        protected virtual void OnAwake()
        {
        }

        // PORTED_RVA: 0x7baf6a4
        public void OnTriggerEnter(global::UnityEngine.Collider target)
        {
            if (TryGetComponent(target, out TTarget item) && _targets.Add(item))
            {
                item.Destroyed += OnTargetDestroyed;
                if (ListChanged != null)
                {
                    ListChanged();
                }
            }
        }

        // PORTED_RVA: 0x7baf7e0
        public void OnTriggerExit(global::UnityEngine.Collider target)
        {
            if (TryGetComponent(target, out TTarget item))
            {
                Remove(item);
            }
        }

        // PORTED_RVA: 0x7baf830
        protected virtual void OnRemove(TTarget target)
        {
        }

        // PORTED_RVA: 0x7baf834
        protected virtual bool TryGetComponent(global::UnityEngine.Collider source, out TTarget target)
        {
            return source.TryGetComponent<TTarget>(out target);
        }

        // PORTED_RVA: 0x7baf85c
        private void OnTargetDestroyed(TTarget target)
        {
            Remove(target);
            if (ForceChange != null)
            {
                ForceChange();
            }
        }

        // PORTED_RVA: 0x7baf898
        private void Remove(TTarget target)
        {
            target.Destroyed -= OnTargetDestroyed;
            _targets.Remove(target);
            OnRemove(target);
            if (ListChanged != null)
            {
                ListChanged();
            }
        }

        // PORTED_RVA: 0x7baf9e8
        public void Resume()
        {
            _collider.enabled = true;
        }

        // PORTED_RVA: 0x7bafa04
        public void Suspend()
        {
            _collider.enabled = false;
            ClearInternal();
        }

        // PORTED_RVA: 0x7bafa48
        private void ClearInternal()
        {
            foreach (TTarget target in _targets)
            {
                target.Destroyed -= OnTargetDestroyed;
                OnRemove(target);
            }
            _targets.Clear();
            OnClear();
            if (ListChanged != null)
            {
                ListChanged();
            }
        }

        // PORTED_RVA: 0x7bafc78
        protected virtual void OnClear()
        {
        }

        // PORTED_RVA: 0x7bafc7c
        private void OnDisable()
        {
            ClearInternal();
        }

        // PORTED_RVA: 0x7bafc8c
        protected virtual void Dispose()
        {
        }

        // PORTED_RVA: 0x7bafc90
        private void OnDestroy()
        {
            Dispose();
        }

        // PORTED_RVA: 0x7bafca0
        protected TargetDetector()
        {
        }
    }
}
