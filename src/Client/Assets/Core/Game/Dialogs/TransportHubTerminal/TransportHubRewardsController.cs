// PORTED_CLASS: Assets.Core.Game.Dialogs.TransportHubTerminal.TransportHubRewardsController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Linq;
using Assets.Core.Any;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.Reward;

namespace Assets.Core.Game.Dialogs.TransportHubTerminal
{
    public class TransportHubRewardsController : BaseCoreController
    {
        private readonly GameManager _manager;
        private readonly TransportHubRewardsContainer _container;
        private readonly Selection<TransportHubChestDescription> _selection;

        // PORTED_RVA: 0x4dd14bc
        public TransportHubRewardsController(
            GameManager manager,
            TransportHubRewardsContainer container,
            Selection<TransportHubChestDescription> chestSelection)
        {
            _manager = manager;
            _container = container;
            _selection = chestSelection;
        }

        // PORTED_RVA: 0x4dd151c
        protected override void OnActivate()
        {
            UpdateView();
            Attach();
        }

        // PORTED_RVA: 0x4dd1534
        private void UpdateView()
        {
            TransportHubChestDescription description = _selection.Item;
            if (description == null)
            {
                return;
            }

            bool isUnlocked = description.UnlockRequirement.Check(_manager.Player, _manager.EntityContext.Arguments);
            _container.SetActiveState(isUnlocked);
            _container.SetChestName(description.Name);
            UpdateRewards(description, isUnlocked);
        }

        // PORTED_RVA: 0x4dd173c
        private void UpdateRewards(TransportHubChestDescription description, bool isUnlocked)
        {
            int i = 0;
            for (; i < description.PossibleRewardsView.Count; i++)
            {
                if (i >= _container.Rewards.Count)
                {
                    break;
                }

                UpdateRewardView(description.PossibleRewardsView[i], _container.Rewards[i], isUnlocked);
            }

            for (; i < _container.Rewards.Count; i++)
            {
                _container.Rewards[i].SetActive(false);
                _container.Rewards[i].SetUnlockState(isUnlocked);
            }
        }

        // PORTED_RVA: 0x4dd18ac
        private void UpdateRewardView(IReward reward, TransportHubRewardCellContainer rewardContainer, bool isUnlocked)
        {
            rewardContainer.SetUnlockState(isUnlocked);
            rewardContainer.SetActive(true);
            rewardContainer.Reward.Dispose();
            rewardContainer.Reward.Init(_manager, reward.GetInfo(_manager, _manager.EntityContext.Arguments).First());
            rewardContainer.Reward.SetTooltipEnableState(isUnlocked);
            rewardContainer.Reward.Draw();
        }

        // PORTED_RVA: 0x4dd1698
        private void Attach()
        {
            _selection.Selected += OnSelected;
        }

        // PORTED_RVA: 0x4dd19c8
        private void Detach()
        {
            _selection.Selected -= OnSelected;
        }

        // PORTED_RVA: 0x4dd1a6c
        private void OnSelected(
            Selection<TransportHubChestDescription> self,
            TransportHubChestDescription olditem,
            TransportHubChestDescription newitem)
        {
            UpdateView();
        }

        // PORTED_RVA: 0x4dd1a70
        protected override void OnDeactivate()
        {
            Detach();
        }
    }
}
