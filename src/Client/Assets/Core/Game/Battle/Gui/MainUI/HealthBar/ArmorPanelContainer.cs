// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.HealthBar.ArmorPanelContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Gui.MainUI.HealthBar
{
    public class ArmorPanelContainer : global::UnityEngine.MonoBehaviour
    {
        // PORTED_RVA: 0x4cd70f0
        [field: global::UnityEngine.SerializeField]
        public global::System.Collections.Generic.List<global::Assets.Core.Game.Battle.Gui.MainUI.HealthBar.ArmorItemContainer> ArmorItems { get; private set; }

        // PORTED_RVA: 0x4cd7100
        [field: global::UnityEngine.SerializeField]
        public global::UnityEngine.UI.Graphic FrameGraphic { get; private set; }

        // PORTED_RVA: 0x4cd7110
        [field: global::UnityEngine.SerializeField]
        public global::Assets.Core.Game.UI.State.StateElementBase FrameState { get; private set; }

        // PORTED_RVA: 0x4cd7120
        public ArmorPanelContainer()
        {
        }
    }
}
