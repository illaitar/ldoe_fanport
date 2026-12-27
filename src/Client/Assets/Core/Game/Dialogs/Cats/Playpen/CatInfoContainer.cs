// PORTED_CLASS: Assets.Core.Game.Dialogs.Cats.Playpen.CatInfoContainer
using System.Collections.Generic;
using Assets.Core.Game.Dialogs.Cats.NewKitten;
using Assets.Core.Game.Dialogs.Coop.Start;
using Assets.Core.Game.UI.State;
using Assets.Core.UI.Common.RawImageModel;
using Assets.Core.UI.Common.TimerView.View;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.Cats.Playpen
{
    public class CatInfoContainer : MonoBehaviour
    {
        // PORTED_RVA: 0x527f730, 0x527f738
        [field: SerializeField]
        public CustomText Name { get; private set; }

        // PORTED_RVA: 0x527f740, 0x527f748
        [field: SerializeField]
        public CustomText ExperienceString { get; private set; }

        // PORTED_RVA: 0x527f750, 0x527f758
        [field: SerializeField]
        public StateElementBase RankState { get; private set; }

        // PORTED_RVA: 0x527f760, 0x527f768
        [field: SerializeField]
        public Transform CatPreviewRoot { get; private set; }

        // PORTED_RVA: 0x527f770, 0x527f778
        [field: SerializeField]
        public RawImageModelContainer ModelRenderer { get; private set; }

        // PORTED_RVA: 0x527f780, 0x527f788
        [field: SerializeField]
        public StateElementBase GenderState { get; private set; }

        // PORTED_RVA: 0x527f790, 0x527f798
        [field: SerializeField]
        public StateElementBase CatState { get; private set; }

        // PORTED_RVA: 0x527f7a0, 0x527f7a8
        [field: SerializeField]
        public StateElementBase KittenState { get; private set; }

        // PORTED_RVA: 0x527f7b0, 0x527f7b8
        [field: SerializeField]
        public TimerView TimerView { get; private set; }

        // PORTED_RVA: 0x527f7c0, 0x527f7c8
        [field: SerializeField]
        public List<CatRewardItemContainer> RewardsList { get; private set; }

        // PORTED_RVA: 0x527f7d0, 0x527f7d8
        [field: SerializeField]
        public StateElementBase CatStatusInfoPanelState { get; private set; }

        // PORTED_RVA: 0x527f7e0, 0x527f7e8
        [field: SerializeField]
        public Button GrowButton { get; private set; }

        // PORTED_RVA: 0x527f7f0, 0x527f7f8
        [field: SerializeField]
        public Button SkipButton { get; private set; }

        // PORTED_RVA: 0x527f800, 0x527f808
        [field: SerializeField]
        public Button RewardsInfoButton { get; private set; }

        // PORTED_RVA: 0x527f810, 0x527f818
        [field: SerializeField]
        public StateElementBase RewardsInfoButtonState { get; private set; }

        // PORTED_RVA: 0x527f820, 0x527f828
        [field: SerializeField]
        public CustomText SkipButtonPrice { get; private set; }

        // PORTED_RVA: 0x527f830, 0x527f838
        [field: SerializeField]
        public AdsButtonContainer AdsButtonContainer { get; private set; }

        // PORTED_RVA: 0x527f840, 0x527f848
        [field: SerializeField]
        public Button FeedButton { get; private set; }

        // PORTED_RVA: 0x527f850, 0x527f858
        [field: SerializeField]
        public Button OptionsButton { get; private set; }

        // PORTED_RVA: 0x527f860, 0x527f868
        [field: SerializeField]
        public CoopPlayerOptionsContainer OptionsContainer { get; private set; }

        // PORTED_RVA: 0x527f870
        public CatInfoContainer()
        {
        }
    }
}
