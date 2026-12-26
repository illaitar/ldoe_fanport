// PORTED_CLASS: Assets.Core.Game.Battle.Transport.Motorcycle.DynamicTransportContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Linq;

namespace Assets.Core.Game.Battle.Transport.Motorcycle
{
    public sealed class DynamicTransportContainer : global::UnityEngine.MonoBehaviour, global::Assets.Core.Any.IPlaceholderOwner
    {
        [global::UnityEngine.SpaceAttribute]
        [global::UnityEngine.HeaderAttribute("Driver")]
        public global::UnityEngine.Transform DriverPlace;
        [global::UnityEngine.SpaceAttribute]
        [global::UnityEngine.SerializeField]
        private global::System.Collections.Generic.List<global::Assets.Core.Any.SerializablePair<string, global::UnityEngine.Transform>> NamedPlaceholders;
        [global::UnityEngine.SpaceAttribute]
        public global::UnityEngine.Vector3 ExitPositionOffset;
        public global::UnityEngine.Transform LeftDriverPlace;
        public global::UnityEngine.Transform RightDriverPlace;
        public global::UnityEngine.Transform LeftHandTarget;
        public global::UnityEngine.Transform RightHandTarget;
        public global::UnityEngine.Transform LeftHandTargetF;
        public global::UnityEngine.Transform RightHandTargetF;
        public global::UnityEngine.Transform RightHandPushTarget;
        [global::UnityEngine.HeaderAttribute("Vehicle")]
        public global::UnityEngine.Transform Transform;
        public global::System.Collections.Generic.List<global::UnityEngine.Collider> Colliders;
        public global::UnityEngine.SkinnedMeshRenderer Renderer;
        [global::UnityEngine.SpaceAttribute]
        public global::UnityEngine.Transform DragBoxTransform;
        [global::UnityEngine.SpaceAttribute]
        public global::System.Collections.Generic.List<global::Assets.Core.Game.Battle.Location.PhysicalCollisionController> PhysicalCollisionControllers;
        [global::UnityEngine.SpaceAttribute]
        public global::UnityEngine.ParticleSystem BreakdownFx;
        public global::UnityEngine.ParticleSystem EngineFx;
        public global::Assets.Core.Game.Battle.Transport.Motorcycle.TransportSoundController SoundController;
        private global::System.Collections.Generic.Dictionary<string, global::UnityEngine.Transform> _namedPlaceholders;
        private global::UnityEngine.Transform _cachedTrunkParent;
        private global::UnityEngine.Material _cachedMaterial;
        public global::UnityEngine.Collider Collider;
        public global::UnityEngine.Rigidbody Rigidbody;
        private readonly global::System.Collections.Generic.Dictionary<string, global::UnityEngine.GameObject> _upgradeModuleVisualElements;

        // PORTED_RVA: 0x4a5b9a4
        // PORTED_RVA: 0x4a5b9ac
        [field: global::UnityEngine.SerializeField]
        public global::UnityEngine.Animator Animator { get; private set; }

        // PORTED_RVA: 0x4a5b9b4
        private void Awake()
        {
            _namedPlaceholders = NamedPlaceholders.ToDictionary(n => n.Key, n => n.Value);
        }

        // PORTED_RVA: 0x4a5bb5c
        public bool TryGetPlaceholder(string name, out global::UnityEngine.Transform placeholder)
        {
            return _namedPlaceholders.TryGetValue(name, out placeholder);
        }

        // PORTED_RVA: 0x4a50ab0
        public void SetBreakdown(bool isBroken)
        {
            if (isBroken)
            {
                BreakdownFx.Play();
                if (EngineFx != null)
                {
                    EngineFx.Stop(true, global::UnityEngine.ParticleSystemStopBehavior.StopEmitting);
                }
            }
            else
            {
                BreakdownFx.Stop();
                if (EngineFx != null)
                {
                    EngineFx.Play(true);
                }
            }
        }

        // PORTED_RVA: 0x4a55b34
        public void SetPosition(global::UnityEngine.Vector3 position)
        {
            Transform.position = position;
        }

        // PORTED_RVA: 0x4a55b4c
        public void SetRotation(global::UnityEngine.Quaternion rotation)
        {
            Transform.rotation = rotation;
        }

        // PORTED_RVA: 0x4a55ac8
        public void Destroy()
        {
            global::UnityEngine.Object.Destroy(gameObject);
        }

        // PORTED_RVA: 0x4a5bbc4
        public bool TryGetGameObject(string prefabName, out global::UnityEngine.GameObject element)
        {
            return _upgradeModuleVisualElements.TryGetValue(prefabName, out element);
        }

        // PORTED_RVA: 0x4a5bc2c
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

        // PORTED_RVA: 0x4a5bdcc
        public void Remove(string prefabName)
        {
            if (_upgradeModuleVisualElements.Remove(prefabName, out global::UnityEngine.GameObject element))
            {
                global::UnityEngine.Object.Destroy(element);
            }
        }

        // PORTED_RVA: 0x4a5be70
        public DynamicTransportContainer()
        {
            ExitPositionOffset = new global::UnityEngine.Vector3(0.61f, 0f, 0.09f);
            _upgradeModuleVisualElements = new global::System.Collections.Generic.Dictionary<string, global::UnityEngine.GameObject>();
        }
    }
}
