// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.Buffs.BuffDescriptionCellContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Gui.MainUI.Buffs
{
    public class BuffDescriptionCellContainer : global::UnityEngine.MonoBehaviour
    {
        // PORTED_RVA: 0x4cfb814
        [field: global::UnityEngine.SerializeField]
        public global::Assets.Core.UI.Common.TimerView.View.TimerView TimerView { get; private set; }

        // PORTED_RVA: 0x4cfb824
        [field: global::UnityEngine.SerializeField]
        public global::TMPro.CustomText Title { get; private set; }

        // PORTED_RVA: 0x4cfb834
        [field: global::UnityEngine.SerializeField]
        public global::TMPro.CustomText Description { get; private set; }

        // PORTED_RVA: 0x4cfb844
        [field: global::UnityEngine.SerializeField]
        public global::UnityEngine.UI.Image Icon { get; private set; }

        // PORTED_RVA: 0x4cfb854
        [field: global::UnityEngine.SerializeField]
        public global::UnityEngine.UI.Image Arrow { get; private set; }

        // PORTED_RVA: 0x4cfb864
        public BuffDescriptionCellContainer()
        {
        }
    }
}
