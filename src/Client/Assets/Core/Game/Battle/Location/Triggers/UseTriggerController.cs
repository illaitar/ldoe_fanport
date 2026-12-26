// PORTED_CLASS: Assets.Core.Game.Battle.Location.Triggers.UseTriggerController
using System;
using System.Collections.Generic;
using Assets.Core.Game.Battle.Target;
using Assets.Core.Manager;
using Assets.Core.Models.Property;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;
using UnityEngine;

namespace Assets.Core.Game.Battle.Location.Triggers
{
    public abstract class UseTriggerController : LocationTriggerController, IUseTargetController, ITargetController, ILocationObjectTargetController
    {
        public UseTriggerContainer Container;
        #pragma warning disable 0169
        private Dictionary<string, object> _dict;
        #pragma warning restore 0169
        protected SimpleLocationObject _locationObject;
        private LocationObjectController _locationObjectController;
        private ActualProperty<Vector3> _actualPosition;
        private ActualProperty<Bounds> _actualBounds;

        // PORTED_RVA: 0x4ac2ad0
        public event Action<ITargetController> OnDestroyObject;

        // PORTED_RVA: 0x4ac2c30
        public float Radius => Container.Radius;

        public abstract string ControllerTag { get; }

        // PORTED_RVA: 0x4ac2c48
        public virtual Transform Transform => Container.Transform;

        // PORTED_RVA: 0x4ac2c60
        public bool IsInitialized { get; private set; }

        // PORTED_RVA: 0x4ac0be4
        public Collider Collider => Container.Collider;

        // PORTED_RVA: 0x4ac2c70
        public override ILocationObject LocationObject => _locationObject;

        // PORTED_RVA: 0x4ab9c24
        public override void Init(GameManager manager, BattleController battleController, LocationModel location, string triggerId, string requirementId, string playerRequirementId, int coords)
        {
            base.Init(manager, battleController, location, triggerId, requirementId, playerRequirementId, coords);
            _locationObject = new SimpleLocationObject(ControllerTag);
            _locationObject.SetBounds(Container.Collider.bounds);
            _locationObjectController = new LocationObjectController(_locationObject, battleController.BattleContext);
            _locationObjectController.Init();
            _actualPosition = _locationObject.GetProperty<ActualProperty<Vector3>>("position");
            _actualPosition.UpdateProperty += OnUpdatePosition;
            _actualBounds = _locationObject.GetProperty<ActualProperty<Bounds>>("bounds");
            _actualBounds.UpdateProperty += OnUpdateBounds;
        }

        // PORTED_RVA: 0x4ac2c78
        private Bounds OnUpdateBounds()
        {
            return Container.Collider.bounds;
        }

        // PORTED_RVA: 0x4ac2cc0
        protected virtual Vector3 OnUpdatePosition()
        {
            return Container.Transform.position;
        }

        // PORTED_RVA: 0x4ac2ce4
        private void Start()
        {
            IsInitialized = true;
        }

        // PORTED_RVA: 0x4ac0c64
        protected void CallDestroyed()
        {
            OnDestroyObject?.Invoke(this);
        }

        // PORTED_RVA: 0x4aba148
        public override void Dispose()
        {
            if (_actualPosition != null)
            {
                _actualPosition.UpdateProperty -= OnUpdatePosition;
            }
            if (_actualBounds != null)
            {
                _actualBounds.UpdateProperty -= OnUpdateBounds;
            }
            _locationObjectController.Dispose();
            IsInitialized = false;
            OnDestroyObject?.Invoke(this);
        }

        // PORTED_RVA: 0x4aba294
        protected UseTriggerController()
        {
        }
    }
}
