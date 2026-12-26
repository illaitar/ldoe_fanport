// PORTED_CLASS: Assets.Core.Game.Battle.Location.UseObject
using System;
using Assets.Core.Game.Battle.Target;
using Assets.Core.Manager;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Property;
using Assets.Core.Models.Users.LocationObject;
using UnityEngine;
using UnityEngine.AI;

namespace Assets.Core.Game.Battle.Location
{
    public class UseObject : MonoBehaviour, IUseTargetController, ITargetController, ILocationObjectTargetController
    {
        [SerializeField]
        private string UseTag;
        [SerializeField]
        private float UseRadius;
        [SerializeField]
        [Space]
        private Transform UseTransform;
        [SerializeField]
        private Collider UseCollider;
        [SerializeField]
        private NavMeshObstacle UseObstacle;
        private SimpleLocationObject _locationObject;
        private LocationObjectController _locationObjectController;

        // PORTED_RVA: 0x4abdfc8
        public event Action<ITargetController> OnDestroyObject;

        // PORTED_RVA: 0x4abe128
        public float Radius => UseRadius;

        // PORTED_RVA: 0x4abe130
        public string ControllerTag => UseTag;

        // PORTED_RVA: 0x4abe138
        public Transform Transform => UseTransform;

        // PORTED_RVA: 0x4abe140
        public Collider Collider => UseCollider;

        // PORTED_RVA: 0x4abe148
        public bool IsInitialized { get; private set; }

        // PORTED_RVA: 0x4abe158
        public ILocationObject LocationObject
        {
            get
            {
                if (_locationObject == null)
                {
                    _locationObject = new SimpleLocationObject(UseTag);
                    _locationObject.GetProperty<ActualProperty<Vector3>>("position").Value = UseTransform.position;
                    _locationObject.GetProperty<ActualProperty<Vector3>>("position").UpdateProperty += OnUpdatePosition;
                    _locationObject.GetProperty<ActualProperty<Bounds>>("bounds").Value = UseCollider.bounds;
                    _locationObject.GetProperty<ActualProperty<Bounds>>("bounds").UpdateProperty += OnUpdateBounds;
                    BattleController battleController = (BattleController)GameManager.Instance.GameSceneManager.CurrentScene.SceneController;
                    _locationObjectController = new LocationObjectController(_locationObject, battleController.BattleContext);
                    _locationObjectController.Init();
                }
                return _locationObject;
            }
        }

        // PORTED_RVA: 0x4abe4cc
        private Bounds OnUpdateBounds()
        {
            return UseCollider.bounds;
        }

        // PORTED_RVA: 0x4abe50c
        private Vector3 OnUpdatePosition()
        {
            return UseTransform.position;
        }

        // PORTED_RVA: 0x4abe524
        private void Start()
        {
            IsInitialized = true;
        }

        // PORTED_RVA: 0x4abe530
        public virtual bool CheckUse(CharacterModel model = default)
        {
            return true;
        }

        // PORTED_RVA: 0x4abe538
        private void OnDestroy()
        {
            OnDestroyObject?.Invoke(this);
            if (_locationObject != null)
            {
                _locationObject.GetProperty<ActualProperty<Vector3>>("position").UpdateProperty -= OnUpdatePosition;
                _locationObject.GetProperty<ActualProperty<Bounds>>("bounds").UpdateProperty -= OnUpdateBounds;
            }
            _locationObject = null;
            if (_locationObjectController != null)
            {
                _locationObjectController.Dispose();
            }
            _locationObjectController = null;
            IsInitialized = false;
        }

        // PORTED_RVA: 0x4abe728
        public UseObject()
        {
        }
    }
}
