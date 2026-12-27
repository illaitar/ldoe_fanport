// PORTED_CLASS: Assets.Core.Game.Dialogs.Cats.Feeding.KittenFeedingDialogContainer
using System.Collections.Generic;
using Assets.Core.Game.Dialogs.Inventory.HardMode;
using Assets.Core.Game.UI.State;
using Assets.Core.Models.Cats;
using Assets.Core.UI.Common.TimerView.View;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.Cats.Feeding
{
    public class KittenFeedingDialogContainer : MonoBehaviour
    {
        // PORTED_RVA: 0x528da68, 0x528da70
        [field: SerializeField]
        public GameObject Root { get; private set; }

        // PORTED_RVA: 0x528da78, 0x528da80
        [field: SerializeField]
        public StackDropController StackDropController { get; private set; }

        // PORTED_RVA: 0x528da88, 0x528da90
        [field: SerializeField]
        [field: Space]
        public Button AutoFillButton { get; private set; }

        // PORTED_RVA: 0x528da98, 0x528daa0
        [field: SerializeField]
        public StateElementBase GrowState { get; private set; }

        // PORTED_RVA: 0x528daa8, 0x528dab0
        [field: SerializeField]
        [field: Space]
        public Image KittenImage { get; private set; }

        // PORTED_RVA: 0x528dab8, 0x528dac0
        [field: SerializeField]
        public Image KittenColor { get; private set; }

        // PORTED_RVA: 0x528dac8, 0x528dad0
        [field: SerializeField]
        public Image KittenCollar { get; private set; }

        // PORTED_RVA: 0x528dad8, 0x528dae0
        [field: SerializeField]
        public StateRectTransform KittenCollarState { get; private set; }

        // PORTED_RVA: 0x528dae8, 0x528daf0
        [field: SerializeField]
        [field: Space]
        public StateElementBase RankState { get; private set; }

        // PORTED_RVA: 0x528daf8, 0x528db00
        [field: SerializeField]
        public StateElementBase GenderState { get; private set; }

        // PORTED_RVA: 0x528db08, 0x528db10
        [field: SerializeField]
        public CustomText Name { get; private set; }

        // PORTED_RVA: 0x528db18, 0x528db20
        [field: SerializeField]
        public CustomText ExperienceText { get; private set; }

        // PORTED_RVA: 0x528db28, 0x528db30
        [field: SerializeField]
        [field: Space]
        public StateElementBase TimerState { get; private set; }

        // PORTED_RVA: 0x528db38, 0x528db40
        [field: SerializeField]
        public TimerView TimerView { get; private set; }

        // PORTED_RVA: 0x528db48, 0x528db50
        [field: SerializeField]
        [field: Space]
        public List<Image> FeedImageList { get; private set; }

        // PORTED_RVA: 0x528db58, 0x528db60
        [field: SerializeField]
        [field: Space]
        public Button InfoButton { get; private set; }

        // PORTED_RVA: 0x528dbdc
        public KittenFeedingDialogContainer()
        {
        }

        // PORTED_RVA: 0x528db68
        public void SetCatIcon(CatIconInfo catIconInfo)
        {
            KittenImage.sprite = catIconInfo.Icon;
            KittenColor.sprite = catIconInfo.ColorIcon;
            KittenCollar.sprite = catIconInfo.CollarIcon;
            KittenCollarState.State = catIconInfo.CollarPositionState;
        }
    }
}
