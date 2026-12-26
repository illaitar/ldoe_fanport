// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.Buttons.TransportModuleContainer
using Assets.Core.Game.UI.State;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Battle.Gui.MainUI.Buttons
{
    public class TransportModuleContainer : PushButtonContainer
    {
        [field: SerializeField]
        // PORTED_RVA: 0x4d0e498
        // PORTED_RVA: 0x4d0e4a0
        public Image Image { get; private set; }

        [field: SerializeField]
        // PORTED_RVA: 0x4d0e4a8
        // PORTED_RVA: 0x4d0e4b0
        public Image DurabilitySprite { get; private set; }

        [field: SerializeField]
        // PORTED_RVA: 0x4d0e4b8
        // PORTED_RVA: 0x4d0e4c0
        public StateElementBase LockState { get; private set; }

        [field: SerializeField]
        // PORTED_RVA: 0x4d0e4c8
        // PORTED_RVA: 0x4d0e4d0
        public CustomText LockTipText { get; private set; }

        [field: SerializeField]
        // PORTED_RVA: 0x4d0e4d8
        // PORTED_RVA: 0x4d0e4e0
        public GameObject LockTipGo { get; private set; }

        // PORTED_RVA: 0x4d0e4e8
        public TransportModuleContainer()
        {
        }
    }
}
