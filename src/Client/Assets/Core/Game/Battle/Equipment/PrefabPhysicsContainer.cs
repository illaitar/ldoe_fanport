// PORTED_CLASS: Assets.Core.Game.Battle.Equipment.PrefabPhysicsContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Equipment
{
    [global::System.Serializable]
    public class PrefabPhysicsContainer
    {
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.Rigidbody m_Rigidbody;
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.Collider m_Collider;
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.Transform m_Transform;
        private bool _cached;
        private global::UnityEngine.GameObject _go;

        // PORTED_RVA: 0x4aac670
        public global::UnityEngine.Rigidbody Rigidbody
        {
            get => m_Rigidbody;
        }

        // PORTED_RVA: 0x4aac678
        public global::UnityEngine.Collider Collider
        {
            get => m_Collider;
        }

        // PORTED_RVA: 0x4aab1bc
        public global::UnityEngine.GameObject GameObject
        {
            get => m_Collider.gameObject;
        }

        // PORTED_RVA: 0x4aac680
        // PORTED_RVA: 0x4aac688
        public bool GeneratedCollider { get; private set; }

        // PORTED_RVA: 0x4aac690
        // PORTED_RVA: 0x4aac69c
        public global::UnityEngine.Vector3 CachedPosition { get; private set; }

        // PORTED_RVA: 0x4aac6a8
        // PORTED_RVA: 0x4aac6b4
        public global::UnityEngine.Quaternion CachedRotation { get; private set; }

        // PORTED_RVA: 0x4aac6c0
        // PORTED_RVA: 0x4aac6c8
        public global::UnityEngine.Transform CachedParentTransform { get; private set; }

        // PORTED_RVA: 0x4aac6d0
        public PrefabPhysicsContainer(global::UnityEngine.GameObject gameObject)
        {
            m_Rigidbody = gameObject.GetComponent<global::UnityEngine.Rigidbody>();
            m_Transform = gameObject.transform;
            Prepare();
            if (m_Rigidbody == null)
            {
                m_Rigidbody = gameObject.AddComponent<global::UnityEngine.Rigidbody>();
                m_Rigidbody.isKinematic = true;
            }
            m_Collider = gameObject.GetComponent<global::UnityEngine.Collider>();
            if (m_Collider == null)
            {
                m_Collider = gameObject.AddComponent<global::UnityEngine.BoxCollider>();
                GeneratedCollider = true;
            }
        }

        // PORTED_RVA: 0x4aac888
        public void Prepare()
        {
            if (!_cached)
            {
                CachedPosition = m_Transform.localPosition;
                CachedRotation = m_Transform.localRotation;
                CachedParentTransform = m_Transform.parent;
                _cached = true;
            }
            else
            {
                m_Transform.SetParent(CachedParentTransform, false);
                m_Transform.localPosition = CachedPosition;
                m_Transform.localRotation = CachedRotation;
            }
        }
    }
}
