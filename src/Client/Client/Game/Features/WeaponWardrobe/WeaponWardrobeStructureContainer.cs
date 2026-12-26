// PORTED_CLASS: Client.Game.Features.WeaponWardrobe.WeaponWardrobeStructureContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Client.Game.Features.WeaponWardrobe
{
    public class WeaponWardrobeStructureContainer : global::Assets.Core.Game.Battle.Builder.WorkbenchStructureContainer
    {
        public global::System.Collections.Generic.List<global::Assets.Core.Game.Battle.Builder.WeaponStandPlacerController> Placers;
        public global::UnityEngine.Material EmissionMaterial;

        // PORTED_RVA: 0x511df84
        public WeaponWardrobeStructureContainer()
        {
        }
    }
}
