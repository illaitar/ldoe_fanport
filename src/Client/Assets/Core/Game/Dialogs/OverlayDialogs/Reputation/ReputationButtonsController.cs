// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.Reputation.ReputationButtonsController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Any;
using Assets.Core.Game.Dialogs.OverlayDialogs.CurrencyLimitWarningDialog;
using Assets.Core.Game.Dialogs.OverlayDialogs.LostProfit;
using Assets.Core.Game.Dialogs.OverlayDialogs.Reputation.Description;
using Assets.Core.Game.Dialogs.OverlayDialogs.RewardExecutor;
using Assets.Core.Game.Dialogs.TrophyRoad;
using Assets.Core.Game.Shop;
using Assets.Core.Game.Shop.RewardInfo;
using Assets.Core.Manager;
using Assets.Core.Manager.ModelViews;
using Assets.Core.Models.Dialogs;
using Client.Manager.ModelViews;
using Extensions;
using Framework.Legacy.Core.Awaiter;
using Framework.Legacy.Core.Either;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.Reputation
{
    public sealed class ReputationButtonsController : BaseCoreController
    {
        private readonly GameManager _manager;
        private readonly ReputationModel _model;
        private readonly ReputationDescription _description;
        private readonly ReputationDialogContainer _container;
        private readonly Action _updateRewards;
        private readonly Action _hideDialog;
        private IEither<bool, GetRewardsQueueDialogController> _getRewardsDialog = new Left<bool, GetRewardsQueueDialogController>(false);

        // PORTED_RVA: 0x4f5293c
        private ReputationPremiumVariantDescription ActualPremiumVariantDescription =>
            _model.HasPremium ? _description.UnlockedPremiumVariant : _description.InitialPremiumVariant;

        // PORTED_RVA: 0x4f529a4
        public ReputationButtonsController(
            GameManager manager,
            ReputationModel model,
            ReputationDescription description,
            ReputationDialogContainer container,
            Action updateRewards,
            Action hideDialog)
        {
            _manager = manager;
            _model = model;
            _description = description;
            _container = container;
            _updateRewards = updateRewards;
            _hideDialog = hideDialog;
        }

        // PORTED_RVA: 0x4f52ac0
        protected override void OnActivate()
        {
            UpdateClaimAllRewardsButton();
            UpdateBuyPremiumButton();
            Attach();
        }

        // PORTED_RVA: 0x4f52cbc
        private void Attach()
        {
            _model.PremiumUnlocked += UpdateRewardsAndButtons;
            _model.ReputationLevelResource.OnExperienceAmountChanged += OnExperienceAmountChanged;
            _manager.Player.QuestsCollection.QuestCompleted += OnQuestCompleted;
            _container.ClaimAllButton.onClick.AddListener(OnClaimAllButtonClicked);
            _container.BuyPremiumButton.onClick.AddListener(OnBuyPremiumButtonClicked);
        }

        // PORTED_RVA: 0x4f52fe0
        private void Detach()
        {
            _model.PremiumUnlocked -= UpdateRewardsAndButtons;
            _model.ReputationLevelResource.OnExperienceAmountChanged -= OnExperienceAmountChanged;
            _manager.Player.QuestsCollection.QuestCompleted -= OnQuestCompleted;
            _container.ClaimAllButton.onClick.RemoveListener(OnClaimAllButtonClicked);
            _container.BuyPremiumButton.onClick.RemoveListener(OnBuyPremiumButtonClicked);
        }

        // PORTED_RVA: 0x4f53304
        private void OnQuestCompleted(string _)
        {
            UpdateClaimAllRewardsButton();
        }

        // PORTED_RVA: 0x4f53308
        private void OnExperienceAmountChanged(double _1, double _2, double _3)
        {
            UpdateClaimAllRewardsButton();
        }

        // PORTED_RVA: 0x4f52ae0
        private void UpdateClaimAllRewardsButton()
        {
            int rewardsCount = _model.GetAllUnclaimedRewardsCount(_manager);
            _container.SetClaimAllRewardsButton(_description.ClaimAllTerm, rewardsCount);
        }

        // PORTED_RVA: 0x4f52b1c
        private void UpdateBuyPremiumButton()
        {
            ReputationPremiumVariantDescription actualPremiumVariant = ActualPremiumVariantDescription;
            IEither<ValueTuple<bool, string>, ValueTuple<string, Sprite>> buttonInfo;
            if (actualPremiumVariant == null)
            {
                buttonInfo = new Left<ValueTuple<bool, string>, ValueTuple<string, Sprite>>(
                    (_description.InitialPremiumVariant != null, _description.PremiumPurchasedTerm));
            }
            else if (!_description.HasRegularPremiumRewards)
            {
                buttonInfo = new Left<ValueTuple<bool, string>, ValueTuple<string, Sprite>>(
                    (true, string.Empty));
            }
            else
            {
                buttonInfo = new Right<ValueTuple<bool, string>, ValueTuple<string, Sprite>>(
                    (actualPremiumVariant.BuyTerm, _manager.LoadManager.GetSprite(actualPremiumVariant.BuyIcon)));
            }

            _container.SetBuyPremiumButton(buttonInfo);
        }

        // PORTED_RVA: 0x4f537cc
        private void OnClaimAllButtonClicked()
        {
            if (!_model.HasPremium)
            {
                IEnumerable<ReputationRewardInfo> lockedPremiumRewards =
                    _model.GetRewards(0, null, ReputationModel.PremiumRewardSelector.OnlyPremium);
                if (lockedPremiumRewards.Any())
                {
                    OpenLostProfitDialog(lockedPremiumRewards);
                    return;
                }
            }

            OpenGetRewardsDialog();
        }

        // PORTED_RVA: 0x4f53918
        private async void OpenLostProfitDialog(IEnumerable<ReputationRewardInfo> lockedPremiumRewards)
        {
            List<SingleRewardInfo> freeRewards = _model.GetUnclaimedRewards()
                .SelectMany(rewardInfo => rewardInfo.GetSingleRewardInfos(_manager))
                .ToList();
            List<SingleRewardInfo> premiumRewards = lockedPremiumRewards
                .SelectMany(rewardInfo => rewardInfo.GetSingleRewardInfos(_manager))
                .ToList();

            Dictionary<string, object> dialogParams = new Dictionary<string, object>
            {
                { "free_level_reward_infos", freeRewards },
                { "premium_level_reward_infos", premiumRewards },
                { "is_player_premium", _model.HasPremium },
                { "vip_points", 0 }
            };

            (bool opened, IShowDialogIntention intention) = _manager.ModelView.DialogsModel.ShowOverlayDialog(
                new DialogParams("reputation_lost_profit", dialogParams));
            if (!opened)
            {
                return;
            }

            _manager.AnalyticsManager.CustomTrack(true, true, _description.AnalyticsCategory, "window_open", "reputation_lost_profit");
            (_, LostProfitDialog.Result result) = await intention.GetResult<LostProfitDialog.Result>();
            switch (result)
            {
                case LostProfitDialog.Result.Closed:
                    break;
                case LostProfitDialog.Result.ClickedTakeUnclaimedRewards:
                    OpenGetRewardsDialog();
                    break;
                case LostProfitDialog.Result.ClickedBuyPremium:
                    OpenPremiumDialog();
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }

        // PORTED_RVA: 0x4f53868
        private async void OpenGetRewardsDialog()
        {
            if (!await CheckRewardResourcesLimit())
            {
                return;
            }

            OverlayDialogDescription dialogDescr = _manager.References.OverlayDialogs["get_rewards_queue"];
            Dictionary<string, object> dialogParams = new Dictionary<string, object>
            {
                { "executor", new ReputationRewardExecutorController(_manager, _model, dialogDescr.Params.GetInt("max_rewards_count")) },
                { "label", _description.GetRewardsDialogTitleTerm }
            };

            GetRewardsQueueDialogController dialog = _manager.ModelView.DialogsModel.OverlayDialogs.Get<GetRewardsQueueDialogController>("get_rewards_queue");
            _getRewardsDialog = new Right<bool, GetRewardsQueueDialogController>(dialog);
            if (dialog.CanBeUsed)
            {
                AttachGetRewardsDialog();
                _manager.ModelView.DialogsModel.ShowOverlayDialog(new DialogParams("get_rewards_queue", dialogParams));
            }
        }

        // PORTED_RVA: 0x4f539d8
        private void OpenPremiumDialog()
        {
            ShopDialogController shopDialog = _manager.ModelView.DialogsModel.PreinitializedDialogsModelView.GetDialog<ShopDialogController>("shop");
            string packId = ActualPremiumVariantDescription.ShopPackId.GetLabel(_manager.Player, _manager.EntityContext.Arguments);
            shopDialog.OpenShopPackDialog(packId, string.Empty, "from_section");
        }

        // PORTED_RVA: 0x4f53b74
        private IAwaiter<bool> CheckRewardResourcesLimit()
        {
            return CurrencyLimitChecker.CheckByRewardInfoAsync(
                _manager.Player,
                _model.GetUnclaimedRewards().SelectMany(rewardInfo => rewardInfo.GetSingleRewardInfos(_manager)));
        }

        // PORTED_RVA: 0x4f53c54
        private void OnBuyPremiumButtonClicked()
        {
            OpenPremiumDialog();
        }

        // PORTED_RVA: 0x4f53c58
        private void AttachGetRewardsDialog()
        {
            if (_getRewardsDialog.IsLeft)
            {
                return;
            }

            GetRewardsQueueDialogController dialog = _getRewardsDialog.AsRight;
            dialog.RewardsAwarded += UpdateRewardsAndButtons;
            dialog.InboxButtonClick += OnInboxButtonClick;
            dialog.DialogHidden += OnGetRewardsDialogHidden;
        }

        // PORTED_RVA: 0x4f53f3c
        private void DetachGetRewardsDialog()
        {
            if (_getRewardsDialog.IsLeft)
            {
                return;
            }

            GetRewardsQueueDialogController dialog = _getRewardsDialog.AsRight;
            dialog.RewardsAwarded -= UpdateRewardsAndButtons;
            dialog.InboxButtonClick -= OnInboxButtonClick;
            dialog.DialogHidden -= OnGetRewardsDialogHidden;
        }

        // PORTED_RVA: 0x4f54220
        private void UpdateRewardsAndButtons()
        {
            _updateRewards();
            UpdateClaimAllRewardsButton();
            UpdateBuyPremiumButton();
        }

        // PORTED_RVA: 0x4f54258
        private void OnInboxButtonClick()
        {
            _hideDialog();
        }

        // PORTED_RVA: 0x4f54278
        private void OnGetRewardsDialogHidden()
        {
            DetachGetRewardsDialog();
        }

        // PORTED_RVA: 0x4f5427c
        protected override void OnDeactivate()
        {
            Detach();
            DetachGetRewardsDialog();
        }
    }
}
