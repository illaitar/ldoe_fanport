// PORTED_CLASS: Assets.Core.Game.Battle.Builder.JunkStructureController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Builder
{
    public class JunkStructureController : global::Assets.Core.Game.Battle.Builder.BuilderStructureControllerBase, global::Assets.Core.Game.Battle.Target.IUseTargetController, global::Assets.Core.Game.Battle.Target.ITargetController, global::Assets.Core.Game.Battle.Target.ILocationObjectTargetController
    {
        private global::Assets.Core.Models.Arguments.Arguments _arguments;

        // PORTED_RVA: 0x4c398b8
        public event global::System.Action<global::Assets.Core.Game.Battle.Target.ITargetController> OnDestroyObject;

        // PORTED_RVA: 0x4c39a18
        public global::Assets.Core.Models.Builder.Building.JunkFurnitureBuilding JunkBuilding { get; private set; }

        // PORTED_RVA: 0x4c39a28
        public global::Assets.Core.Models.Users.LocationObject.ILocationObject LocationObject
        {
            get => Building;
        }

        // PORTED_RVA: 0x4c39a30
        public override global::UnityEngine.Collider UseCollider
        {
            get => Container.UseCollider;
        }

        // PORTED_RVA: 0x4c39a48
        public float Radius
        {
            get => Container.UseCollider.radius;
        }

        // PORTED_RVA: 0x4c39a6c
        public string ControllerTag
        {
            get => "disassemble_building";
        }

        // PORTED_RVA: 0x4c39aac
        public bool IsInitialized { get; private set; }

        // PORTED_RVA: 0x4c39abc
        public global::UnityEngine.Transform Transform
        {
            get => Container.UseTransform;
        }

        // PORTED_RVA: 0x4c39ad4
        public global::UnityEngine.Collider Collider
        {
            get => Container.Collider;
        }

        // PORTED_RVA: 0x4c39aec
        protected override void OnInit()
        {
            base.OnInit();
            _arguments = new global::Assets.Core.Models.Arguments.Arguments();
            _arguments.AddEntity("location", BattleController.Location);
            IsInitialized = true;
        }

        // PORTED_RVA: 0x4c39ba0
        protected override void OnAttach()
        {
            JunkBuilding = (global::Assets.Core.Models.Builder.Building.JunkFurnitureBuilding)Building;
        }

        // PORTED_RVA: 0x4c39c28
        protected override void OnDestroyGameObject()
        {
            OnDestroyObject?.Invoke(this);
        }

        // PORTED_RVA: 0x4c39c48
        public bool CheckUse(global::Assets.Core.Models.Characters.CharacterModel model = default)
        {
            return !BattleController.Location.CheckTrigger("siege");
        }

        // PORTED_RVA: 0x4c39cb0
        public void Remove()
        {
            _ = BuilderController.FurnitureDestroyInModel(new global::Assets.Core.Game.Battle.Builder.BuilderCellCoords(Building.X, Building.Y), false, true);
        }

        // PORTED_RVA: 0x4c39e38
        public override void Dispose()
        {
            base.Dispose();
            OnDestroyObject?.Invoke(this);
        }

        // PORTED_RVA: 0x4c39e70
        public JunkStructureController()
        {
        }
    }
}
