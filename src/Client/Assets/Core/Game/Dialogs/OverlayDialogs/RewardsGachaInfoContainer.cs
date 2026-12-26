// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.RewardsGachaInfoContainer
using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.OverlayDialogs
{
    public class RewardsGachaInfoContainer : MonoBehaviour
    {
        // PORTED_RVA: 0x4f171e8
        [field: SerializeField]
        public CustomText HeaderCaption { get; private set; }

        // PORTED_RVA: 0x4f171f8
        [field: SerializeField]
        public Localize SubHeaderCaption { get; private set; }

        // PORTED_RVA: 0x4f17208
        [field: SerializeField]
        public Transform RewardsRoot { get; private set; }

        // PORTED_RVA: 0x4f17218
        [field: SerializeField]
        public ScrollRect RewardsScroll { get; private set; }

        // PORTED_RVA: 0x4f17228
        public RewardsGachaInfoContainer()
        {
        }
    }
}
