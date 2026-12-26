// PORTED_CLASS: Assets.Core.Any.AttachedToTransformArrowFx
using Assets.Core.GameCache;
using Assets.Core.Manager;
using UnityEngine;

namespace Assets.Core.Any
{
    internal class AttachedToTransformArrowFx : SinglePoolItemController
    {
        public FollowObject Follower;
        private Transform _target;
        private float _timeLeft;
        private GameManager _manager;
        private bool _hasTarget;

        // PORTED_RVA: 0x5316c7c
        private void Update()
        {
            if (IsInited)
            {
                if ((_target == null && _hasTarget) || _timeLeft <= 0f)
                {
                    StopFollow();
                }

                _timeLeft -= Time.deltaTime;
            }
        }

        // PORTED_RVA: 0x5316d24
        public void StopFollow()
        {
            Follower.ResetFollow();
            CachedTransform.position = new Vector3(0f, -100000f, 0f);
            _manager.CacheManager.Release(this);
        }

        // PORTED_RVA: 0x5316e30
        public void Init(GameManager manager, Transform target, Vector3 offset, Quaternion originRotation, float effectTime)
        {
            ManagerInit(manager);
            _target = target;
            _hasTarget = target != null;
            if (_hasTarget)
            {
                Follower.Offset = offset;
                Follower.SetRotationOffset(Quaternion.Inverse(target.rotation) * originRotation);
                Follower.Target = target;
            }
            else
            {
                CachedTransform.position = offset;
                CachedTransform.rotation = originRotation;
            }

            _manager = manager;
            _timeLeft = effectTime;
        }

        // PORTED_RVA: 0x5317060
        public override void Dispose()
        {
            base.Dispose();
            Follower.ResetFollow();
        }

        // PORTED_RVA: 0x5317088
        public AttachedToTransformArrowFx()
        {
        }
    }
}
