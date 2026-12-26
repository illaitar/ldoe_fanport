// PORTED_CLASS: Client.Game.Dialogs.OverlayDialogs.ZombieHunting.ZombieHuntingCardController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Game.Dialogs.OverlayDialogs.CurrencyLimitWarningDialog;
using Assets.Core.Game.Dialogs.OverlayDialogs.RewardExecutor;
using Assets.Core.Game.Dialogs.TrophyRoad;
using Assets.Core.Game.Shop;
using Assets.Core.Game.Shop.Controllers.Gacha.DotaGacha.DataProvider;
using Assets.Core.Game.Shop.Gacha;
using Assets.Core.Game.Shop.RewardInfo;
using Assets.Core.Game.Shop.Views.Gacha;
using Assets.Core.Game.Shop.Views.Packs;
using Assets.Core.Manager;
using Assets.Core.Manager.ModelViews;
using Assets.Core.Models.Actions;
using I2.Loc;
using UnityEngine.UI;

namespace Client.Game.Dialogs.OverlayDialogs.ZombieHunting
{
    public sealed class ZombieHuntingCardController : BaseCoreController
    {
        private readonly GameManager _manager;
        private readonly ZombieHuntingCardDescription _description;
        private readonly ZombieHuntingCardContainer _container;
        private readonly DialogParams _allRewardsDialogParams;
        private readonly ShopPackGuaranteedRewardsViewDescription _packViewDescription;
        private readonly ShopGuaranteedGachaControllerProvider _dataProvider;
        private readonly ShopGuaranteedRewardsGachaViewDescription _gachaViewDescription;
        private GetRewardsQueueDialogController _getRewardsDialog;
        private readonly Action _hideDialog;
        private const int MultipleOpenCount = 10;

        // PORTED_RVA: 0x511f66c
        public ZombieHuntingCardController(GameManager manager, ZombieHuntingCardDescription cardDescription, ZombieHuntingCardContainer container, Action hideDialog)
        {
            _manager = manager;
            _description = cardDescription;
            _container = container;
            _hideDialog = hideDialog;
            _packViewDescription = (ShopPackGuaranteedRewardsViewDescription)_manager.References.ShopPacks[_description.ShopPackId];
            _dataProvider = new ShopGuaranteedGachaControllerProvider(_manager, _packViewDescription.ItemId);
            _gachaViewDescription = (ShopGuaranteedRewardsGachaViewDescription)_dataProvider.GachaViewDescription;

            IEnumerable<SingleRewardInfo> rewardsInfo = GachaHelper.GetPossibleRewardsInfo(_manager, _dataProvider, "ZombieHuntingCardController");
            Dictionary<string, object> @params = new Dictionary<string, object>();
            @params.Add("rewards_info", rewardsInfo);
            @params.Add("title", _description.AllRewardsTitleTerm);
            @params.Add("description", _description.AllRewardsDescriptionTerm);
            _allRewardsDialogParams = new DialogParams("possible_rewards_list", @params);
        }

        // PORTED_RVA: 0x511fa20
        protected override void OnActivate()
        {
            Show();
        }

        // PORTED_RVA: 0x511fa24
        private void Show()
        {
            _container.Image.sprite = _manager.LoadManager.GetSprite(_description.ImageId);
            _container.Title.text = LocalizationManager.GetTermTranslation(_description.TitleTerm);
            DrawRewards();
            DrawSpecialReward();
            DrawButtons();
            Attach();
        }

        // PORTED_RVA: 0x512074c
        private void Attach()
        {
            foreach (Button button in _container.AllPossibleRewardsDialogButtons)
            {
                button.onClick.AddListener(OnOpenAllRewardsButtonClicked);
            }

            _container.OpenOneGachaButton.onClick.AddListener(OnOpenGachaClick);
            _container.OpenMultipleGachasButton.onClick.AddListener(OnMultipleOpenGachaClick);
        }

        // PORTED_RVA: 0x51209b0
        private void Detach()
        {
            foreach (Button button in _container.AllPossibleRewardsDialogButtons)
            {
                button.onClick.RemoveListener(OnOpenAllRewardsButtonClicked);
            }

            _container.OpenOneGachaButton.onClick.RemoveListener(OnOpenGachaClick);
            _container.OpenMultipleGachasButton.onClick.RemoveListener(OnMultipleOpenGachaClick);
        }

        // PORTED_RVA: 0x511fb34
        private void DrawRewards()
        {
            IEnumerable<SingleRewardInfo> rewardInfos = _packViewDescription.ShowRewardViewDescription.GetRewardInfo(_manager).GetInfo();
            IList<int> rewardRarities = _packViewDescription.RewardRarity;
            int index = 0;
            foreach (SingleRewardInfo rewardInfo in rewardInfos)
            {
                if (index >= rewardRarities.Count)
                {
                    break;
                }

                rewardInfo.SetRarity(rewardRarities[index]);
                index++;
            }

            RewardsDrawer.DrawRewards(_manager, _container.PossibleRewards, rewardInfos);

            ShopGuaranteedGachaControllerProvider provider = new ShopGuaranteedGachaControllerProvider(_manager, _packViewDescription.ItemId);
            int remainingRewardsCount = ((ShopGuaranteedRewardsGachaViewDescription)provider.GachaViewDescription).PossibleRewards.Count - _container.PossibleRewards.Count;
            _container.AdditionalCountPossibleRewardsText.text = string.Format("+{0}", remainingRewardsCount);
        }

