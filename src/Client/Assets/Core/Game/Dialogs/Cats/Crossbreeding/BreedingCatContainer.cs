// PORTED_CLASS: Assets.Core.Game.Dialogs.Cats.Crossbreeding.BreedingCatContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Game.UI.State;
using Assets.Core.UI.Common.TogglePair;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.Cats.Crossbreeding
{
    public class BreedingCatContainer : MonoBehaviour
    {
        // PORTED_RVA: 0x528e2dc
        // PORTED_RVA: 0x528e2e4
        [field: SerializeField]
        public StateElementBase ShopButtonState { get; private set; }
        // PORTED_RVA: 0x528e2ec
        // PORTED_RVA: 0x528e2f4
        [field: SerializeField]
        public StateElementBase ReadyToBreedPanelState { get; private set; }
        // PORTED_RVA: 0x528e2fc
        // PORTED_RVA: 0x528e304
        [field: SerializeField]
        public List<StateElementBase> MaleCatToggleStates { get; private set; }
        // PORTED_RVA: 0x528e30c
        // PORTED_RVA: 0x528e314
        [field: SerializeField]
        public List<StateElementBase> FemaleCatToggleStates { get; private set; }
        // PORTED_RVA: 0x528e31c
        // PORTED_RVA: 0x528e324
        [field: SerializeField]
        public List<TogglePairView> RewardsTogglePairsList { get; private set; }
        // PORTED_RVA: 0x528e32c
        // PORTED_RVA: 0x528e334
        [field: SerializeField]
        public TogglePairView AppearanceTogglePairs { get; private set; }
        // PORTED_RVA: 0x528e33c
        // PORTED_RVA: 0x528e344
        [field: SerializeField]
        public StateElementBase ProgressBarState { get; private set; }
        // PORTED_RVA: 0x528e34c
        // PORTED_RVA: 0x528e354
        [field: SerializeField]
        public StateElementBase ProgressBarRankState { get; private set; }
        // PORTED_RVA: 0x528e35c
        // PORTED_RVA: 0x528e364
        [field: SerializeField]
        public Image KittenProgressBar { get; private set; }
        // PORTED_RVA: 0x528e36c
        // PORTED_RVA: 0x528e374
        [field: SerializeField]
        public CustomText KittenExperienceText { get; private set; }
        // PORTED_RVA: 0x528e37c
        // PORTED_RVA: 0x528e384
        [field: SerializeField]
        public StateElementBase HeaderHintState { get; private set; }
        // PORTED_RVA: 0x528e38c
        // PORTED_RVA: 0x528e394
        [field: SerializeField]
        public CustomText HeaderHintText { get; private set; }
        // PORTED_RVA: 0x528e39c
        // PORTED_RVA: 0x528e3a4
        [field: SerializeField]
        public Button CrossbreedingButton { get; private set; }

        // PORTED_RVA: 0x528e3ac
        public BreedingCatContainer()
        {
        }
    }
}
