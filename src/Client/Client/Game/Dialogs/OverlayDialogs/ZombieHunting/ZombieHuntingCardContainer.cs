// PORTED_CLASS: Client.Game.Dialogs.OverlayDialogs.ZombieHunting.ZombieHuntingCardContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Game.Dialogs.Midseasons;
using Assets.Core.Game.Shop.RewardInfo;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Client.Game.Dialogs.OverlayDialogs.ZombieHunting
{
    public class ZombieHuntingCardContainer : MonoBehaviour
    {
        // PORTED_RVA: 0x512191c
        // PORTED_RVA: 0x5121924
        [field: SerializeField]
        public CustomText Title { get; private set; }

        // PORTED_RVA: 0x512192c
        // PORTED_RVA: 0x5121934
        [field: SerializeField]
        public Image Image { get; private set; }

        // PORTED_RVA: 0x512193c
        // PORTED_RVA: 0x5121944
        [field: SerializeField]
        public List<Button> AllPossibleRewardsDialogButtons { get; private set; }

        // PORTED_RVA: 0x512194c
        // PORTED_RVA: 0x5121954
        [field: SerializeField]
        public CustomText AdditionalCountPossibleRewardsText { get; private set; }

        // PORTED_RVA: 0x512195c
        // PORTED_RVA: 0x5121964
        [field: SerializeField]
        public List<RewardCell> PossibleRewards { get; private set; }

        // PORTED_RVA: 0x512196c
        // PORTED_RVA: 0x5121974
        [field: SerializeField]
        public MidSeasonBestRewardContainer SpecialReward { get; private set; }

        // PORTED_RVA: 0x512197c
        // PORTED_RVA: 0x5121984
        [field: SerializeField]
        public Button OpenOneGachaButton { get; private set; }

        // PORTED_RVA: 0x512198c
        // PORTED_RVA: 0x5121994
        [field: SerializeField]
        public Button OpenMultipleGachasButton { get; private set; }

        // PORTED_RVA: 0x512199c
        // PORTED_RVA: 0x51219a4
        [field: SerializeField]
        public CustomText OpenOneGachaButtonCount { get; private set; }

        // PORTED_RVA: 0x51219ac
        // PORTED_RVA: 0x51219b4
        [field: SerializeField]
        public CustomText OpenMultipleGachasButtonCount { get; private set; }

        // PORTED_RVA: 0x51219bc
        // PORTED_RVA: 0x51219c4
        [field: SerializeField]
        public CustomText OpenOneGachaButtonPrice { get; private set; }

        // PORTED_RVA: 0x51219cc
        // PORTED_RVA: 0x51219d4
        [field: SerializeField]
        public CustomText OpenMultipleGachasButtonPrice { get; private set; }

        // PORTED_RVA: 0x51219dc
        // PORTED_RVA: 0x51219e4
        [field: SerializeField]
        public Image OpenOneGachaButtonIcon { get; private set; }

        // PORTED_RVA: 0x51219ec
        // PORTED_RVA: 0x51219f4
        [field: SerializeField]
        public Image OpenMultipleGachasButtonIcon { get; private set; }

        // PORTED_RVA: 0x51219fc
        public ZombieHuntingCardContainer()
        {
        }
    }
}
