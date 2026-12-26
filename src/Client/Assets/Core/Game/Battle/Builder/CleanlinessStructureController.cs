// PORTED_CLASS: Assets.Core.Game.Battle.Builder.CleanlinessStructureController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Builder
{
    public class CleanlinessStructureController : global::Assets.Core.Game.Battle.Builder.BuilderStructureControllerBase, global::Assets.Core.Game.Battle.Target.IUseTargetController, global::Assets.Core.Game.Battle.Target.ITargetController, global::Assets.Core.Game.Battle.Target.ILocationObjectTargetController, global::Assets.Core.Game.Battle.Builder.IUsedStructureController
    {
        private global::Assets.Core.Game.Battle.Builder.WorkbenchStructureContainer _cleanlinessStructureContainer;
        private global::Assets.Core.Models.Property.ActualProperty<global::UnityEngine.Vector3> _usePoint;
        private global::Assets.Core.Models.Builder.Building.IFurnitureBuilding _furnitureBuilding;

        // PORTED_RVA: 0x4c24034
        // PORTED_RVA: 0x4c240e4
        public event global::System.Action<global::Assets.Core.Game.Battle.Target.ITargetController> OnDestroyObject;

        // PORTED_RVA: 0x4c24194
        public global::Assets.Core.Models.Users.LocationObject.ILocationObject LocationObject => Building;

        // PORTED_RVA: 0x4c2419c
        public override global::UnityEngine.Collider UseCollider => Container.UseCollider;

        // PORTED_RVA: 0x4c241b4
        public float Radius => Container.UseCollider.radius;

        // PORTED_RVA: 0x4c241d8
        public string ControllerTag => IsSiege ? "furniture" : GetTag("cleanliness");

        // PORTED_RVA: 0x4c24250
        public global::UnityEngine.Transform Transform => Container.UseTransform;

        // PORTED_RVA: 0x4c24268
        // PORTED_RVA: 0x4c24270
        public bool IsInitialized { get; private set; }

        // PORTED_RVA: 0x4c24278
        public global::UnityEngine.Collider Collider => Container.Collider;

        // PORTED_RVA: 0x4c24ab4
        public CleanlinessStructureController()
        {
        }

        // PORTED_RVA: 0x4c24290
        protected override void OnInit()
        {
            base.OnInit();
            _cleanlinessStructureContainer = (global::Assets.Core.Game.Battle.Builder.WorkbenchStructureContainer)Container;
            IsInitialized = true;
        }

        // PORTED_RVA: 0x4c2435c
        protected override void AttachActualProperties(global::Assets.Core.Models.Builder.Building.IBuilding building)
        {
            base.AttachActualProperties(building);
            _usePoint = building.GetProperty<global::Assets.Core.Models.Property.ActualProperty<global::UnityEngine.Vector3>>("use_point");
            _usePoint.UpdateProperty += OnUpdateUsePoint;
        }

        // PORTED_RVA: 0x4c244d4
        private global::UnityEngine.Vector3 OnUpdateUsePoint()
        {
            return Container.UseTransform.position;
        }

        // PORTED_RVA: 0x4c244f8
        protected override void OnAttach()
        {
            _furnitureBuilding = (global::Assets.Core.Models.Builder.Building.IFurnitureBuilding)Building;
        }

        // PORTED_RVA: 0x4c24594
        protected override void OnDestroyGameObject()
        {
            OnDestroyObject?.Invoke(this);
        }

        // PORTED_RVA: 0x4c245b4
        public bool CheckUse(global::Assets.Core.Models.Characters.CharacterModel model = default)
        {
            return !IsSiege || !Building.IsBroken;
        }

        // PORTED_RVA: 0x4c2467c
        public void StartFx()
        {
            foreach (var effect in _cleanlinessStructureContainer.WorkEffects)
            {
                effect.Play();
            }

            _cleanlinessStructureContainer.DefaultMaterial.SetFloat("_EmitValue", 1f);
        }

        // PORTED_RVA: 0x4c24808
        public void StopFx()
        {
            foreach (var effect in _cleanlinessStructureContainer.WorkEffects)
            {
                effect.Stop();
            }

            _cleanlinessStructureContainer.DefaultMaterial.SetFloat("_EmitValue", 0f);
        }

        // PORTED_RVA: 0x4c24994
        protected override void DetachActualProperties()
        {
            base.DetachActualProperties();
            if (_usePoint == null)
            {
                return;
            }

            _usePoint.Value = OnUpdateUsePoint();
            _usePoint.UpdateProperty -= OnUpdateUsePoint;
        }

        // PORTED_RVA: 0x4c24a78
        public override void Dispose()
        {
            IsInitialized = false;
            base.Dispose();
            OnDestroyObject?.Invoke(this);
        }
    }
}
