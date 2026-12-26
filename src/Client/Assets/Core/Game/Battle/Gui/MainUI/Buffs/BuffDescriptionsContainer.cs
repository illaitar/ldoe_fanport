// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.Buffs.BuffDescriptionsContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Gui.MainUI.Buffs
{
    public class BuffDescriptionsContainer : global::UnityEngine.MonoBehaviour
    {
        // PORTED_RVA: 0x4cfb86c
        [field: global::UnityEngine.SerializeField]
        public global::UnityEngine.RectTransform Root { get; private set; }

        // PORTED_RVA: 0x4cfb87c
        [field: global::UnityEngine.SerializeField]
        public global::Assets.Core.Game.UI.State.StateGroup StateGroup { get; private set; }

        // PORTED_RVA: 0x4cfb88c
        [field: global::UnityEngine.SerializeField]
        public global::Assets.Core.Game.UI.State.StateRectTransform StateRectTransform { get; private set; }

        // PORTED_RVA: 0x4cfb89c
        [field: global::UnityEngine.SerializeField]
        public global::UnityEngine.UI.ScrollRect Scroll { get; private set; }

        // PORTED_RVA: 0x4cfb8ac
        [field: global::UnityEngine.SerializeField]
        public global::Assets.Core.Game.Battle.Gui.MainUI.Buffs.BuffDescriptionCellController CellPrefab { get; private set; }

        // PORTED_RVA: 0x4cfb8bc
        [field: global::UnityEngine.SerializeField]
        public global::UnityEngine.UI.Button Background { get; private set; }

        // PORTED_RVA: 0x4cfb8cc
        [field: global::UnityEngine.SerializeField]
        public float SeparatorGapOffsetX { get; private set; }

        // PORTED_RVA: 0x4cfb8dc
        public BuffDescriptionsContainer()
        {
        }
    }
}
