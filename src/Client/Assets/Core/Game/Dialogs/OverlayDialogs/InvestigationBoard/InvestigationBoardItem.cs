// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.InvestigationBoard.InvestigationBoardItem
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Extensions;
using Assets.Core.Manager;
using Assets.Core.Models.Arguments;
using UnityEngine;
using UnityEngine.UI;
using Extensions;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.InvestigationBoard
{
    public abstract class InvestigationBoardItem : IInvestigationBoardItem
    {
        protected readonly InvestigationCardContainer _cardContainer;
        protected InvestigationBoardItemContainer _itemContainer;
        private readonly Vector3 _selectedScale = Vector3.one;
        private readonly Vector3 _defaultScale = new Vector3(0.96f, 0.96f, 0.96f);
        private bool _wasSelected;

        // PORTED_RVA: 0x4f88428
        public InvestigationBoardItemContainer ItemContainer => _itemContainer;

        // PORTED_RVA: 0x4f834ec
        protected InvestigationBoardItem(InvestigationCardContainer cardContainer, InvestigationBoardItemContainer itemContainer)
        {
            _cardContainer = cardContainer;
            _itemContainer = itemContainer;
        }

        // PORTED_RVA: 0x4f88430
        public void UpdateSelection(IInvestigationBoardItem currentSelection)
        {
            bool isSelected = currentSelection == this;
            UpdateBoardItemView(isSelected);
            if (isSelected)
            {
                if (!_wasSelected)
                {
                    OnItemSelect();
                    _wasSelected = true;
                }
            }
            else
            {
                _wasSelected = false;
            }
        }

        // PORTED_RVA: 0x4f88490
        public void SetupView()
        {
            _itemContainer.Root.SetSafeActive(true);
            _itemContainer.SelectedState.State = 1;
            SetupBoardItemView();
        }

        // PORTED_RVA: 0x4f81dc8
        protected void UpdateCardLockedView(bool isLocked)
        {
            foreach (GameObject availableObject in _cardContainer.AvailableObjects)
            {
                availableObject.SetSafeActive(!isLocked);
            }

            foreach (GameObject unavailableObject in _cardContainer.UnavailableObjects)
            {
                unavailableObject.SetSafeActive(isLocked);
            }
        }

        // PORTED_RVA: 0x4f83b40
        protected void UpdateRewardView(GameManager manager, RewardedInvestigationItemViewDescription viewDescription)
        {
            _cardContainer.ExperiencePointsIsColoredState.State = viewDescription.IsExperiencePointsRewardColored ? 1 : 0;
            _cardContainer.BattlePassPointsIsColoredState.State = viewDescription.IsBattlePassPointsRewardColored ? 1 : 0;
            double expAmount = viewDescription.ExperiencePointsRewardAmount.Generate(manager.Player, GetArgs(manager));
            _cardContainer.ExperienceAmountText.text = string.Format("{0: 0}", expAmount);
            double bpAmount = viewDescription.BattlePassPointsRewardAmount.Generate(manager.Player, GetArgs(manager));
            _cardContainer.BattlePassAmountText.text = string.Format("{0: 0}", bpAmount);

            DrawPointsIcon(manager, _cardContainer.BattlePassAmountColoredIcon, _cardContainer.BattlePassAmountIcon, viewDescription.BattlePassPointsRewardIcon, viewDescription.IsBattlePassPointsRewardColored);
            DrawPointsIcon(manager, _cardContainer.ExperienceAmountColoredIcon, _cardContainer.ExperienceAmountIcon, viewDescription.ExperiencePointsRewardIcon, viewDescription.IsExperiencePointsRewardColored);

            int index = 0;
            foreach (string icon in viewDescription.RewardItemIcons)
            {
                _cardContainer.RewardStates[index].State = 0;
                _cardContainer.RewardImages[index].sprite = manager.LoadManager.GetSprite(icon);
                index++;
            }

            while (index < _cardContainer.RewardImages.Count)
            {
                _cardContainer.RewardStates[index].State = 1;
                index++;
            }
        }

        // PORTED_RVA: 0x4f884e8
        private void DrawPointsIcon(GameManager manager, Image colored, Image simple, string iconId, bool isColored)
        {
            Image target = isColored ? colored : simple;
            target.sprite = manager.LoadManager.GetSprite(iconId);
        }

        // PORTED_RVA: 0x4f84734
        protected virtual void UpdateBoardItemView(bool isSelected)
        {
            _itemContainer.gameObject.transform.localScale = isSelected ? _selectedScale : _defaultScale;
            _itemContainer.SelectedState.State = isSelected ? 0 : 1;
        }

        // PORTED_RVA: 0x4f82f28
        protected static Arguments GetArgs(GameManager manager)
        {
            Arguments args = new Arguments();
            args.AddEntity("player", manager.Player);
            args.AddEntity("location", manager.LocationsManager.Current);
            return args;
        }

        // PORTED_RVA: 0x4f81ea0
        protected void PlaySound(GameManager manager, string sound)
        {
            manager.SoundManager.PlaySound(sound);
        }

        protected abstract void OnItemSelect();

        protected abstract void SetupBoardItemView();
    }
}
