// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.Dpad.TransportControlButtonsContainer
using System.Collections.Generic;
using Assets.Core.Game.Battle.Gui.MainUI.Buttons;
using Assets.Core.Game.UI.State;
using Client.Game.Battle.Gui.MainUI.Dpad;
using UnityEngine;

namespace Assets.Core.Game.Battle.Gui.MainUI.Dpad
{
    public class TransportControlButtonsContainer : MonoBehaviour
    {
        public List<ControlButtonGroup> ButtonsControllers;
        public SpeedLimitController SpeedLimitController;
        public StateGroup State;

        [field: SerializeField]
        public ActiveTransportModuleButtonController ActiveModuleController
        {
            // PORTED_RVA: 0x4cead24
            get;
            // PORTED_RVA: 0x4cead2c
            private set;
        }

        [field: SerializeField]
        public ActiveTransportModuleButtonController TurretModuleController
        {
            // PORTED_RVA: 0x4cead34
            get;
            // PORTED_RVA: 0x4cead3c
            private set;
        }

        [field: SerializeField]
        public ActiveTransportModuleButtonController HarpoonModuleController
        {
            // PORTED_RVA: 0x4cead44
            get;
            // PORTED_RVA: 0x4cead4c
            private set;
        }

        [field: SerializeField]
        public QuickButtonController QuickButtonController
        {
            // PORTED_RVA: 0x4cead54
            get;
            // PORTED_RVA: 0x4cead5c
            private set;
        }

        [field: SerializeField]
        public QuickButtonController SecondQuickButtonController
        {
            // PORTED_RVA: 0x4cead64
            get;
            // PORTED_RVA: 0x4cead6c
            private set;
        }

        // PORTED_RVA: 0x4cead74
        public TransportControlButtonsContainer()
        {
        }
    }
}
