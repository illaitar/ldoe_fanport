// PORTED_CLASS: Assets.Core.Game.Battle.Builder.TrapStructureController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Builder
{
    public class TrapStructureController : global::Assets.Core.Game.Battle.Builder.BuilderStructureControllerBase, global::Assets.Core.Game.Battle.Target.IUseTargetController, global::Assets.Core.Game.Battle.Target.ITargetController, global::Assets.Core.Game.Battle.Target.ILocationObjectTargetController
    {
        private global::Assets.Core.Game.Battle.Builder.TrapStructureContainer _trapStructureContainer;

        // PORTED_RVA: 0x4c4b478
        public event global::System.Action<global::Assets.Core.Game.Battle.Target.ITargetController> OnDestroyObject;

        // PORTED_RVA: 0x4c4b5d8
        public bool IsInitialized { get; private set; }

        // PORTED_RVA: 0x4c4b5e8
        public string ControllerTag
        {
            get
            {
                if (!IsSiege && Building.IsBroken)
                {
                    return "disassemble_building";
                }

                return "furniture";
            }
        }

        // PORTED_RVA: 0x4c4b6cc
        public override global::UnityEngine.Collider UseCollider
        {
            get => Container.UseCollider;
        }

        // PORTED_RVA: 0x4c4b6e4
        public float Radius
        {
            get => Container.UseCollider.radius;
        }

        // PORTED_RVA: 0x4c4b708
        public global::UnityEngine.Transform Transform
        {
            get => Container.Transform;
        }

        // PORTED_RVA: 0x4c4b720
        public global::UnityEngine.Collider Collider
        {
            get => Container.Collider;
        }

        // PORTED_RVA: 0x4c4b738
        public global::Assets.Core.Models.Users.LocationObject.ILocationObject LocationObject
        {
            get => Building;
        }

        // PORTED_RVA: 0x4c4b740
        protected override void OnInit()
        {
            base.OnInit();
            _trapStructureContainer = (global::Assets.Core.Game.Battle.Builder.TrapStructureContainer)Container;
            IsInitialized = true;
        }

        // PORTED_RVA: 0x4c4b80c
        protected override void OnAttach()
        {
            _trapStructureContainer.TrapDamageController.Init(Manager, StructureView, (global::Assets.Core.Models.Builder.Building.TrapFurnitureBuilding)Building, BuilderController);
        }

        // PORTED_RVA: 0x4c4b8a4
        protected override void OnDestroyGameObject()
        {
        }

        // PORTED_RVA: 0x4c4b8a8
        public bool CheckUse(global::Assets.Core.Models.Characters.CharacterModel model = default)
        {
            bool isBroken = Building.IsBroken;
            var description = Manager.References.LocationObjectDescriptions[Building.LocationObjectId];
            var checkers = Manager.References.LocationObjectCheckers;
            foreach (var checkerId in description.UseSelectCheckers)
            {
                if (checkers[checkerId].Check(BattleController.BattleContext, Building, Building, global::Assets.Core.Models.Users.Reasoner.EmptyReasoner.Default))
                {
                    return true;
                }
            }

            return description.UseSelectCheckers.Count == 0 && (isBroken ^ IsSiege);
        }

        // PORTED_RVA: 0x4c4bcc0
        public override void Dispose()
        {
            IsInitialized = false;
            _trapStructureContainer.TrapDamageController.Dispose();
            base.Dispose();
            OnDestroyObject?.Invoke(this);
        }

        // PORTED_RVA: 0x4c4bd20
        public TrapStructureController()
        {
        }
    }
}
