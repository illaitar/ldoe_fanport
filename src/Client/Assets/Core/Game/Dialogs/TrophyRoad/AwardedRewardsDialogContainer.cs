// PORTED_CLASS: Assets.Core.Game.Dialogs.TrophyRoad.AwardedRewardsDialogContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.UI.State;
using I2.Loc;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.TrophyRoad
{
    public class AwardedRewardsDialogContainer : MonoBehaviour
    {
        // PORTED_RVA: 0x4ded08c
        // PORTED_RVA: 0x4ded094
        [field: SerializeField]
        public Localize HeaderCaption { get; private set; }

        // PORTED_RVA: 0x4ded09c
        // PORTED_RVA: 0x4ded0a4
        [field: SerializeField]
        public Localize InboxTip { get; private set; }

        // PORTED_RVA: 0x4ded0ac
        // PORTED_RVA: 0x4ded0b4
        [field: SerializeField]
        public Transform RewardsRoot { get; private set; }

        // PORTED_RVA: 0x4ded0bc
        // PORTED_RVA: 0x4ded0c4
        [field: SerializeField]
        public StateRectTransform RewardsState { get; private set; }

        // PORTED_RVA: 0x4ded0cc
        public AwardedRewardsDialogContainer()
        {
        }
    }
}
