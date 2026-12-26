// PORTED_CLASS: Assets.Core.Game.Battle.Equipment.BowContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Equipment
{
    public class BowContainer : global::Assets.Core.Game.Battle.Equipment.WeaponContainer
    {
        public global::UnityEngine.Transform QuiverTransform;
        public global::Assets.Core.Any.FollowObject FollowObject;
        [global::UnityEngine.SpaceAttribute]
        public global::UnityEngine.GameObject MaxArrows;
        public global::UnityEngine.GameObject HalfArrows;
        public global::UnityEngine.GameObject MinArrows;
        [global::UnityEngine.HeaderAttribute("Decoration View Parameters")]
        public global::UnityEngine.Vector3 QuiverOffset;
        public global::UnityEngine.Vector3 QuiverRotation;

        // PORTED_RVA: 0x4aa5724
        public BowContainer()
        {
        }
    }
}