        // PORTED_RVA: 0x5120150
        private void DrawSpecialReward()
        {
            ZombieHuntingSpecialRewardViewDescription specialReward = _description.SpecialRewardView;
            _container.SpecialReward.SetActive(specialReward.IsActive);
            if (!specialReward.IsActive)
            {
                return;
            }

            _container.SpecialReward.Icon.sprite = _manager.LoadManager.GetSprite(specialReward.SpriteId);
            int amount = (int)specialReward.Amount.Generate(_manager.Player, _manager.EntityContext.Arguments);
            _container.SpecialReward.Count.text = amount.ToString();
            _container.SpecialReward.Description.Term = specialReward.Description;
        }

        // PORTED_RVA: 0x5120364
        private void DrawButtons()
        {
            _container.OpenOneGachaButtonCount.text = string.Format(
                LocalizationManager.GetTermTranslation(_gachaViewDescription.MidseasonOpenButtonTerm),
                1);
            _container.OpenMultipleGachasButtonCount.text = string.Format(
                LocalizationManager.GetTermTranslation(_gachaViewDescription.MidseasonOpenButtonTerm),
                MultipleOpenCount);

            int onePrice = (int)_gachaViewDescription.MidseasonOpenOneButtonPriceAmount.Generate(_manager.Player, _manager.EntityContext.Arguments);
            _container.OpenOneGachaButtonPrice.text = onePrice.ToString();

            int multiplePrice = (int)_gachaViewDescription.MidseasonOpenMultipleButtonPriceAmount.Generate(_manager.Player, _manager.EntityContext.Arguments);
            _container.OpenMultipleGachasButtonPrice.text = multiplePrice.ToString();

            _container.OpenOneGachaButtonIcon.sprite = _manager.LoadManager.GetSprite(_gachaViewDescription.MidseasonOpenButtonIcon);
            _container.OpenMultipleGachasButtonIcon.sprite = _manager.LoadManager.GetSprite(_gachaViewDescription.MidseasonOpenButtonIcon);
        }

        // PORTED_RVA: 0x5120c14
        private void OnOpenAllRewardsButtonClicked()
        {
            _manager.AnalyticsManager.SendWeatherZombieWindowOpen(_gachaViewDescription.Id + ".possible_rewards_list");
            _manager.ModelView.DialogsModel.ShowOverlayDialog(_allRewardsDialogParams);
        }

        // PORTED_RVA: 0x5120cfc
        private void OnOpenGachaClick()
        {
            OpenGacha(1);
        }

        // PORTED_RVA: 0x5120db8
        private void OnMultipleOpenGachaClick()
        {
            OpenGacha(MultipleOpenCount);
        }

        // PORTED_RVA: 0x5120d04
        private async void OpenGacha(int count)
        {
            string actionId = count < 2
                ? _gachaViewDescription.OpenOneMidseasonBoxActionId
                : _gachaViewDescription.OpenMultipleMidseasonBoxActionId;

            IActionDescription actionDescription = _manager.References.Actions[actionId];
            if (!actionDescription.Price.Check(_manager.Player, _manager.EntityContext.Arguments))
            {
                _manager.ModelView.DialogsModel.PreinitializedDialogsModelView.GetDialog<ShopDialogController>("shop")
                    .OpenShopPackDialog(_description.CurrencyShopPackId);
                return;
            }

            IEnumerable<SingleRewardInfo> rewardsInfo = GachaHelper.GetPossibleRewardsInfo(_manager, _dataProvider, "ZombieHuntingCardController");
            if (!await CurrencyLimitChecker.CheckByRewardInfoAsync(_manager.Player, rewardsInfo, count))
            {
                return;
            }

            Dictionary<string, object> @params = new Dictionary<string, object>();
            ZombieHuntingRewardExecutor executor = new ZombieHuntingRewardExecutor(
                _manager,
                _dataProvider,
                count,
                _description.CurrencyIds,
                _description.AnalyticsLabel);
            @params.Add("executor", executor);
            @params.Add("label", _description.ClaimedRewardsTitleTerm);
            @params.Add("first_block_rewards_title_term", _description.ClaimedRewardsFirstBlockTerm);
            @params.Add("notify_term", _description.ClaimedRewardsNotifyTerm);

            if (_getRewardsDialog != null)
            {
                _getRewardsDialog.InboxButtonClick -= OnInboxButtonClick;
            }

            _getRewardsDialog = _manager.ModelView.DialogsModel.OverlayDialogs.Get<GetRewardsQueueDialogController>("get_rewards_queue");
            _getRewardsDialog.InboxButtonClick += OnInboxButtonClick;
            _manager.ModelView.DialogsModel.ShowOverlayDialog(new DialogParams("get_rewards_queue", @params));
        }

        // PORTED_RVA: 0x5120dc0
        private void OnInboxButtonClick()
        {
            _hideDialog?.Invoke();
        }

        // PORTED_RVA: 0x5120ddc
        protected override void OnDeactivate()
        {
            Detach();
            if (_getRewardsDialog != null)
            {
                _getRewardsDialog.InboxButtonClick -= OnInboxButtonClick;
            }

            foreach (RewardCell rewardCell in _container.PossibleRewards)
            {
                rewardCell.Dispose();
            }
        }
    }
}
