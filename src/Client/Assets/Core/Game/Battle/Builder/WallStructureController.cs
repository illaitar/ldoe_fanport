// PORTED_CLASS: Assets.Core.Game.Battle.Builder.WallStructureController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Builder
{
    public class WallStructureController : global::Assets.Core.Game.Battle.Builder.BuildingStructureController, global::Assets.Core.Game.Battle.Target.IUseTargetController, global::Assets.Core.Game.Battle.Target.ITargetController, global::Assets.Core.Game.Battle.Target.ILocationObjectTargetController
    {
        private global::Assets.Core.Game.Battle.Builder.WallStructureContainer _wallStructureContainer;
        private global::Assets.Core.Models.Arguments.Arguments _arguments;

        // PORTED_RVA: 0x4c4fa4c
        public event global::System.Action<global::Assets.Core.Game.Battle.Target.ITargetController> OnDestroyObject;

        // PORTED_RVA: 0x4c4fbac
        public override global::UnityEngine.Collider UseCollider
        {
            get => Container.UseCollider;
        }

        // PORTED_RVA: 0x4c4fbc4
        public float Radius
        {
            get => Container.UseCollider.radius;
        }

        // PORTED_RVA: 0x4c4fbe8
        public global::Assets.Core.Models.Users.LocationObject.ILocationObject LocationObject
        {
            get => Building;
        }

        // PORTED_RVA: 0x4c4fbf0
        public string ControllerTag
        {
            get
            {
                if (GradableBuilding == null)
                {
                    return "default";
                }

                return Building.IsBroken ? "disassemble_building" : "wall";
            }
        }

        // PORTED_RVA: 0x4c4fcec
        public global::UnityEngine.Transform Transform
        {
            get => Container.UseTransform;
        }

        // PORTED_RVA: 0x4c4fd04
        public bool IsInitialized { get; private set; }

        // PORTED_RVA: 0x4c4fd14
        public global::UnityEngine.Collider Collider
        {
            get => Container.Collider;
        }

        // PORTED_RVA: 0x4c4fd2c
        protected override void OnInit()
        {
            base.OnInit();
            _wallStructureContainer = (global::Assets.Core.Game.Battle.Builder.WallStructureContainer)Container;
            _arguments = new global::Assets.Core.Models.Arguments.Arguments();
            _arguments.AddEntity("location", BuilderController.LocationModel);
            IsInitialized = true;
        }

        // PORTED_RVA: 0x4c4fe6c
        public bool CheckUse(global::Assets.Core.Models.Characters.CharacterModel model = default)
        {
            if (GradableBuilding == null)
            {
                return false;
            }

            var location = BuilderController.LocationModel;
            if (location == null)
            {
                return false;
            }

            if (!IsSiege)
            {
                if (!GradableBuilding.IsBroken)
                {
                    return false;
                }

                if (location.BuilderModel.CheckRemoveWall(Manager.Player, GradableBuilding.X, GradableBuilding.Y) != global::Assets.Core.Models.Builder.ECheckBuilding.OK)
                {
                    return false;
                }

                return GradableBuilding.CurrentGradeDescription.DisassembleRequirement.Check(Manager.Player, _arguments);
            }

            return !GradableBuilding.IsBroken && !IsBombed.Value;
        }

        // PORTED_RVA: 0x4c501e0
        protected override void UpdateBrokenState(bool brokenState, bool immediate = false)
        {
            base.UpdateBrokenState(brokenState, immediate);
            if (brokenState && Container.HatchController != null)
            {
                Container.HatchController.Break();
            }

            if (!immediate)
            {
                BuilderController.UpdateWall();
            }
        }

        // PORTED_RVA: 0x4c502b4
        public override void Dispose()
        {
            IsInitialized = false;
            base.Dispose();
            OnDestroyObject?.Invoke(this);
        }

        // PORTED_RVA: 0x4c502f0
        public WallStructureController()
        {
        }
    }
}
