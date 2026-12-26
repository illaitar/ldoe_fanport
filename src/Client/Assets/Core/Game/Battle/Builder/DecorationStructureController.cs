// PORTED_CLASS: Assets.Core.Game.Battle.Builder.DecorationStructureController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Builder
{
    public class DecorationStructureController : global::Assets.Core.Game.Battle.Builder.BuilderStructureControllerBase, global::Assets.Core.Game.Battle.Target.IUseTargetController, global::Assets.Core.Game.Battle.Target.ITargetController, global::Assets.Core.Game.Battle.Target.ILocationObjectTargetController
    {
        private const string FurnitureStr = "furniture";
        protected global::Assets.Core.Models.DomainSpecificLanguage.Requirement.IRequirement _damageRequirement;
        protected global::Assets.Core.Models.Arguments.Arguments _arguments;
        private bool _isInitialized;

        // PORTED_RVA: 0x4c28194
        public event global::System.Action<global::Assets.Core.Game.Battle.Target.ITargetController> OnDestroyObject;

        // PORTED_RVA: 0x4c282f4
        public global::Assets.Core.Models.Users.LocationObject.ILocationObject LocationObject
        {
            get => Building;
        }

        // PORTED_RVA: 0x4c282fc
        public override global::UnityEngine.Collider UseCollider
        {
            get => Container.UseCollider;
        }

        // PORTED_RVA: 0x4c28314
        public float Radius
        {
            get => Container.UseCollider.radius;
        }

        // PORTED_RVA: 0x4c28338
        public virtual global::UnityEngine.Transform Transform
        {
            get => Container.UseTransform;
        }

        // PORTED_RVA: 0x4c28350
        public bool IsInitialized
        {
            get => _isInitialized;
        }

        // PORTED_RVA: 0x4c28358
        public global::UnityEngine.Collider Collider
        {
            get => Container.Collider;
        }

        // PORTED_RVA: 0x4c28370
        public string ControllerTag
        {
            get => Building.IsBroken ? "repair_furniture" : FurnitureStr;
        }

        // PORTED_RVA: 0x4c283bc
        protected override void OnInit()
        {
            base.OnInit();
            _isInitialized = true;
        }

        // PORTED_RVA: 0x4c283dc
        protected override void OnAttach()
        {
            _damageRequirement = ((global::Assets.Core.Models.Builder.Building.IFurnitureBuilding)Building).FurnitureDescription.DamageRequirement;
            _arguments = new global::Assets.Core.Models.Arguments.Arguments();
            _arguments.Set<global::Assets.Core.Models.Entity.IEntity>("location", BuilderController.LocationModel);
        }

        // PORTED_RVA: 0x4c2859c
        protected override void OnDestroyGameObject()
        {
        }

        // PORTED_RVA: 0x4c285a0
        public override void Dispose()
        {
            _isInitialized = false;
            base.Dispose();
            OnDestroyObject?.Invoke(this);
        }

        // PORTED_RVA: 0x4c285dc
        public virtual bool CheckUse(global::Assets.Core.Models.Characters.CharacterModel model = default)
        {
            if (!IsSiege)
            {
                if (Building.IsBroken)
                {
                    return true;
                }

                if (!IsSiege)
                {
                    return false;
                }
            }

            return _damageRequirement.Check(Building, _arguments);
        }

        // PORTED_RVA: 0x4c28730
        public DecorationStructureController()
        {
        }
    }
}
