// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectController
using Assets.Core.Game.Battle.Location.Generation.LocationTerrain;
using Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers;
using Assets.Core.Manager;
using Assets.Core.Models.Property;
using Assets.Core.Models.Users.LocationObject;
using UnityEngine;

namespace Assets.Core.Game.Battle.Location.Generation.LyingObjects
{
    public class LyingObjectController : ComponentsObjectController
    {
        protected readonly IViewContext _viewContext;

        // PORTED_RVA: 0x4ae6708
        public LyingObjectContainer LyingContainer { get; }

        // PORTED_RVA: 0x4ae6710
        public override ILocationObjectContainer Container => _container;

        // PORTED_RVA: 0x4ae3e08
        public LyingObjectController(LyingObjectContainer container, LyingObjectModel locationObject, BattleContext context, IViewContext viewContext)
            : base(container, locationObject, context)
        {
            _viewContext = viewContext;
            LyingContainer = (LyingObjectContainer)_container;
        }

        // PORTED_RVA: 0x4ae4618
        protected override void OnInit()
        {
            LyingContainer.Init(_viewContext);
            LyingContainer.RootTransform.position = GetPosition();
            LyingContainer.RootTransform.localRotation = Quaternion.Euler(_locationObject.GetProperty<Vector3Property>("rotation").Value);
            if (LyingContainer.UseController != null)
            {
                _locationObject.GetProperty<IPrimitiveProperty<Bounds>>("bounds").Value = LyingContainer.UseController.UseCollider.bounds;
                if (LyingContainer.TargetColliders.Length != 0)
                {
                    _locationObjectModel.SetProperty("collider", new NonSerializableProperty<Collider[]>(LyingContainer.TargetColliders));
                    _locationObjectModel.SetProperty("runtime_diameter", new NonSerializableProperty<float>(CalculateColliderVolume(LyingContainer.TargetColliders)));
                }

                LyingContainer.UseController.Init(_context, _locationObjectModel, _viewContext);
            }

            if (LyingContainer.EnterController != null)
            {
                LyingContainer.EnterController.Init(_locationObjectModel);
            }

            foreach (PhysicalCollisionController controller in LyingContainer.PhysicalCollisionControllers)
            {
                controller.Init(_locationObject);
                controller.OnExit += _locationObject.CallExit;
                controller.OnEnter += _locationObject.CallEnter;
                controller.OnPreEnter += _locationObject.CallPreEnter;
            }

            base.OnInit();
        }

        // PORTED_RVA: 0x4ae6718
        private Vector3 GetPosition()
        {
            Vector3 position = _locationObject.GetProperty<Vector3Property>("position").Value;
            if (_context.References.LocationObjectDescriptions[_locationObject.LocationObjectId].PutOnTheGround)
            {
                position = LocationGrounding.TryPutOnTheGround(_context.References.LocationsView[_context.LocationModel.Description.Id], position);
            }

            return position;
        }

        // PORTED_RVA: 0x4ae6afc
        public override bool ResourceCheckerContainsPoint(Vector3 point)
        {
            for (int i = 0; i < LyingContainer.ObjectResourceCheckers.Length; i++)
            {
                if (LyingContainer.ObjectResourceCheckers[i].bounds.Contains(point))
                {
                    return true;
                }
            }

            return false;
        }

        // PORTED_RVA: 0x4ae6094
        protected override void OnDispose()
        {
            if (LyingContainer.UseController != null)
            {
                LyingContainer.UseController.Dispose();
            }

            if (LyingContainer.EnterController != null)
            {
                LyingContainer.EnterController.Dispose();
            }

            foreach (PhysicalCollisionController controller in LyingContainer.PhysicalCollisionControllers)
            {
                controller.OnExit -= _locationObject.CallExit;
                controller.OnEnter -= _locationObject.CallEnter;
                controller.OnPreEnter -= _locationObject.CallPreEnter;
                controller.Dispose();
            }

            LyingContainer.Dispose();
            base.OnDispose();
        }

        // PORTED_RVA: 0x4ae6984
        private float CalculateColliderVolume(Collider[] colliders)
        {
            Bounds bounds = new Bounds(colliders[0].bounds.center, Vector3.zero);
            for (int i = 0; i < colliders.Length; i++)
            {
                bounds.Encapsulate(colliders[i].bounds);
            }

            return Mathf.Max(bounds.size.x, bounds.size.z) * 1.1f;
        }
    }
}
