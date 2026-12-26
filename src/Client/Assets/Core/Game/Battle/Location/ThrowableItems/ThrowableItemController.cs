// PORTED_CLASS: Assets.Core.Game.Battle.Location.ThrowableItems.ThrowableItemController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Location.ThrowableItems
{
    public class ThrowableItemController : global::Assets.Core.GameCache.SinglePoolItemController, global::Assets.Core.Game.Battle.Target.ILocationObjectTargetController
    {
        [global::UnityEngine.SerializeField]
        private global::Assets.Core.Game.Battle.Location.ThrowableItems.ThrowableItemContainer _container;
        [global::UnityEngine.SerializeField]
        private string _soundId;
        [global::UnityEngine.SerializeField]
        private string _prepareSoundId;
        private global::Assets.Core.Models.ThrowableItems.ThrowableItem _item;
        private global::Assets.Core.Manager.Audio.ISoundUnit _sound;

        // PORTED_RVA: 0x4ac3328
        public global::Assets.Core.Game.Battle.Location.ThrowableItems.ThrowableItemContainer Container => _container;

        // PORTED_RVA: 0x4ac3330
        public global::Assets.Core.Models.Users.LocationObject.ILocationObject LocationObject => _item;

        // PORTED_RVA: 0x4ac3338
        public void Init(global::Assets.Core.Manager.GameManager manager)
        {
            SetCollidersEnabled(true);
            if (_container.TrailRenderer != null)
            {
                _container.TrailRenderer.enabled = false;
                _container.TrailRenderer.Clear();
            }
            if (_container.ParticleSystems != null)
            {
                foreach (global::UnityEngine.ParticleSystem ps in _container.ParticleSystems)
                {
                    ps.Stop(true, global::UnityEngine.ParticleSystemStopBehavior.StopEmittingAndClear);
                }
            }
            ManagerInit(manager);
            if (!string.IsNullOrEmpty(_soundId))
            {
                _sound = Manager.SoundManager.PlaySound(_soundId, transform, true, 0f);
            }
            if (!string.IsNullOrEmpty(_prepareSoundId))
            {
                Manager.SoundManager.PlaySound(_prepareSoundId, true);
            }
        }

        // PORTED_RVA: 0x4ac35b0
        public void InitializePhysicalController(global::Assets.Core.Models.ThrowableItems.ThrowableItem item)
        {
            _item = item;
            _container.PhysicalCollisionController.Init(item);
            _container.PhysicalCollisionController.OnEnterCollision += OnEnter;
        }

        // PORTED_RVA: 0x4ac3670
        public void SetVelocity(global::UnityEngine.Vector3 velocity, bool useGravity = true)
        {
            PlayFlightEffects();
            _container.Rigidbody.isKinematic = false;
            _container.Rigidbody.useGravity = useGravity;
            _container.Rigidbody.linearVelocity = velocity;
        }

        // PORTED_RVA: 0x4ac3708
        public void PlayFlightEffects()
        {
            if (_container.TrailRenderer != null)
            {
                _container.TrailRenderer.enabled = true;
            }
            if (_container.ParticleSystems != null)
            {
                foreach (global::UnityEngine.ParticleSystem ps in _container.ParticleSystems)
                {
                    ps.Clear(true);
                    ps.Play(true);
                }
            }
        }

        // PORTED_RVA: 0x4ac3504
        public void SetCollidersEnabled(bool enabled)
        {
            foreach (global::UnityEngine.Collider collider in GetComponentsInChildren<global::UnityEngine.Collider>(true))
            {
                collider.enabled = enabled;
            }
        }

        // PORTED_RVA: 0x4ac3808
        public void StayOnGround()
        {
            _container.Rigidbody.isKinematic = true;
            transform.position = new global::UnityEngine.Vector3(transform.position.x, 0f, transform.position.z);
        }

        // PORTED_RVA: 0x4ac38a0
        public void FreezePosition()
        {
            _container.Rigidbody.linearVelocity = global::UnityEngine.Vector3.zero;
            _container.Rigidbody.isKinematic = true;
        }

        // PORTED_RVA: 0x4ac3928
        public void PlayStartSfx()
        {
            if (_container.StartSfx != null)
            {
                _container.StartSfx.Activate(false, global::UnityEngine.Vector3.zero, transform.position);
            }
        }

        // PORTED_RVA: 0x4ac3a48
        public void PlayDestroySfx(global::Assets.Core.Game.Battle.Location.ThrowableItems.DestroySfxPool destroySfxPool)
        {
            if (_container.DestroySfx == null)
            {
                return;
            }
            string key = GetDestroySfxPoolKey();
            global::Assets.Core.Any.SfxController sfx = destroySfxPool.Take(key, _container.DestroySfx);
            sfx.Activate(_container.DestroySfx.Transform.position, global::UnityEngine.Quaternion.Euler(_container.DestroySfxRotation));
            sfx.Destruct(() => destroySfxPool.Release(key, sfx));
        }

        // PORTED_RVA: 0x4ac3c78
        private string GetDestroySfxPoolKey()
        {
            return string.IsNullOrEmpty(Key) ? gameObject.name : Key;
        }

        // PORTED_RVA: 0x4ac3cbc
        public void DestroyProjectileAfterDelay(global::Assets.Core.Manager.ObjectsCacheManager objectsCacheManager)
        {
            StartCoroutine(DestructProjectileDelay(objectsCacheManager));
        }

        // PORTED_RVA: 0x4ac3cdc
        private global::System.Collections.IEnumerator DestructProjectileDelay(global::Assets.Core.Manager.ObjectsCacheManager objectsCacheManager)
        {
            yield return new global::UnityEngine.WaitForSeconds(_container.DestructProjectileDelayTimer);
            global::Extensions.StringExtensionCanvasExtension.SetSafeActive(gameObject, true);
            SetCollidersEnabled(true);
            Dispose();
            objectsCacheManager.Release(this);
        }

        // PORTED_RVA: 0x4ac3d8c
        private void OnEnter(int layer)
        {
            _item.CallEnterCollision(layer);
        }

        // PORTED_RVA: 0x4ac3da4
        public override void Dispose()
        {
            _sound?.Stop();
            _container.Rigidbody.useGravity = false;
            _container.Rigidbody.isKinematic = true;
            transform.localPosition = global::UnityEngine.Vector3.zero;
            transform.localRotation = global::UnityEngine.Quaternion.identity;
            _container.PhysicalCollisionController.OnEnterCollision -= OnEnter;
        }

        // PORTED_RVA: 0x4ac3f94
        public ThrowableItemController()
        {
        }
    }
}
