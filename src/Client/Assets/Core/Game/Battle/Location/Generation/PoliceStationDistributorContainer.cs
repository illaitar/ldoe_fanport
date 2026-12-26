// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.PoliceStationDistributorContainer
namespace Assets.Core.Game.Battle.Location.Generation
{
    public class PoliceStationDistributorContainer : global::Assets.Core.Game.Battle.Location.Generation.LocationChestContainer
    {
        public global::UnityEngine.GameObject BrokenGO;
        public global::UnityEngine.GameObject RepairedGO;
        [global::UnityEngine.SpaceAttribute]
        public global::UnityEngine.GameObject LootBoxGO;
        [global::UnityEngine.SpaceAttribute]
        public global::Assets.Core.Any.Tween.LineAnimation LootObjectMoveAnimation;
        [global::UnityEngine.SpaceAttribute]
        [global::UnityEngine.HeaderAttribute("Reward Box")]
        public global::UnityEngine.MeshFilter BoxMeshFilter;
        public global::System.Collections.Generic.List<global::UnityEngine.Mesh> Meshes;
        public global::UnityEngine.GameObject DisabledScreen;

        // PORTED_RVA: 0x4ad764c
        public PoliceStationDistributorContainer()
        {
        }
    }
}
