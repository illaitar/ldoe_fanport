using Client.UI.Common;
using UnityEngine;

namespace Assets.Core.UI.Common
{
    public abstract class ViewBase : MonoBehaviour, IViewBase
    {
        [SerializeField]
        private GameObject _gameObject;
        [SerializeField]
        private Transform _transform;

        // PORTED_RVA: 0x53e31c0
        public GameObject GameObject
        {
            get
            {
                if (_gameObject == null)
                {
                    _gameObject = gameObject;
                }
                return _gameObject;
            }
        }

        // PORTED_RVA: 0x53e324c
        public Transform Transform
        {
            get
            {
                if (_transform == null)
                {
                    _transform = transform;
                }
                return _transform;
            }
        }

        // PORTED_RVA: 0x53e32d8
        private void Awake()
        {
            OnInit();
        }

        protected abstract void OnInit();

        protected abstract void OnDispose();

        // PORTED_RVA: 0x53e32e4
        private void OnDestroy()
        {
            OnDispose();
        }

        // PORTED_RVA: 0x53e32f0
        protected ViewBase()
        {
        }
    }
}
