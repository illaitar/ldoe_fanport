// PORTED_CLASS: Assets.Core.Game.Battle.Target.TargetControllerToSimpleTargetControllerAdapter`1
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Target
{
    public abstract class TargetControllerToSimpleTargetControllerAdapter<TTarget> : global::Assets.Core.Game.Battle.Target.ISimpleTargetController<TTarget>, global::Assets.Core.Game.Battle.Target.ISimpleTargetController where TTarget : global::Assets.Core.Game.Battle.Target.ISimpleTargetController<TTarget>
    {
        private global::Assets.Core.Game.Battle.Target.ITargetController _context;

        // PORTED_RVA: 0x7bae2a8
        // PORTED_RVA: 0x7bae358
        public event global::System.Action<TTarget> Destroyed;

        // PORTED_RVA: 0x7bae408
        public global::Assets.Core.Game.Battle.Target.ITargetController Context
        {
            get => _context;
        }

        public abstract TTarget WrappedContext { get; }

        // PORTED_RVA: 0x7bae410
        public global::UnityEngine.Transform Transform
        {
            get => _context.Transform;
        }

        // PORTED_RVA: 0x7bae4b4
        public global::UnityEngine.Collider Collider
        {
            get => _context.Collider;
        }

        // PORTED_RVA: 0x7bae558
        public bool CanCatch
        {
            get => _context.CheckUse();
        }

        // PORTED_RVA: 0x7bae600
        public float Radius
        {
            get => _context.Radius;
        }

        // PORTED_RVA: 0x7bae6a4
        public int Hash
        {
            get => GetHashCode();
        }

        // PORTED_RVA: 0x7bae6bc
        public void SetContext(global::Assets.Core.Game.Battle.Target.ITargetController context)
        {
            Release();
            _context = context;
            _context.OnDestroyObject += OnContextDestroyed;
        }

        // PORTED_RVA: 0x7bae7d0
        private void OnContextDestroyed(global::Assets.Core.Game.Battle.Target.ITargetController controller)
        {
            if (Destroyed != null)
            {
                Destroyed(WrappedContext);
            }
        }

        // PORTED_RVA: 0x7bae808
        public void Release()
        {
            if (_context != null)
            {
                _context.OnDestroyObject -= OnContextDestroyed;
            }
            if (Destroyed != null)
            {
                Destroyed(WrappedContext);
            }
            Destroyed = null;
        }

        // PORTED_RVA: 0x7bae934
        public override int GetHashCode()
        {
            return _context.LocationObject.UId.GetHashCode();
        }

        // PORTED_RVA: 0x7baea58
        public override bool Equals(object obj)
        {
            return this == obj;
        }

        // PORTED_RVA: 0x7baea64
        protected TargetControllerToSimpleTargetControllerAdapter()
        {
        }
    }
}
