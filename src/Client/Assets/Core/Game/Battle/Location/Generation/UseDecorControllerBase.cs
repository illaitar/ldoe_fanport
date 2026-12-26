// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.UseDecorControllerBase
using Assets.Core.Models.Property;
using Assets.Core.Models.Users.LocationObject;
using UnityEngine;

namespace Assets.Core.Game.Battle.Location.Generation
{
    public abstract class UseDecorControllerBase : global::Assets.Core.Game.Battle.Location.Generation.LocationDecorController, global::Assets.Core.Game.Battle.Target.IUseTargetController, global::Assets.Core.Game.Battle.Target.ITargetController, global::Assets.Core.Game.Battle.Target.ILocationObjectTargetController
    {
        private global::Assets.Core.Models.Property.ActualProperty<global::UnityEngine.Vector3> _usePoint;
        private global::Assets.Core.Models.Property.ActualProperty<global::UnityEngine.Bounds> _actualBounds;
        protected global::Assets.Core.Game.Battle.Location.Generation.UseLocationDecorContainer _useContainer;

        // PORTED_RVA: 0x4ae12f4
        // PORTED_RVA: 0x4ae13a4
        public event global::System.Action<global::Assets.Core.Game.Battle.Target.ITargetController> OnDestroyObject;

        public abstract float Radius { get; }
        public abstract string ControllerTag { get; }

        // PORTED_RVA: 0x4ae1454
        public virtual global::UnityEngine.Transform Transform => Container.Transform;

        // PORTED_RVA: 0x4ae146c
        // PORTED_RVA: 0x4ae1474
        public bool IsInitialized { get; private set; }

        // PORTED_RVA: 0x4ae147c
        public virtual global::UnityEngine.Collider Collider => Container.Collider;

        // PORTED_RVA: 0x4ae1494
        public override void Init(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Game.Battle.BattleController battleController, global::Assets.Core.Models.Users.LocationModel location, global::Assets.Core.Models.DecorObjects.Views.LocationDecorObjectView view)
        {
            _useContainer = Container as UseLocationDecorContainer;
            base.Init(manager, battleController, location, view);
            _usePoint = new ActualProperty<Vector3>(Vector3.zero);
            _usePoint.UpdateProperty += OnUpdateUsePoint;
            ((SimpleLocationObject)_locationObject).SetProperty("use_point", _usePoint);
            _actualBounds = _locationObject.GetProperty<ActualProperty<Bounds>>("bounds");
            _actualBounds.UpdateProperty += OnUpdateBounds;
            IsInitialized = true;
        }

        // PORTED_RVA: 0x4ae186c
        private global::UnityEngine.Bounds OnUpdateBounds()
        {
            return Collider.bounds;
        }

        // PORTED_RVA: 0x4ae18b8
        private global::UnityEngine.Vector3 OnUpdateUsePoint()
        {
            return (_useContainer == null ? Transform : _useContainer.UseTransform).position;
        }

        // PORTED_RVA: 0x4ae1954
        protected override global::UnityEngine.Vector3 OnUpdatePosition()
        {
            return Transform.position;
        }

        // PORTED_RVA: 0x4ae197c
        protected override string GetLocationObjectId()
        {
            return ControllerTag;
        }

        // PORTED_RVA: 0x4ae198c
        public virtual bool CheckUse(global::Assets.Core.Models.Characters.CharacterModel model = default)
        {
            return true;
        }

        // PORTED_RVA: 0x4ae1994
        public override void Dispose()
        {
            IsInitialized = false;
            if (_usePoint != null)
            {
                _usePoint.UpdateProperty -= OnUpdateUsePoint;
            }
            if (_actualBounds != null)
            {
                _actualBounds.UpdateProperty -= OnUpdateBounds;
            }
            base.Dispose();
            OnDestroyObject?.Invoke(this);
        }

        // PORTED_RVA: 0x4ae1ae0
        protected UseDecorControllerBase()
        {
        }
    }
}
