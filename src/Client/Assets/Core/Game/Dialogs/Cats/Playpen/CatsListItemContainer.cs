// PORTED_CLASS: Assets.Core.Game.Dialogs.Cats.Playpen.CatsListItemContainer
using System.Collections.Generic;
using Assets.Core.Game.Dialogs.Cats.NewKitten;
using Assets.Core.Game.UI.State;
using Assets.Core.Models.Cats;
using Assets.Core.UI.Common.TimerView.View;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.Cats.Playpen
{
    public class CatsListItemContainer : MonoBehaviour
    {
        // PORTED_RVA: 0x5287634, 0x528763c
        [field: SerializeField]
        public GameObject Root { get; private set; }

        // PORTED_RVA: 0x5287644, 0x528764c
        [field: SerializeField]
        public CustomText Name { get; private set; }

        // PORTED_RVA: 0x5287654, 0x528765c
        [field: SerializeField]
        public CustomText ExperienceString { get; private set; }

        // PORTED_RVA: 0x5287664, 0x528766c
        [field: SerializeField]
        public StateElementBase RankState { get; private set; }

        // PORTED_RVA: 0x5287674, 0x528767c
        [field: SerializeField]
        public Image Image { get; private set; }

        // PORTED_RVA: 0x5287684, 0x528768c
        [field: SerializeField]
        public Image CatColor { get; private set; }

        // PORTED_RVA: 0x5287694, 0x528769c
        [field: SerializeField]
        public Image CatCollar { get; private set; }

        // PORTED_RVA: 0x52876a4, 0x52876ac
        [field: SerializeField]
        public StateRectTransform CatCollarState { get; private set; }

        // PORTED_RVA: 0x52876b4, 0x52876bc
        [field: SerializeField]
        public StateRectTransform KittenCollarState { get; private set; }

        // PORTED_RVA: 0x52876c4, 0x52876cc
        [field: SerializeField]
        public StateElementBase ActiveState { get; private set; }

        // PORTED_RVA: 0x52876d4, 0x52876dc
        [field: SerializeField]
        public StateElementBase GenderState { get; private set; }

        // PORTED_RVA: 0x52876e4, 0x52876ec
        [field: SerializeField]
        public StateElementBase GrowTimerState { get; private set; }

        // PORTED_RVA: 0x52876f4, 0x52876fc
        [field: SerializeField]
        public StateElementBase CatState { get; private set; }

        // PORTED_RVA: 0x5287704, 0x528770c
        [field: SerializeField]
        public StateElementBase SelectionState { get; private set; }

        // PORTED_RVA: 0x5287714, 0x528771c
        [field: SerializeField]
        public TimerView TimerView { get; private set; }

        // PORTED_RVA: 0x5287724, 0x528772c
        [field: SerializeField]
        public Button SelectButton { get; private set; }

        // PORTED_RVA: 0x5287734, 0x528773c
        [field: SerializeField]
        public List<CatRewardItemContainer> RewardsList { get; private set; }

        // PORTED_RVA: 0x52877c8
        public CatsListItemContainer()
        {
        }

        // PORTED_RVA: 0x5287744
        public void SetCatIcon(CatIconInfo catIconInfo)
        {
            Image.sprite = catIconInfo.Icon;
            CatColor.sprite = catIconInfo.ColorIcon;
            CatCollar.sprite = catIconInfo.CollarIcon;
            if (!catIconInfo.IsKitten)
            {
                CatCollarState.State = catIconInfo.CollarPositionState;
            }
            else
            {
                KittenCollarState.State = catIconInfo.CollarPositionState;
            }
        }
    }
}
