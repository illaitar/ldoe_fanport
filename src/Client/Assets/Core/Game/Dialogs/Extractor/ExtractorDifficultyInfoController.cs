// PORTED_CLASS: Assets.Core.Game.Dialogs.Extractor.ExtractorDifficultyInfoController
using Assets.Core.Any;
using Assets.Core.Game.Dialogs.Inventory;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Game.Shop.RewardInfo;
using Assets.Core.Manager;
using I2.Loc;
using Assets.Core.Models.Extensions;

namespace Assets.Core.Game.Dialogs.Extractor
{
    public class ExtractorDifficultyInfoController : BaseCoreController
    {
        private readonly GameManager _manager;
        private readonly ExtractorDialogDescription _dialogDescription;
        private readonly Selection<ExtractorDifficultyDescription> _difficultySelection;
        private readonly ExtractorInfoContainer _container;

        // PORTED_RVA: 0x517df30
        public ExtractorDifficultyInfoController(
            GameManager manager,
            ExtractorDialogDescription dialogDescription,
            Selection<ExtractorDifficultyDescription> difficultySelection,
            ExtractorInfoContainer container)
        {
            _manager = manager;
            _dialogDescription = dialogDescription;
            _difficultySelection = difficultySelection;
            _container = container;
        }

        // PORTED_RVA: 0x517f00c
        protected override void OnActivate()
        {
            DragBoxRewardViewSettings settings = new DragBoxRewardViewSettings(
                _dialogDescription.ReputationConverterId,
                _dialogDescription.ReputationIconId,
                _dialogDescription.RewardsReputationState,
                _dialogDescription.RewardsStarState);
            foreach (ExtractorRewardCell rewardCell in _container.RewardCellList)
            {
                rewardCell.SetupRewardViewSettings(settings);
            }

            UpdateView();
            _difficultySelection.Selected += OnDifficultySelectionChanged;
        }

        // PORTED_RVA: 0x517f4b0
        protected override void OnDeactivate()
        {
            _difficultySelection.Selected -= OnDifficultySelectionChanged;
            foreach (ExtractorRewardCell rewardCell in _container.RewardCellList)
            {
                rewardCell.Dispose();
            }
        }

        // PORTED_RVA: 0x517f664
        private void OnDifficultySelectionChanged(
            Selection<ExtractorDifficultyDescription> self,
            ExtractorDifficultyDescription oldItem,
            ExtractorDifficultyDescription newItem)
        {
            UpdateView();
        }

        // PORTED_RVA: 0x517f308
        private void UpdateView()
        {
            ExtractorDifficultyDescription item = _difficultySelection.Item;
            if (item == null)
            {
                return;
            }

            _container.ExtractorName.Term = _dialogDescription.ExtractorName;
            _container.DifficultyTerm.Term = item.Name;
            _container.DifficultyTermState.State = item.DifficultyLevel;
            string levelFormat = LocalizationManager.GetTermTranslation(_dialogDescription.LevelTerm);
            _container.LevelText.text = string.Format(levelFormat, item.DifficultyLevel + 1);
            RewardsDrawer.DrawRewards(_manager, _container.RewardCellList, item.ShowReward.AsRewardInfo(_manager).GetInfo());
        }
    }
}
