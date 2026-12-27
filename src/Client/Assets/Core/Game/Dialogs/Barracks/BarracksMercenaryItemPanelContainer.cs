// PORTED_CLASS: Assets.Core.Game.Dialogs.Barracks.BarracksMercenaryItemPanelContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Dialogs.Barracks
{
    public class BarracksMercenaryItemPanelContainer : global::UnityEngine.MonoBehaviour
    {
        public global::UnityEngine.UI.Image Icon;
        public global::I2.Loc.Localize NameLabel;
        public global::Assets.Core.Game.UI.State.StateGroup RarityState;
        public global::UnityEngine.UI.Button Button;
        public global::Assets.Core.Game.UI.State.StateGroup StateGroup;
        public global::UnityEngine.GameObject CanUpgradeIcon;
        public global::UnityEngine.GameObject NewIcon;
        [global::UnityEngine.SerializeField]
        private global::Assets.Core.Game.UI.State.StateElementBase _canUpgradeIconState;

        public global::Assets.Core.Game.UI.State.StateElementBase CanUpgradeIconState
        {
            // PORTED_RVA: 0x52ba9c8
            get => _canUpgradeIconState;
        }

        public BarracksMercenaryItemPanelContainer() { }
    }
}
