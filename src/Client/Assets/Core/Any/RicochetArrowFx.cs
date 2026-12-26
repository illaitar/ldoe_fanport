// PORTED_CLASS: Assets.Core.Any.RicochetArrowFx
using Assets.Core.GameCache;
using Assets.Core.Manager;
using UnityEngine;

namespace Assets.Core.Any
{
    public class RicochetArrowFx : SinglePoolItemController
    {
        private float _timeLeft;
        private GameManager _manager;
        public Rigidbody Rigidbody;
        public Collider Collider;
        public float MinBackVelocity = 3f;
        public float MaxBackVelocity = 5f;
        public float MinAngularVelocity = 1f;
        public float MaxAngularVelocity = 3f;
        public float MaxHorizontalRicochetAngle = 75f;
        [Range(0f, 90f)]
        public float MaxVerticalRicochetAngle = 90f;

        // PORTED_RVA: 0x53244c0
        private void Update()
        {
            if (IsInited)
            {
                if (_timeLeft <= 0f)
                {
                    StopEffect();
                }

                _timeLeft -= Time.deltaTime;
            }
        }

        // PORTED_RVA: 0x5324508
        public void StopEffect()
        {
            CachedTransform.position = new Vector3(0f, -100000f, 0f);
            _manager.CacheManager.Release(this);
            Rigidbody.isKinematic = true;
            IsInited = false;
            Collider.enabled = false;
        }

        // PORTED_RVA: 0x5324584
        public void Init(GameManager manager, Vector3 offset, Quaternion originRotation, float effectTime)
        {
            ManagerInit(manager);
            _manager = manager;
            CachedTransform.position = offset;
            CachedTransform.rotation = originRotation;
            Rigidbody.isKinematic = false;

            Vector3 backVelocity = originRotation * Vector3.back * Random.Range(MinBackVelocity, MaxBackVelocity);
            Quaternion horizontalRotation = Quaternion.Euler(0f, Random.Range(-MaxHorizontalRicochetAngle, MaxHorizontalRicochetAngle), 0f);
            float verticalAngle = Random.value * MaxVerticalRicochetAngle;
            Vector3 rotatedVelocity = horizontalRotation * backVelocity;
            float t = verticalAngle / 90f;
            float ax = GetRandomAngularVelocity();
            float ay = GetRandomAngularVelocity();
            float az = GetRandomAngularVelocity();

            Rigidbody.linearVelocity = Vector3.up * backVelocity.magnitude * t + rotatedVelocity * (1f - t);
            Rigidbody.maxAngularVelocity = 1000000f;
            Rigidbody.angularVelocity = new Vector3(ax, ay, az) * Mathf.Deg2Rad;
            Collider.enabled = true;
            _timeLeft = effectTime;
        }

        // PORTED_RVA: 0x532487c
        private float GetRandomAngularVelocity()
        {
            float velocity = Random.Range(MinAngularVelocity, MaxAngularVelocity);
            return Random.Range(0, 2) != 0 ? velocity : -velocity;
        }

        // PORTED_RVA: 0x53248bc
        public override void Dispose()
        {
            base.Dispose();
            Rigidbody.isKinematic = true;
            Collider.enabled = false;
        }

        // PORTED_RVA: 0x53248fc
        public RicochetArrowFx()
        {
        }
    }
}
