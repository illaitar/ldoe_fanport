// PORTED_CLASS: Assets.Core.Game.Battle.Builder.BuildingStructureController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Builder
{
    public class BuildingStructureController : global::Assets.Core.Game.Battle.Builder.BuilderStructureControllerBase
    {
        protected global::Assets.Core.Models.Builder.Building.IGradableBuilding GradableBuilding;

        // PORTED_RVA: 0x4c1e75c
        public override global::Assets.Core.Models.Builder.Building.Views.StructureView GetNextStructureView()
        {
            global::Assets.Core.Models.Builder.Grade.IGradeDescription nextGradeDescription = GradableBuilding.NextGradeDescription;
            if (nextGradeDescription == null)
            {
                return null;
            }

            return Manager.References.GradesViews[nextGradeDescription.Id];
        }

        // PORTED_RVA: 0x4c1e8c4
        public override global::Assets.Core.Models.Builder.Building.Views.StructureView GetCurrentStructureView()
        {
            global::Assets.Core.Models.Builder.Grade.IGradeDescription currentGradeDescription = GradableBuilding.CurrentGradeDescription;
            if (currentGradeDescription == null)
            {
                return null;
            }

            return Manager.References.GradesViews[currentGradeDescription.Id];
        }

        // PORTED_RVA: 0x4c1ea28
        protected override void OnAttach()
        {
            GradableBuilding = (global::Assets.Core.Models.Builder.Building.IGradableBuilding)Building;
        }

        // PORTED_RVA: 0x4c1eac4
        protected override void OnDestroyGameObject()
        {
        }

        // PORTED_RVA: 0x4c1eac8
        public BuildingStructureController()
        {
        }
    }
}
