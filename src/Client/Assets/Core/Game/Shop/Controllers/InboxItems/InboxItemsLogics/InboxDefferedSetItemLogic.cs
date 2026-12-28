// PORTED_CLASS: Assets.Core.Game.Shop.Controllers.InboxItems.InboxItemsLogics.InboxDefferedSetItemLogic
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using System.Linq;
using Assets.Core.Factory;
using Assets.Core.Game.Dialogs.Store.Containers;
using Assets.Core.Game.Shop.RewardInfo;
using Assets.Core.Game.Shop.RewardResultInfo;
using Assets.Core.Game.Shop.SpecialBox;
using Assets.Core.Game.Shop.Views;
using Assets.Core.Manager;
using Assets.Core.Manager.ServerCommands;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.ElementalDamageRules;
using Assets.Core.Models.Shop.ShopInboxItem;
using Utils;

namespace Assets.Core.Game.Shop.Controllers.InboxItems.InboxItemsLogics
{
    public class InboxDefferedSetItemLogic : InboxItemLogic<ShopInboxDefferedSetItem>
    {
        private readonly string _spriteId;
        private readonly string _setName;
        private bool _isNeedUpdate;

        // PORTED_RVA: 0x49601c0
        public InboxDefferedSetItemLogic(GameManager gameManager, ShopInboxDefferedSetItem inboxItem, InboxItemContainer container)
            : base(gameManager, inboxItem, container)
        {
            ShopInboxItemDescription inboxItemDescription = _gameManager.References.ShopInboxItemsDescription.Items[inboxItem.Description.Id];
            ShopDefferedSetViewDescription defferedSetView = _gameManager.References.ShopDefferedSetsViewDescriptions[inboxItemDescription.StackId];
            _spriteId = defferedSetView.InboxSprite;
            _setName = defferedSetView.Name;
            UpdateButtonState();
            UpdateStatus();
            Attach();
        }

        // PORTED_RVA: 0x4960574
        protected override void OnDraw()
        {
            _itemContainer.Icon.sprite = _gameManager.LoadManager.GetSprite(_spriteId);
            if (ShopUtility.GetActiveShopViewDescription(_gameManager).NativeSizeInboxItems)
            {
                _itemContainer.Icon.SetNativeSize();
            }
            _itemContainer.NameLocalize.SetTerm(_setName);
        }

        // PORTED_RVA: 0x496061c
        protected override IElementalAttackViewDescription GetElementalTypeViewDescription()
        {
            return BaseElementalAttackViewDescription.Instance;
        }

        // PORTED_RVA: 0x49606a4
        protected override void OnOpenDialog()
        {
            if (_inboxItem.Check(_gameManager.Player))
            {
                _inboxItem.Take(_gameManager.Player);
            }
        }

        // PORTED_RVA: 0x496072c
        private void OnDefferedSetTaken(List<IRewardResult> rewardResults, IReward finishReward, string rewardsClaimedTerm)
        {
            List<SingleRewardInfo> rewardInfos = new List<SingleRewardInfo>();
            List<SingleRewardResultInfo> rewardResultInfos = new List<SingleRewardResultInfo>();
            foreach (IRewardResult rewardResult in rewardResults)
            {
                IRewardResultInfo rewardResultInfo = FactoryManager.Factory.Build<IRewardResultInfo>(rewardResult.Type, _gameManager, rewardResult);
                rewardResultInfos.AddRange(rewardResultInfo.GetInfo().Where(resultInfo => !string.IsNullOrEmpty(resultInfo.SpriteId)));
            }

            foreach (SingleRewardResultInfo resultInfo in rewardResultInfos)
            {
                rewardInfos.Add(new SingleRewardInfo(
                    resultInfo.Id,
                    resultInfo.SpriteId,
                    resultInfo.Amount,
                    resultInfo.Name,
                    resultInfo.Description,
                    resultInfo.Material));
            }

            if (finishReward != null)
            {
                IRewardInfo finishRewardInfo = FactoryManager.Factory.Build<IRewardInfo>(finishReward.Type, _gameManager, finishReward);
                rewardInfos.Add(finishRewardInfo.GetInfo().First());
            }

            SpecialBoxDialog dialog = _gameManager.ModelView.DialogsModel.OverlayDialogs.Get<SpecialBoxDialog>("simple_box");
            dialog.Setup(rewardInfos, _setName, _spriteId, rewardsClaimedTerm);
            dialog.Show();

            int restTime = GetRestTime();
            _isNeedUpdate = restTime > 0;
            if (restTime > 0)
            {
                UpdateRestTimeLabel(restTime);
                _itemContainer.Button.interactable = false;
            }
        }

        // PORTED_RVA: 0x496129c
        public override void UpdateStatus()
        {
            if (!_isNeedUpdate)
            {
                return;
            }

            int restTime = GetRestTime();
            if (restTime > 0)
            {
                UpdateRestTimeLabel(restTime);
                return;
            }

            _isNeedUpdate = false;
            _itemContainer.RestTimeLabel.gameObject.SetActive(false);
            SetButtonInteractable(restTime);
        }

        // PORTED_RVA: 0x4960314
        private void UpdateButtonState()
        {
            int restTime = GetRestTime();
            _isNeedUpdate = restTime > 0;
            UpdateRestTimeLabel(restTime);
            SetButtonInteractable(restTime);
        }

        // PORTED_RVA: 0x49611f0
        private void UpdateRestTimeLabel(int restTime)
        {
            _itemContainer.RestTimeLabel.gameObject.SetActive(_isNeedUpdate);
            _itemContainer.RestTimeLabel.text = TextHelper.ParsTime(restTime);
        }

        // PORTED_RVA: 0x4961324
        private void SetButtonInteractable(int restTime)
        {
            _itemContainer.Button.interactable = restTime == 0 && _gameManager.Player.ServerCommandModel.IsEmpty;
        }

        // PORTED_RVA: 0x4961108
        private int GetRestTime()
        {
            return _inboxItem.RestTimeToNearestTs(_gameManager.References, _gameManager.TsNow.Now);
        }

        // PORTED_RVA: 0x4960354
        private void Attach()
        {
            _inboxItem.OnTaken += OnDefferedSetTaken;
            _gameManager.Player.ServerCommandModel.OnActionAdded += OnActionAdded;
            _gameManager.Player.ServerCommandModel.OnActionClear += OnActionClear;
        }

        // PORTED_RVA: 0x4961408
        private void Detach()
        {
            _inboxItem.OnTaken -= OnDefferedSetTaken;
            _gameManager.Player.ServerCommandModel.OnActionAdded -= OnActionAdded;
            _gameManager.Player.ServerCommandModel.OnActionClear -= OnActionClear;
        }

        // PORTED_RVA: 0x496162c
        private void OnActionAdded(IClientCommand command)
        {
            UpdateButtonState();
        }

        // PORTED_RVA: 0x4961630
        private void OnActionClear()
        {
            UpdateButtonState();
        }

        // PORTED_RVA: 0x4961634
        public override void Dispose()
        {
            Detach();
        }
    }
}
