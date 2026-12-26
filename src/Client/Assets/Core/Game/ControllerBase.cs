// PORTED_CLASS: Assets.Core.Game.ControllerBase
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using UnityEngine;

namespace Assets.Core.Game
{
    public abstract class ControllerBase : MonoBehaviour
    {
        private Transform _cachedTransform;
        private GameObject _cachedGameObject;
        private bool _initedController;

        // PORTED_RVA: 0x47f7ef8
        public Transform CachedTransform
        {
            get
            {
                if (_cachedTransform == null)
                {
                    _cachedTransform = transform;
                }

                return _cachedTransform;
            }
        }

        // PORTED_RVA: 0x47f7f84
        public GameObject CachedGo
        {
            get
            {
                if (_cachedGameObject == null)
                {
                    _cachedGameObject = gameObject;
                }

                return _cachedGameObject;
            }
        }

        // PORTED_RVA: 0x47f8010
        public bool InitedController => _initedController;

        // PORTED_RVA: 0x47f8018
        private void Awake()
        {
            OnAwake();
        }

        // PORTED_RVA: 0x47f8024
        public void SetParentPositionRotation(Transform parent, Vector3 position, Quaternion rotation)
        {
            CachedTransform.SetParent(parent, false);
            CachedTransform.position = position;
            CachedTransform.rotation = rotation;
        }

        // PORTED_RVA: 0x47f80d4
        protected void CallInited()
        {
            _initedController = true;
        }

        // PORTED_RVA: 0x47f80e0
        protected void CallDisposed()
        {
            _initedController = false;
        }

        // PORTED_RVA: 0x47f80e8
        protected virtual void OnAwake()
        {
        }

        public abstract void Dispose();

        // PORTED_RVA: 0x47f80ec
        protected ControllerBase()
        {
        }
    }
}
