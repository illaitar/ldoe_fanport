// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.Reputation.LastCall.ReputationLastCallSupervisor
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using System.Linq;
using Assets.Core.Any;
using Assets.Core.Extensions;
using Assets.Core.Game.Dialogs.OverlayDialogs.Reputation.Description;
using Assets.Core.Game.Dialogs.OverlayDialogs.Reputation.LastCall.Descriptions;
using Assets.Core.Game.Dialogs.OverlayDialogs.RewardExecutor;
using Assets.Core.Game.Dialogs.TrophyRoad;
using Assets.Core.Game.Shop.RewardInfo;
using Assets.Core.Manager;
using Assets.Core.Manager.ModelViews;
using Assets.Core.Models.Dialogs;
using Assets.Core.Models.Resources;
using Client.Manager.ModelViews;
using Extensions;
using Framework.Legacy.Core.Awaiter;
using Models.Unit;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.Reputation.LastCall
{
    public static class ReputationLastCallSupervisor
    {
        private static SimpleCancellationToken _cancellationToken;

        // PORTED_RVA: 0x4f67e0c
        public static async IAwaiter<Unit> ShowUnviewedDialogsAsync(GameManager manager)
        {
            IEnumerable<ReputationModel> unviewedModels = manager.References.EventModelRules.Values
                .Select(description => description.ModelDescription)
                .OfType<ReputationDescription>()
                .Select(description => manager.Player.EventModelStorage.GetModel<ReputationModel>(description.Id))
                .Where(model => model.Description.LastCall != null
                    && !manager.Player.BoolFlags[model.Description.LastCall.ViewedBoolFlag].IsActive
                    && !model.Available);

            _cancellationToken?.Cancel();
            _cancellationToken = new SimpleCancellationToken();

            foreach (ReputationModel model in unviewedModels)
            {
                if (!await TryToShowLastCallDialog(manager, model, _cancellationToken) || _cancellationToken.IsCancelled)
                {
                    break;
                }

                manager.Player.BoolFlags[model.Description.LastCall.ViewedBoolFlag].SetActive(true);
            }

            return Unit.unit;
        }

        // PORTED_RVA: 0x4f67edc
        public static void CancelDialogsShowing()
        {
            _cancellationToken?.Cancel();
        }

        // PORTED_RVA: 0x4f67f38
        private static async IAwaiter<bool> TryToShowLastCallDialog(GameManager manager, ReputationModel model, SimpleCancellationToken cancellationToken)
        {
            IEnumerable<ReputationRewardInfo> unclaimedRewards = model.GetUnclaimedRewards();
            bool hasUnclaimedRewards = unclaimedRewards.Any();
            bool hasPremium = model.HasPremium;

            (IEnumerable<ReputationRewardInfo> rewardInfos, ReputationLastCallStepLayoutState stepLayoutState) = hasUnclaimedRewards
                ? (unclaimedRewards, ReputationLastCallStepLayoutState.EventFinished)
                : (GetUnclaimedRewardsForLastCallStep(model), ReputationLastCallStepLayoutState.LastCall);

            if (!await ShowLastCallDialogInStep(manager, model, stepLayoutState, rewardInfos, cancellationToken) || cancellationToken.IsCancelled)
            {
                return false;
            }

            if (stepLayoutState == ReputationLastCallStepLayoutState.LastCall)
            {
                return await ShowResultRewards(manager, model, hasPremium, cancellationToken);
            }

            IEnumerable<ReputationRewardInfo> lastCallRewards = GetUnclaimedRewardsForLastCallStep(model);
            stepLayoutState = ReputationLastCallStepLayoutState.LastCall;
            bool tookLastCallRewards = await ShowLastCallDialogInStep(manager, model, stepLayoutState, lastCallRewards, cancellationToken);
            if (cancellationToken.IsCancelled)
            {
                return false;
            }

            return await ShowResultRewards(manager, model, tookLastCallRewards && hasPremium, cancellationToken);
        }

        // PORTED_RVA: 0x4f68038
        private static IEnumerable<ReputationRewardInfo> GetUnclaimedRewardsForLastCallStep(ReputationModel model)
        {
            if (model.HasPremium)
            {
                return model.GetRewards(
                    model.ReputationLevelResource.AvailableLevelIndex,
                    model.MaxLevelIncludeInfiniteReward,
                    ReputationModel.PremiumRewardSelector.Both,
                    ReputationModel.RewardSelector.Both);
            }

            return model.GetRewards(
                0,
                model.ReputationLevelResource.AvailableLevelIndex,
                ReputationModel.PremiumRewardSelector.OnlyPremium,
                ReputationModel.RewardSelector.Both);
        }

        // PORTED_RVA: 0x4f681e0
        private static async IAwaiter<bool> ShowLastCallDialogInStep(
            GameManager manager,
            ReputationModel model,
            ReputationLastCallStepLayoutState stepLayoutState,
            IEnumerable<ReputationRewardInfo> rewardInfos,
            SimpleCancellationToken cancellationToken)
        {
            ReputationLastCallDescription lastCall = model.Description.LastCall;
            string dialogId = lastCall.DialogId;
            if (stepLayoutState == ReputationLastCallStepLayoutState.LastCall
                && model.HasPremium
                && !lastCall.ShowWhenPremiumActiveRequirement.Check(manager.Player, manager.EntityContext.Arguments))
            {
                return false;
            }

            List<SingleRewardInfo> singleRewardInfos = rewardInfos
                .SelectMany(rewardInfo => rewardInfo.GetSingleRewardInfos(manager))
                .ToList();
            if (singleRewardInfos.Count == 0)
            {
                return false;
            }

            Dictionary<string, object> dialogParams = new Dictionary<string, object>
            {
                ["model"] = model,
                ["step_layout_state"] = stepLayoutState,
                ["single_reward_infos"] = singleRewardInfos
            };

            (bool opened, IShowDialogIntention intention) = manager.ModelView.DialogsModel.ShowOverlayDialog(new DialogParams(dialogId, dialogParams));
            if (!opened)
            {
                return false;
            }

            if (!string.IsNullOrEmpty(lastCall.AnalyticsCategory))
            {
                string stepName = stepLayoutState == ReputationLastCallStepLayoutState.EventFinished ? "event_finished" : "last_call";
                manager.AnalyticsManager.CustomTrack(true, true, lastCall.AnalyticsCategory, "window_open", $"{dialogId}.{stepName}");
            }

            ModalDialogController dialog = manager.ModelView.DialogsModel.OverlayDialogs.Get<ModalDialogController>(dialogId);
            await AsyncExtensions.WaitForConditionAsync(() => dialog.CanBeUsed || cancellationToken.IsCancelled);
            if (cancellationToken.IsCancelled)
            {
                return false;
            }

            (bool ok, bool rewardsWasTaken) = await intention.GetResult<bool>();
            return ok && rewardsWasTaken;
        }

        // PORTED_RVA: 0x4f68304
        private static async IAwaiter<bool> ShowResultRewards(
            GameManager manager,
            ReputationModel model,
            bool awardMaxReputationLevel,
            SimpleCancellationToken cancellationToken)
        {
            IExperienceResource reputationLevelResource = model.ReputationLevelResource;
            double initialExperience = reputationLevelResource.GetAmount();
            if (awardMaxReputationLevel)
            {
                reputationLevelResource.SetAmount(reputationLevelResource.GetExperienceAmount(model.MaxLevelIncludeInfiniteReward - 1));
            }

            OverlayDialogDescription dialogDescr = manager.References.OverlayDialogs["get_rewards_queue"];
            Dictionary<string, object> dialogParams = new Dictionary<string, object>
            {
                { "executor", new ReputationRewardExecutorController(manager, model, dialogDescr.Params.GetInt("max_rewards_count")) },
                { "label", model.Description.GetRewardsDialogTitleTerm }
            };

            GetRewardsQueueDialogController dialog = manager.ModelView.DialogsModel.OverlayDialogs.Get<GetRewardsQueueDialogController>("get_rewards_queue");
            if (!dialog.CanBeUsed)
            {
                if (awardMaxReputationLevel)
                {
                    reputationLevelResource.SetAmount(initialExperience);
                }

                return false;
            }

            manager.ModelView.DialogsModel.ShowOverlayDialog(new DialogParams("get_rewards_queue", dialogParams));
            await AsyncExtensions.WaitForConditionAsync(() => dialog.CanBeUsed || cancellationToken.IsCancelled);
            if (awardMaxReputationLevel)
            {
                reputationLevelResource.SetAmount(initialExperience);
            }

            return true;
        }

        // PORTED_RVA: 0x4f68418
        private static void ResetStatics()
        {
            _cancellationToken = null;
        }
    }
}
