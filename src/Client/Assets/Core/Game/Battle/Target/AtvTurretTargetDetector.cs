// PORTED_CLASS: Assets.Core.Game.Battle.Target.AtvTurretTargetDetector
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Target
{
    public class AtvTurretTargetDetector : global::Assets.Core.Game.Battle.Target.TargetDetector<global::Assets.Core.Game.Battle.Target.AtvTurretWrappedTarget>
    {
        private readonly global::System.Collections.Generic.Dictionary<string, global::Assets.Core.Game.Battle.Target.AtvTurretWrappedTarget> _wrappedTargets =
            new global::System.Collections.Generic.Dictionary<string, global::Assets.Core.Game.Battle.Target.AtvTurretWrappedTarget>();
        private readonly global::System.Collections.Generic.HashSet<string> _filter =
            new global::System.Collections.Generic.HashSet<string>();
        private global::UnityEngine.Pool.ObjectPool<global::Assets.Core.Game.Battle.Target.AtvTurretWrappedTarget> _pool;

        // PORTED_RVA: 0x4a7205c
        protected override void OnAwake()
        {
            base.OnAwake();
            _pool = new global::UnityEngine.Pool.ObjectPool<global::Assets.Core.Game.Battle.Target.AtvTurretWrappedTarget>(
                () => new global::Assets.Core.Game.Battle.Target.AtvTurretWrappedTarget(),
                null,
                e => e.Release(),
                e => e.Release(),
                false,
                10,
                50);
        }

        // PORTED_RVA: 0x4a722f0
        public void AddFilter(string avatarId)
        {
            _filter.Add(avatarId);
        }

        // PORTED_RVA: 0x4a72348
        public void ResetFilter()
        {
            _filter.Clear();
        }

        // PORTED_RVA: 0x4a72398
        protected override bool TryGetComponent(global::UnityEngine.Collider source, out global::Assets.Core.Game.Battle.Target.AtvTurretWrappedTarget target)
        {
            target = null;
            if (!source.TryGetComponent<global::Assets.Core.Game.Battle.Target.IEnemyTargetController>(out global::Assets.Core.Game.Battle.Target.IEnemyTargetController enemyTarget) || Filter(enemyTarget))
            {
                return false;
            }

            string uid = enemyTarget.LocationObject.UId;
            if (_wrappedTargets.TryGetValue(uid, out target))
            {
                return true;
            }

            target = _pool.Get();
            target.SetContext(enemyTarget);
            _wrappedTargets.Add(uid, target);
            return true;
        }

        // PORTED_RVA: 0x4a725dc
        private bool Filter(global::Assets.Core.Game.Battle.Target.IEnemyTargetController target)
        {
            if (!(target.LocationObject is global::Assets.Core.Models.Characters.CharacterModel characterModel))
            {
                return true;
            }
            return _filter.Contains(characterModel.AvatarDescription.Id);
        }

        // PORTED_RVA: 0x4a726e4
        protected override void OnRemove(global::Assets.Core.Game.Battle.Target.AtvTurretWrappedTarget target)
        {
            base.OnRemove(target);
            _wrappedTargets.Remove(target.Context.LocationObject.UId);
            _pool.Release(target);
        }

        // PORTED_RVA: 0x4a7288c
        protected override void OnClear()
        {
            base.OnClear();
            _wrappedTargets.Clear();
        }

        // PORTED_RVA: 0x4a728fc
        protected override void Dispose()
        {
            base.Dispose();
            _filter.Clear();
            _pool.Dispose();
        }

        // PORTED_RVA: 0x4a72990
        public AtvTurretTargetDetector()
        {
        }
    }
}
