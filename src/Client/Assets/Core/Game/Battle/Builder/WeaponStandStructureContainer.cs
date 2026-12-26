// PORTED_CLASS: Assets.Core.Game.Battle.Builder.WeaponStandStructureContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Builder
{
    public class WeaponStandStructureContainer : global::Assets.Core.Game.Battle.Builder.WorkbenchStructureContainer
    {
        public global::System.Collections.Generic.List<global::Assets.Core.Game.Battle.Builder.WeaponStandPlacerController> Placers;
        public global::UnityEngine.Material EmissionMaterial;

        // PORTED_RVA: 0x4c56880
        public WeaponStandStructureContainer()
        {
        }
    }
}
