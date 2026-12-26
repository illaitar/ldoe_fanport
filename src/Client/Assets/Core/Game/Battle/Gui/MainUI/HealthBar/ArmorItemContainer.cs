// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.HealthBar.ArmorItemContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Gui.MainUI.HealthBar
{
    public class ArmorItemContainer : global::UnityEngine.MonoBehaviour
    {
        // PORTED_RVA: 0x4cd7098
        [field: global::UnityEngine.SerializeField]
        public global::Assets.Core.Game.UI.State.StateElementBase ElementalArmorEquippedState { get; private set; }

        // PORTED_RVA: 0x4cd70a8
        [field: global::UnityEngine.SerializeField]
        public global::Assets.Core.Game.UI.State.StateElementBase ElementalArmorEnabledState { get; private set; }

        // PORTED_RVA: 0x4cd70b8
        [field: global::UnityEngine.SerializeField]
        public global::UnityEngine.UI.Image ElementalArmorTypeIcon { get; private set; }

        // PORTED_RVA: 0x4cd70c8
        [field: global::UnityEngine.SerializeField]
        public global::UnityEngine.UI.Graphic ElementalArmorBackground { get; private set; }

        // PORTED_RVA: 0x4cd70d8
        [field: global::UnityEngine.SerializeField]
        public global::UnityEngine.UI.Graphic ElementalArmorDisabledCrossIcon { get; private set; }

        // PORTED_RVA: 0x4cd70e8
        public ArmorItemContainer()
        {
        }
    }
}
