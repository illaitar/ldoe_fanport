// PORTED_CLASS: Client.Game.Features.WeaponWardrobe.WeaponWardrobeTabGroupContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Client.Game.Features.WeaponWardrobe
{
    public class WeaponWardrobeTabGroupContainer : global::UnityEngine.MonoBehaviour
    {
        [field: global::UnityEngine.SerializeField]
        public global::UnityEngine.GameObject Root { get; private set; }
        [field: global::UnityEngine.SerializeField]
        public global::UnityEngine.UI.Button Button { get; private set; }
        [field: global::UnityEngine.SerializeField]
        public global::Assets.Core.Game.UI.State.StateElementBase ActiveState { get; private set; }
        [field: global::UnityEngine.SerializeField]
        public global::Assets.Core.Game.UI.State.StateElementBase HasTypeState { get; private set; }
        [field: global::UnityEngine.SerializeField]
        public global::TMPro.CustomText Count { get; private set; }
        [field: global::UnityEngine.SerializeField]
        public global::UnityEngine.GameObject ScrollGO { get; private set; }
        [field: global::UnityEngine.SerializeField]
        public global::UnityEngine.Transform CellsRoot { get; private set; }
        [field: global::UnityEngine.SerializeField]
        public global::UnityEngine.UI.Image GroupTypeIcon { get; private set; }

        // PORTED_RVA: 0x511b894
        public WeaponWardrobeTabGroupContainer()
        {
        }
    }
}
