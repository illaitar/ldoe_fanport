// PORTED_CLASS: Assets.Core.Game.Battle.Equipment.DragBoxInfectionContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Equipment
{
    public class DragBoxInfectionContainer : global::UnityEngine.MonoBehaviour
    {
        public global::UnityEngine.GameObject GameObject;
        public global::UnityEngine.Transform Transform;
        [global::UnityEngine.SpaceAttribute]
        public global::UnityEngine.Transform InitBoxPlacer;
        [global::UnityEngine.SpaceAttribute]
        public global::UnityEngine.GameObject Mesh;
        public global::UnityEngine.MeshRenderer BottomCreep;
        public global::UnityEngine.MeshRenderer TopCreep;
        public global::UnityEngine.AnimationCurve OffsetCurve = global::UnityEngine.AnimationCurve.EaseInOut(0f, -1f, 1f, 0f);
        public global::UnityEngine.AnimationCurve OffsetCurve2 = global::UnityEngine.AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);
        public global::UnityEngine.AnimationCurve OpacityCurve = global::UnityEngine.AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

        // PORTED_RVA: 0x4aa77e8
        public DragBoxInfectionContainer()
        {
        }
    }
}
