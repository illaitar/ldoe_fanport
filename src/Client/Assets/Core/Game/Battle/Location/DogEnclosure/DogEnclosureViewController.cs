// PORTED_CLASS: Assets.Core.Game.Battle.Location.DogEnclosure.DogEnclosureViewController
using System.Collections;
using Assets.Core.Any;
using Assets.Core.Game.Battle.Pets;
using Assets.Core.Manager;
using UnityEngine;

namespace Assets.Core.Game.Battle.Location.DogEnclosure
{
    public class DogEnclosureViewController : BaseCoreController
    {
        protected GameManager _manager;
        protected DogEnclosureViewContainer _container;
        protected DogEnclosureViewAction _action;
        protected DogEnclosureViewMovement _movement;
        protected bool _feed;
        protected Vector3 _feedPosition;
        protected Quaternion _feedRotation;
        private Coroutine _coroutine;
        protected DogEnclosureViewRecord _record;
        protected Transform _spawnPoint;
        protected Transform _parent;

        // PORTED_RVA: 0x4b72040
        protected static readonly int ColorProperty = Shader.PropertyToID("_Color");
        protected static readonly int MainTex = Shader.PropertyToID("_MainTex");
        protected static readonly int MaskTex = Shader.PropertyToID("_MaskTex");

        // PORTED_RVA: 0x4b71ef4
        public DogGenerationData CurrentGenerationData { get; protected set; }

        // PORTED_RVA: 0x4b71060
        public DogEnclosureViewController(GameManager manager, DogEnclosureViewContainer container, DogEnclosureViewRecord record, Transform spawnPoint, Transform parent)
        {
            _manager = manager;
            _container = container;
            _record = record;
            _spawnPoint = spawnPoint;
            _parent = parent;
        }

        // PORTED_RVA: 0x4b71f1c
        protected override void OnActivate()
        {
            InitDog();
            _coroutine = _container.StartCoroutine(FixedUpdateCoroutine());
        }

        // PORTED_RVA: 0x4b71fdc
        protected virtual void InitDog()
        {
        }

        // PORTED_RVA: 0x4b71fe0
        public virtual void UpdateActions()
        {
        }

        // PORTED_RVA: 0x4b71fe4
        public void Feed(Vector3 position, Quaternion rotation)
        {
            _feed = true;
            _feedPosition = position;
            _feedRotation = rotation;
        }

        // PORTED_RVA: 0x4b71f70
        private IEnumerator FixedUpdateCoroutine()
        {
            while (true)
            {
                yield return new WaitForFixedUpdate();
                if (_movement != null)
                {
                    _movement.FixedUpdate();
                }

                if (_movement == null && _action != null)
                {
                    _action.FixedUpdate();
                }
            }
        }

        // PORTED_RVA: 0x4b71924
        protected override void OnDeactivate()
        {
            if (_coroutine != null)
            {
                _container.StopCoroutine(_coroutine);
            }

            _coroutine = null;
            _movement?.Dispose();
            _movement = null;
            _action?.Dispose();
            _action = null;
            _container.Destroy();
        }
    }
}
