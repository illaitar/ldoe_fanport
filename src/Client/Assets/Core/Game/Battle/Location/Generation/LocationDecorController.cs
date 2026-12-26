// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LocationDecorController
using Assets.Core.Models.Property;
using Assets.Core.Models.Users.LocationObject;
using UnityEngine;

namespace Assets.Core.Game.Battle.Location.Generation
{
    public class LocationDecorController : global::Assets.Core.Game.ControllerBase, global::Assets.Core.Models.Users.LocationObject.View.ILocationObjectViewController
    {
        public global::Assets.Core.Game.Battle.Location.Generation.LocationDecorContainer Container;
        protected global::Assets.Core.Manager.GameManager GameManager;
        protected global::Assets.Core.Game.Battle.BattleController BattleController;
        protected global::Assets.Core.Models.Users.LocationModel LocationModel;
        private global::Assets.Core.Manager.Audio.ISoundUnit _sound;
        protected global::Assets.Core.Models.Users.LocationObject.ILocationObject _locationObject;
        private global::Assets.Core.Models.Property.ActualProperty<global::UnityEngine.Vector3> _actualPosition;
        protected global::Assets.Core.Models.Users.LocationObject.LocationObjectController _locationObjectController;
        private bool _isInitialized;

        // PORTED_RVA: 0x4ad0878
        public virtual global::Assets.Core.Models.Users.LocationObject.ILocationObject LocationObject => _locationObject;

        // PORTED_RVA: 0x4ad0880
        // PORTED_RVA: 0x4ad0888
        public global::Assets.Core.Models.DecorObjects.Views.LocationDecorObjectView View { get; protected set; }

        // PORTED_RVA: 0x4ace314
        public virtual void Init(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Game.Battle.BattleController battleController, global::Assets.Core.Models.Users.LocationModel location, global::Assets.Core.Models.DecorObjects.Views.LocationDecorObjectView view)
        {
            LocationModel = location;
            BattleController = battleController;
            GameManager = manager;
            View = view;
            CreateLocationObject(battleController);
            PlaySoundOnInit();
            foreach (PhysicalCollisionController physicalCollisionController in Container.PhysicalCollisionControllers)
            {
                physicalCollisionController.Init(_locationObject);
                physicalCollisionController.OnExit += _locationObject.CallExit;
                physicalCollisionController.OnEnter += _locationObject.CallEnter;
            }
            _isInitialized = true;
        }

        // PORTED_RVA: 0x4ad0af8
        public void Init(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Game.Battle.BattleController battleController, global::Assets.Core.Models.Users.LocationObject.ILocationObject locationObject, global::Assets.Core.Models.DecorObjects.Views.LocationDecorObjectView view)
        {
            View = view;
            GameManager = manager;
            BattleController = battleController;
            LocationModel = battleController.Location;
            _locationObject = locationObject;
            _locationObjectController = new LocationObjectController(locationObject, battleController.BattleContext);
            _locationObjectController.Init();
            CreateLocationObject(battleController);
            PlaySoundOnInit();
            _isInitialized = true;
        }

        // PORTED_RVA: 0x4ad0890
        protected void CreateLocationObject(global::Assets.Core.Game.Battle.BattleController battleController)
        {
            SimpleLocationObject simpleLocationObject = new SimpleLocationObject(GetLocationObjectId());
            _actualPosition = simpleLocationObject.GetProperty<ActualProperty<Vector3>>("position");
            _actualPosition.UpdateProperty += OnUpdatePosition;
            simpleLocationObject.SetAsPrimitiveProperty("view_id", View.Id);
            if (Container.Collider != null)
            {
                simpleLocationObject.SetBounds(Container.Collider.bounds);
            }
            _locationObjectController = new LocationObjectController(simpleLocationObject, battleController.BattleContext);
            _locationObjectController.Init();
            _locationObject = simpleLocationObject;
        }

        // PORTED_RVA: 0x4ad0c18
        protected virtual string GetLocationObjectId()
        {
            return View.Id;
        }

        // PORTED_RVA: 0x4ad0c30
        protected virtual global::UnityEngine.Vector3 OnUpdatePosition()
        {
            return Container.Transform.position;
        }

        // PORTED_RVA: 0x4ad0c54
        protected virtual void PlaySoundOnInit()
        {
            PlaySound();
        }

        // PORTED_RVA: 0x4ad0c58
        private void PlaySound()
        {
            if (!string.IsNullOrEmpty(View.Sound))
            {
                StopSound();
                _sound = GameManager.SoundManager.PlaySound(View.Sound, Container.Transform);
            }
        }

        // PORTED_RVA: 0x4ad0cd8
        protected void StopSound()
        {
            if (_sound != null)
            {
                _sound.Stop();
                _sound = null;
            }
        }

        // PORTED_RVA: 0x4ad0d90
        public void SetPosition(global::UnityEngine.Vector3 instancePosition, global::UnityEngine.Quaternion instanceRotation, global::UnityEngine.Vector3 instanceScale)
        {
            Container.Transform.position = instancePosition;
            Container.Transform.rotation = instanceRotation;
            Container.Transform.localScale = instanceScale;
            if (Container.Collider != null)
            {
                ((SimpleLocationObject)_locationObject).SetBounds(Container.Collider.bounds);
            }
            OnSetPosition();
        }

        // PORTED_RVA: 0x4ad0f50
        protected virtual void OnSetPosition()
        {
        }

        // PORTED_RVA: 0x4ad0f54
        public bool ResourceCheckerContainsPoint(global::UnityEngine.Vector3 point)
        {
            foreach (BoxCollider resourceChecker in Container.ResourceCheckers)
            {
                if (resourceChecker.bounds.Contains(point))
                {
                    return true;
                }
            }
            return false;
        }

        // PORTED_RVA: 0x4ad10e8
        protected void DisposeLocationObject()
        {
            _actualPosition.UpdateProperty -= OnUpdatePosition;
            _locationObjectController.Dispose();
        }

        // PORTED_RVA: 0x4aca3dc
        public override void Dispose()
        {
            StopSound();
            foreach (PhysicalCollisionController physicalCollisionController in Container.PhysicalCollisionControllers)
            {
                physicalCollisionController.Dispose();
                physicalCollisionController.OnExit -= _locationObject.CallExit;
                physicalCollisionController.OnEnter -= _locationObject.CallEnter;
            }
            if (_isInitialized)
            {
                _isInitialized = false;
                DisposeLocationObject();
            }
        }

        // PORTED_RVA: 0x4ad1184
        private void Reset()
        {
            Container = GetComponent<LocationDecorContainer>();
        }

        // PORTED_RVA: 0x4aca6b8
        public LocationDecorController()
        {
        }
    }
}
