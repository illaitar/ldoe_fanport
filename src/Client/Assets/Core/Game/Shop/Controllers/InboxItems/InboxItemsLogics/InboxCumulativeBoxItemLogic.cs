// PORTED_CLASS: Assets.Core.Game.Shop.Controllers.InboxItems.InboxItemsLogics.InboxCumulativeBoxItemLogic
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Game.Dialogs.Store.Containers;
using Assets.Core.Game.Shop.ResourceViewDescriptions;
using Assets.Core.Game.Shop.RewardInfo;
using Assets.Core.Game.Shop.SpecialBox;
using Assets.Core.Game.Shop.Views.CumulativeBoxes;
using Assets.Core.Manager;
using Assets.Core.Manager.ServerCommands;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Assets.Core.Models.ElementalDamageRules;
using Assets.Core.Models.Shop.ShopCumulativeBox;
using Assets.Core.Models.Shop.ShopInboxItem;

namespace Assets.Core.Game.Shop.Controllers.InboxItems.InboxItemsLogics
{
    public class InboxCumulativeBoxItemLogic : InboxItemLogic<ShopInboxCumulativeBoxItem>
    {
        private readonly IServerCommandModel _commandModel;
        private readonly string _spriteId;
        private readonly string _boxName;

        // PORTED_RVA: 0x495f1e0
        public InboxCumulativeBoxItemLogic(GameManager manager, ShopInboxCumulativeBoxItem inboxItem, InboxItemContainer container)
            : base(manager, inboxItem, container)
        {
            _commandModel = manager.Player.ServerCommandModel;
            ShopInboxItemDescription inboxItemDescription = _gameManager.References.ShopInboxItemsDescription.Items[inboxItem.Description.Id];
            ShopCumulativeBoxViewDescription boxViewDescription = _gameManager.References.ShopCumulativeBoxesViewDescriptions[inboxItemDescription.StackId];
            _spriteId = boxViewDescription.InboxSprite;
            _boxName = boxViewDescription.Name;
            Attach();
        }

        // PORTED_RVA: 0x495f530
        protected override void OnDraw()
        {
            _itemContainer.Icon.sprite = _gameManager.LoadManager.GetSprite(_spriteId);
            if (ShopUtility.GetActiveShopViewDescription(_gameManager).NativeSizeInboxItems)
            {
                _itemContainer.Icon.SetNativeSize();
            }
            _itemContainer.NameLocalize.Term = _boxName;
            UpdateButtonState();
        }

        // PORTED_RVA: 0x495f6a4
        protected override IElementalAttackViewDescription GetElementalTypeViewDescription()
        {
            return BaseElementalAttackViewDescription.Instance;
        }

        // PORTED_RVA: 0x495f72c
        protected override void OnOpenDialog()
        {
            if (_inboxItem.Check(_gameManager.Player))
            {
                _inboxItem.Take(_gameManager.Player);
            }
        }

        // PORTED_RVA: 0x495f7b4
        private void OnTaken()
        {
            List<SingleRewardInfo> rewardInfos = new List<SingleRewardInfo>();
            ShopCumulativeBox box = _gameManager.Player.Get<ShopCumulativeBoxes>("shop_cumulative_boxes")[_inboxItem.Description.StackId];
            foreach (KeyValuePair<string, List<int>> pair in _inboxItem.BoxRewardsIds)
            {
                for (int i = 0; i < pair.Value.Count; i++)
                {
                    CoinsStageDescription coinsStage = box.Description.GetCoinsStageDescription(pair.Key);
                    if (coinsStage != null)
                    {
                        ServerResourceViewDescription coinsView = _gameManager.References.ServerResourceViewDescriptions["coins"];
                        rewardInfos.Add(new SingleRewardInfo(
                            coinsView.Id,
                            coinsView.Icon,
                            coinsStage.Amount,
                            coinsView.Name,
                            coinsView.Description,
                            coinsView.Material,
                            true,
                            coinsView.AmountFormatter));
                    }
                    IReward reward = box.Description.RewardStages[pair.Key].RewardsGenerator.Rewards[pair.Value[i]];
                    IRewardInfo rewardInfo = FactoryManager.Factory.Build<IRewardInfo>(reward.Type, _gameManager, reward);
                    rewardInfos.AddRange(rewardInfo.GetInfo());
                }
            }

            if (_gameManager.ModelView.DialogsModel.OverlayDialogs != null)
            {
                SpecialBoxDialog dialog = _gameManager.ModelView.DialogsModel.OverlayDialogs.Get<SpecialBoxDialog>("simple_box");
                dialog.Setup(rewardInfos, _boxName, _spriteId);
                dialog.Show();
            }
        }

        // PORTED_RVA: 0x495f5e0
        private void UpdateButtonState()
        {
            _itemContainer.Button.interactable = _commandModel.IsEmpty;
        }

        // PORTED_RVA: 0x495f344
        private void Attach()
        {
            _inboxItem.OnTaken += OnTaken;
            _commandModel.OnActionAdded += OnActionAdded;
            _commandModel.OnActionClear += OnActionClear;
        }

        // PORTED_RVA: 0x495ff78
        private void Detach()
        {
            _inboxItem.OnTaken -= OnTaken;
            _commandModel.OnActionAdded -= OnActionAdded;
            _commandModel.OnActionClear -= OnActionClear;
        }

        // PORTED_RVA: 0x4960168
        private void OnActionAdded(IClientCommand command)
        {
            UpdateButtonState();
        }

        // PORTED_RVA: 0x496016c
        private void OnActionClear()
        {
            UpdateButtonState();
        }

        // PORTED_RVA: 0x4960170
        public override void Dispose()
        {
            Detach();
        }
    }
}
