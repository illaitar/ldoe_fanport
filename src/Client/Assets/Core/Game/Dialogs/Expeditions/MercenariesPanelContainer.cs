// PORTED_CLASS: Assets.Core.Game.Dialogs.Expeditions.MercenariesPanelContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Extensions;

namespace Assets.Core.Game.Dialogs.Expeditions
{
    public class MercenariesPanelContainer : global::UnityEngine.MonoBehaviour
    {
        [global::UnityEngine.SerializeField]
        private global::I2.Loc.Localize _description;
        [global::UnityEngine.SerializeField]
        private global::TMPro.CustomText _currentGs;
        [global::UnityEngine.SerializeField]
        private global::TMPro.CustomText _requiredGs;
        [global::UnityEngine.SpaceAttribute]
        [global::UnityEngine.SerializeField]
        private global::I2.Loc.Localize _transportName;
        [global::UnityEngine.SerializeField]
        private global::Assets.Core.Game.Dialogs.Expeditions.MercenariesTransportViewController _transportViewController;
        [global::UnityEngine.SpaceAttribute]
        [global::UnityEngine.SerializeField]
        private global::System.Collections.Generic.List<global::Assets.Core.Game.Dialogs.Expeditions.MercenarySlotController> _mercenariesSlots;
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.UI.Button _startButton;
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.UI.Button autoTeamButton;
        [global::UnityEngine.SpaceAttribute]
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.GameObject _buffsRoot;
        [global::UnityEngine.SerializeField]
        private global::System.Collections.Generic.List<global::Assets.Core.Game.Dialogs.Expeditions.MercenariesBuffController> _buffs;
        [global::UnityEngine.SpaceAttribute]
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.GameObject _threatsRoot;
        [global::UnityEngine.SerializeField]
        private global::System.Collections.Generic.List<global::Assets.Core.Game.Dialogs.Expeditions.ItemTooltipDrawer> _threatItems;
        // PORTED_RVA: 0x5193598
        public global::Assets.Core.Game.Dialogs.Expeditions.MercenariesTransportViewController TransportViewController => _transportViewController;

        // PORTED_RVA: 0x51935a0
        public global::System.Collections.Generic.List<global::Assets.Core.Game.Dialogs.Expeditions.MercenarySlotController> MercenariesSlots => _mercenariesSlots;

        // PORTED_RVA: 0x51935a8
        public global::UnityEngine.UI.Button StartButton => _startButton;

        // PORTED_RVA: 0x51935b0
        public global::UnityEngine.UI.Button AutoTeamButton => autoTeamButton;

        // PORTED_RVA: 0x51935b8
        public global::UnityEngine.GameObject BuffsRoot => _buffsRoot;

        // PORTED_RVA: 0x51935c0
        public global::System.Collections.Generic.List<global::Assets.Core.Game.Dialogs.Expeditions.MercenariesBuffController> Buffs => _buffs;

        // PORTED_RVA: 0x51935c8
        public global::System.Collections.Generic.List<global::Assets.Core.Game.Dialogs.Expeditions.ItemTooltipDrawer> ThreatItems => _threatItems;

        // PORTED_RVA: 0x5190cf4
        public void SetDescription(string description) => _description.SetTerm(description);

        // PORTED_RVA: 0x5191b9c
        public void SetCurrentGs(string gs) => _currentGs.text = gs;

        // PORTED_RVA: 0x5191484
        public void SetRequiredGs(string gs) => _requiredGs.text = gs;

        // PORTED_RVA: 0x5192178
        public void SetTransportName(string name) => _transportName.SetTerm(name);

        // PORTED_RVA: 0x518c898
        public void SetThreatPanelActive(bool value) => global::Extensions.StringExtensionCanvasExtension.SetSafeActive(_threatsRoot, value);

        // PORTED_RVA: 0x51935d0
        public MercenariesPanelContainer() { }
    }
}
