// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.Buffs.BuffCellContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Gui.MainUI.Buffs
{
    public class BuffCellContainer : global::UnityEngine.MonoBehaviour
    {
        [global::UnityEngine.SerializeField]
        private global::Assets.Core.Game.UI.State.StateGroup _stateGroup;
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.UI.Image _bar;
        [global::UnityEngine.SerializeField]
        private global::TMPro.CustomText _amount;
        [global::UnityEngine.SerializeField]
        private global::Assets.Core.Game.UI.State.StateGameObject _amountState;
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.UI.Button _clickButton;

        // PORTED_RVA: 0x4cfb7e4
        public global::Assets.Core.Game.UI.State.StateGroup StateGroup => _stateGroup;

        // PORTED_RVA: 0x4cfb7ec
        public global::UnityEngine.UI.Image Bar => _bar;

        // PORTED_RVA: 0x4cfb7f4
        public global::TMPro.CustomText Amount => _amount;

        // PORTED_RVA: 0x4cfb7fc
        public global::Assets.Core.Game.UI.State.StateGameObject AmountState => _amountState;

        // PORTED_RVA: 0x4cfb804
        public global::UnityEngine.UI.Button ClickButton => _clickButton;

        // PORTED_RVA: 0x4cfb80c
        public BuffCellContainer()
        {
        }
    }
}
