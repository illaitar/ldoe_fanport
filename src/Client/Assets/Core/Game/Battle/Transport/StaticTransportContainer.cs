// PORTED_CLASS: Assets.Core.Game.Battle.Transport.StaticTransportContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Linq;

namespace Assets.Core.Game.Battle.Transport
{
    public class StaticTransportContainer : global::UnityEngine.MonoBehaviour, global::Assets.Core.Any.IPlaceholderOwner
    {
        [global::UnityEngine.SpaceAttribute]
        [global::UnityEngine.SerializeField]
        private global::System.Collections.Generic.List<global::Assets.Core.Any.SerializablePair<string, global::UnityEngine.Transform>> NamedPlaceholders;
        [global::UnityEngine.SpaceAttribute]
        public global::UnityEngine.GameObject RootGo;
        public global::UnityEngine.Transform RootTransform;
        [global::UnityEngine.SpaceAttribute]
        public global::UnityEngine.SphereCollider UseCollider;
        public global::UnityEngine.Transform UseTransform;
        public global::System.Collections.Generic.List<global::Assets.Core.Game.Battle.Location.PhysicalCollisionController> PhysicalCollisionControllers;
        [global::UnityEngine.SpaceAttribute]
        public global::UnityEngine.Animator Animator;
        [global::UnityEngine.SpaceAttribute]
        public global::Assets.Core.Game.Battle.Transport.Motorcycle.BoxSlotController BoxSlot;
        [global::UnityEngine.SpaceAttribute]
        public global::UnityEngine.ParticleSystem RideSfx;
        public global::UnityEngine.ParticleSystem BreakdownFx;
        private global::System.Collections.Generic.Dictionary<string, global::UnityEngine.Transform> _namedPlaceholders;
        private readonly global::System.Collections.Generic.Dictionary<string, global::UnityEngine.GameObject> _upgradeModuleVisualElements;

        // PORTED_RVA: 0x4a52454
        private void Awake()
        {
            _namedPlaceholders = NamedPlaceholders.ToDictionary(n => n.Key, n => n.Value);
        }

        // PORTED_RVA: 0x4a525fc
        public bool TryGetPlaceholder(string name, out global::UnityEngine.Transform placeholder)
        {
            return _namedPlaceholders.TryGetValue(name, out placeholder);
        }

        // PORTED_RVA: 0x4a52664
        public void SetBreakdown(bool isBroken)
        {
            if (isBroken)
            {
                if (BreakdownFx != null)
                {
                    BreakdownFx.Play(true);
                }
            }
            else if (BreakdownFx != null)
            {
                BreakdownFx.Stop(true, global::UnityEngine.ParticleSystemStopBehavior.StopEmitting);
            }
        }

        // PORTED_RVA: 0x4a52734
        public virtual void PlayRideSfx(float stopDelay)
        {
        }

        // PORTED_RVA: 0x4a52738
        public virtual void Dispose()
        {
        }

        // PORTED_RVA: 0x4a5273c
        public bool TryGetGameObject(string prefabName, out global::UnityEngine.GameObject element)
        {
            return _upgradeModuleVisualElements.TryGetValue(prefabName, out element);
        }

        // PORTED_RVA: 0x4a527a4
        public void Instantiate(string placeholderName, string prefabName, global::UnityEngine.GameObject prefab)
        {
            if (!_namedPlaceholders.TryGetValue(placeholderName, out global::UnityEngine.Transform parent))
            {
                return;
            }

            global::UnityEngine.GameObject instance = global::UnityEngine.Object.Instantiate(prefab, parent);
            instance.transform.SetLocalPositionAndRotation(global::UnityEngine.Vector3.zero, global::UnityEngine.Quaternion.identity);
            _upgradeModuleVisualElements.Add(prefabName, instance);
        }

        // PORTED_RVA: 0x4a52944
        public void Remove(string prefabName)
        {
            if (_upgradeModuleVisualElements.TryGetValue(prefabName, out global::UnityEngine.GameObject element))
            {
                element.SetActive(false);
            }
        }

        // PORTED_RVA: 0x4a529c8
        public StaticTransportContainer()
        {
            _upgradeModuleVisualElements = new global::System.Collections.Generic.Dictionary<string, global::UnityEngine.GameObject>();
        }
    }
}
