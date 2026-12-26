// PORTED_CLASS: Assets.Core.Game.Dialogs.EpicPerksAndAntiThreats.EpicPerksAndAntiThreatsDialogContainer
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.EpicPerksAndAntiThreats
{
    public class EpicPerksAndAntiThreatsDialogContainer : MonoBehaviour
    {
        public GameObject Root;
        public Button CloseButton;
        [Space]
        public PerksListingController PerksListingController;
        public SlotsPanelController SlotsPanelController;

        // PORTED_RVA: 0x51edf94
        public EpicPerksAndAntiThreatsDialogContainer()
        {
        }
    }
}
