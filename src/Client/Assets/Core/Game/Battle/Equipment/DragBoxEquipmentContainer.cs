// PORTED_CLASS: Assets.Core.Game.Battle.Equipment.DragBoxEquipmentContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Equipment
{
    public class DragBoxEquipmentContainer : global::UnityEngine.MonoBehaviour
    {
        public global::UnityEngine.GameObject GameObject;
        public global::UnityEngine.Transform Transform;
        [global::UnityEngine.SpaceAttribute]
        public global::UnityEngine.GameObject NormalGo;
        public global::UnityEngine.GameObject InfectionGo;
        [global::UnityEngine.SpaceAttribute]
        public global::UnityEngine.Transform LeftHandIkTransform;
        public global::UnityEngine.Transform SawAnchorTransform;
        [global::UnityEngine.SpaceAttribute]
        public global::UnityEngine.Animator Animator;
        public global::System.Collections.Generic.List<global::Assets.Core.Game.Battle.Equipment.DragBoxExtensionComponent> ExtensionComponents;

        // PORTED_RVA: 0x4aa640c
        public DragBoxEquipmentContainer()
        {
        }
    }
}
