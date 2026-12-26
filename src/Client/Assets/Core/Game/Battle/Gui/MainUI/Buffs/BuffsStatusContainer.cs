// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.Buffs.BuffsStatusContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Gui.MainUI.Buffs
{
    public class BuffsStatusContainer : global::UnityEngine.MonoBehaviour
    {
        // PORTED_RVA: 0x4cfb8e4
        [field: global::UnityEngine.SerializeField]
        public global::System.Collections.Generic.List<global::Assets.Core.Game.Battle.Gui.MainUI.Buffs.BuffCellController> Cells { get; private set; }

        // PORTED_RVA: 0x4cfb8f4
        [field: global::UnityEngine.SerializeField]
        public global::UnityEngine.GameObject Separator { get; private set; }

        // PORTED_RVA: 0x4cfb904
        public BuffsStatusContainer()
        {
        }
    }
}
