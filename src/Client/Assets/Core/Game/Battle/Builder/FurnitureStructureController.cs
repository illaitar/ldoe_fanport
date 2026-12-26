// PORTED_CLASS: Assets.Core.Game.Battle.Builder.FurnitureStructureController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Builder
{
    public class FurnitureStructureController : global::Assets.Core.Game.Battle.Builder.BuilderStructureControllerBase, global::Assets.Core.Game.Battle.Target.IUseTargetController, global::Assets.Core.Game.Battle.Target.ITargetController, global::Assets.Core.Game.Battle.Target.ILocationObjectTargetController
    {
        private global::Assets.Core.Models.Arguments.Arguments _arguments;

        // PORTED_RVA: 0x4c38130
        public event global::System.Action<global::Assets.Core.Game.Battle.Target.ITargetController> OnDestroyObject;

        // PORTED_RVA: 0x4c38290
        public global::Assets.Core.Models.Builder.Building.IFurnitureBuilding FurnitureBuilding { get; private set; }

        // PORTED_RVA: 0x4c382a0
        public bool IsInitialized { get; private set; }

        // PORTED_RVA: 0x4c382b0
        public global::Assets.Core.Models.Users.LocationObject.ILocationObject LocationObject
        {
            get => Building;
        }

        // PORTED_RVA: 0x4c382b8
        public override global::UnityEngine.Collider UseCollider
        {
            get => Container.Collider;
        }

        // PORTED_RVA: 0x4c382d0
        public float Radius
        {
            get => Container.UseCollider.radius;
        }

        // PORTED_RVA: 0x4c382f4
        public global::UnityEngine.Transform Transform
        {
            get => Container.UseTransform;
        }

        // PORTED_RVA: 0x4c3830c
        public global::UnityEngine.Collider Collider
        {
            get => Container.Collider;
        }

        // PORTED_RVA: 0x4c38348
        public virtual string ControllerTag
        {
            get
            {
                if (!IsSiege)
                {
                    return Building.IsBroken ? "repair_furniture" : "chest";
                }

                return FurnitureBuilding.FurnitureDescription.DamageRequirement.Check(FurnitureBuilding, _arguments) ? "furniture" : "chest";
            }
        }

        // PORTED_RVA: 0x4c2e4b4
        protected override void OnInit()
        {
            base.OnInit();
            _arguments = new global::Assets.Core.Models.Arguments.Arguments();
            _arguments.AddEntity("location", BuilderController.LocationModel);
            IsInitialized = true;
        }

        // PORTED_RVA: 0x4c2eeb4
        protected override void OnAttach()
        {
            FurnitureBuilding = (global::Assets.Core.Models.Builder.Building.IFurnitureBuilding)Building;
        }

        // PORTED_RVA: 0x4c38324
        protected override void OnDestroyGameObject()
        {
            OnDestroyObject?.Invoke(this);
        }

        // PORTED_RVA: 0x4c2f46c
        public virtual bool CheckUse(global::Assets.Core.Models.Characters.CharacterModel model = default)
        {
            return Building.CheckToSelect(BattleController.BattleContext, Manager.Player.Character);
        }

        // PORTED_RVA: 0x4c38344
        public virtual void UpdateView()
        {
        }

        // PORTED_RVA: 0x4c2e770
        public override void Dispose()
        {
            IsInitialized = false;
            base.Dispose();
            OnDestroyObject?.Invoke(this);
        }

        // PORTED_RVA: 0x4c2f540
        public FurnitureStructureController()
        {
        }
    }
}
