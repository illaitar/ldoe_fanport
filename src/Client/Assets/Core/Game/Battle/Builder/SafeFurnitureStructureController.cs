// PORTED_CLASS: Assets.Core.Game.Battle.Builder.SafeFurnitureStructureController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Builder
{
    public class SafeFurnitureStructureController : global::Assets.Core.Game.Battle.Builder.BuilderChestController
    {
        private global::Assets.Core.Models.Builder.Building.SafeContainerFurnitureBuilding _safe;

        // PORTED_RVA: 0x4c46b58
        public override string ControllerTag
        {
            get => "safe";
        }

        // PORTED_RVA: 0x4c46b98
        protected override global::UnityEngine.Vector3 LidClosedRotation
        {
            get => new global::UnityEngine.Vector3(-90f, 0f, 0f);
        }

        // PORTED_RVA: 0x4c46bac
        protected override void UpdateChestIcon()
        {
        }

        // PORTED_RVA: 0x4c46bb0
        public SafeFurnitureStructureController()
        {
        }
    }
}
