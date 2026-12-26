// PORTED_CLASS: Assets.Core.Game.Dialogs.Radio.RadioGetRewardsDialog
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using Assets.Core.Game.Dialogs.Radio.RadioStates;
using Assets.Core.Game.Shop.RewardInfo;
using Assets.Core.Manager.ModelViews;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Assets.Core.Models.Resources;
using Assets.Core.Models.Users;
using Extensions;
using Framework.Legacy.Core.Awaiter;
using I2.Loc;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.Radio
{
    public sealed class RadioGetRewardsDialog : ModalDialogController
    {
        public const string OutcomeParam = "outcome";
        public const string FailReasonParam = "fail_reason";
        public const string VictoryOutcome = "victory";
        public const string DefeatOutcome = "defeat";
        private const string ContentViewParam = "content_view_id";
        private const string InboxDialogId = "inbox_dialog";
        private const string EnemiesKilledTerm = "ui_radio_rewards_enemies_killed";
        private const string ProgressTerm = "ui_radio_rewards_base_defend_progress";
        private const string InterruptedFailReason = "interrupted";
        private const float VictoryProgress = 1f;
        private const int NextButtonsState = 0;
        private const int InboxButtonsState = 1;
        private const int InboxTextHiddenState = 0;
        private const int InboxTextVisibleState = 1;

        [SerializeField]
        private RadioGetRewardsDialogContainer _container;
        private RadioDefenceStateViewDescription _viewDescription;
        private Arguments _arguments;

        // PORTED_RVA: 0x4ed02c0
        protected override string AppearAnimation => "BattlePassRewardOpen";

        // PORTED_RVA: 0x4ed0300
        protected override string HideAnimation => "BattlePassRewardClose";

        // PORTED_RVA: 0x4ed0340
        protected override void OnInit()
        {
            base.OnInit();
            _viewDescription = ResolveViewDescription();
            _container.CloseButton.onClick.AddListener(Hide);
            _container.InboxButton.onClick.AddListener(OnInboxClick);
            if (_container.NextButton != null)
            {
                _container.NextButton.onClick.AddListener(Hide);
            }
        }

        // PORTED_RVA: 0x4ed0614
        protected override void OnSetupParams()
        {
            base.OnSetupParams();
            _arguments = new Arguments();
            _arguments.AddEntity("player", _manager.Player);
            _arguments.AddEntity("location", _manager.EntityContext.Location);
            bool isVictory = GetParam(OutcomeParam, DefeatOutcome) == VictoryOutcome;

            string failReason;
            RadioDefenceDifficultyDescription difficulty;
            IReward firstVictoryLoot;
            float progress;
            string lootId;
            if (!isVictory)
            {
                failReason = ResolveFailReason();
                difficulty = ResolveDifficulty();
                double rawProgress = ReadResourceValue(_viewDescription != null ? _viewDescription.ProgressResourceId : null);
                progress = Mathf.Clamp01((float)rawProgress);
                firstVictoryLoot = null;
                lootId = difficulty != null ? difficulty.DefeatLootId : null;
            }
            else
            {
                failReason = string.Empty;
                difficulty = ResolveDifficulty();
                firstVictoryLoot = IsFirstVictory(difficulty)
                    ? ResolveReward(difficulty != null ? difficulty.FirstVictoryLootId : null)
                    : null;
                progress = VictoryProgress;
                lootId = difficulty != null ? difficulty.VictoryLootId : null;
            }

            IReward loot = ResolveReward(lootId);
            bool hasFirstVictoryLoot = RadioDefenceRewards.Draw(_manager, _container.UnlockItemRewardGroup, _container.UnlockItemRewardCells, firstVictoryLoot, _arguments);
            bool hasMainLoot = RadioDefenceRewards.Draw(_manager, _container.InboxItemRewardGroup, _container.InboxItemRewardCells, loot, _arguments);
            DrawHeader(isVictory);
            DrawStats(isVictory, progress);
            ChangeStateForRewardGroup();
            DrawInboxButton(hasFirstVictoryLoot || hasMainLoot);
            int difficultyLevel = difficulty != null ? difficulty.Level : -1;
            SendFinishDefenceAnalytic(isVictory, progress, difficultyLevel, loot, firstVictoryLoot, failReason);
        }

        // PORTED_RVA: 0x4ed1390
        private void DrawInboxButton(bool hasRewards)
        {
            if (_container.ButtonsState != null)
            {
                _container.ButtonsState.State = hasRewards ? InboxButtonsState : NextButtonsState;
            }

            if (_container.InboxTextState != null)
            {
                _container.InboxTextState.State = hasRewards ? InboxTextVisibleState : InboxTextHiddenState;
            }
        }

        // PORTED_RVA: 0x4ed0e54
        private void DrawHeader(bool isVictory)
        {
            if (_container.HeaderText == null)
            {
                return;
            }

            string term = isVictory
                ? (_viewDescription != null ? _viewDescription.VictoryHeaderTermId : null)
                : (_viewDescription != null ? _viewDescription.DefeatHeaderTermId : null);
            if (!string.IsNullOrEmpty(term))
            {
                string.IsNullOrEmpty(LocalizationManager.GetTermTranslation(term, true));
                _container.HeaderText.SetTerm(term);
            }
        }

        // PORTED_RVA: 0x4ed0f88
        private void DrawStats(bool isVictory, float progress)
        {
            int enemiesKilled = Mathf.Max(0, (int)ReadResourceValue(_viewDescription != null ? _viewDescription.EnemiesKilledResourceId : null));
            if (_container.EnemiesKilledText != null)
            {
                _container.EnemiesKilledText.text = FormatTerm(EnemiesKilledTerm, enemiesKilled);
            }

            if (_container.ProgressText != null)
            {
                _container.ProgressText.text = FormatTerm(ProgressTerm, (int)Math.Round(progress * 100f));
            }

            if (_container.ProgressFill != null)
            {
                _container.ProgressFill.fillAmount = Mathf.Clamp01(progress);
            }
        }

        // PORTED_RVA: 0x4ed122c
        private void ChangeStateForRewardGroup()
        {
            if (_container.UnlockItemRewardGroup == null || _container.InboxItemRewardGroup == null)
            {
                return;
            }

            bool unlockActive = _container.UnlockItemRewardGroup.activeSelf;
            bool inboxActive = _container.InboxItemRewardGroup.activeSelf;
            if (!unlockActive && !inboxActive)
            {
                _container.StateRewards.State = 0;
            }
            else if (unlockActive != inboxActive)
            {
                _container.StateRewards.State = 1;
            }
            else
            {
                _container.StateRewards.State = 2;
            }
        }

        // PORTED_RVA: 0x4ed18d0
        private static string FormatTerm(string term, int value)
        {
            string translation = LocalizationManager.GetTermTranslation(term, true);
            string format = string.IsNullOrEmpty(translation) ? term : translation;
            return format.Contains("{0}")
                ? string.Format(format, value)
                : string.Format("{0}: {1}", format, value);
        }

        // PORTED_RVA: 0x4ed1a08
        protected override void OnNativeReturn()
        {
            Hide();
        }

        // PORTED_RVA: 0x4ed1a10
        protected override IAwaiter<(bool, object)> GetResult()
        {
            return CompletedAwaiter.Default<(bool, object)>();
        }

        // PORTED_RVA: 0x4ed1aa4
        protected override void OnDispose()
        {
            _container.CloseButton.onClick.RemoveListener(Hide);
            _container.InboxButton.onClick.RemoveListener(OnInboxClick);
            if (_container.NextButton != null)
            {
                _container.NextButton.onClick.RemoveListener(Hide);
            }
        }

        // PORTED_RVA: 0x4ed1c24
        private void OnInboxClick()
        {
            Hide();
            _manager.ModelView.DialogsModel.ShowDialogAsync(new DialogParams(InboxDialogId));
        }

        // PORTED_RVA: 0x4ed0a0c
        private RadioDefenceDifficultyDescription ResolveDifficulty()
        {
            if (_viewDescription == null)
            {
                return null;
            }

            int level = (int)ReadResourceValue(_viewDescription.LastLevelResourceId);
            if (level < 0 || level >= _viewDescription.Difficulties.Count)
            {
                return null;
            }

            return _viewDescription.Difficulties[level];
        }

        // PORTED_RVA: 0x4ed0ce8
        private bool IsFirstVictory(RadioDefenceDifficultyDescription difficulty)
        {
            if (difficulty == null)
            {
                return false;
            }

            int startLevel = (int)ReadResourceValue(_viewDescription.StartLevelResourceId);
            return startLevel == difficulty.Level;
        }

        // PORTED_RVA: 0x4ed18a8
        private int ReadResource(string resourceId)
        {
            return (int)ReadResourceValue(resourceId);
        }

        // PORTED_RVA: 0x4ed0b7c
        private double ReadResourceValue(string resourceId)
        {
            if (!string.IsNullOrEmpty(resourceId) && _manager.Player.Resources.TryGetValue(resourceId, out IResource resource))
            {
                return resource.GetAmount();
            }

            return -1d;
        }

        // PORTED_RVA: 0x4ed0d3c
        private IReward ResolveReward(string rewardId)
        {
            if (string.IsNullOrEmpty(rewardId))
            {
                return null;
            }

            return _manager.References.Rewards.TryGetValue(rewardId, out var container)
                ? container.Reward
                : null;
        }

        // PORTED_RVA: 0x4ed148c
        private void SendFinishDefenceAnalytic(bool isVictory, float progress, int difficultyLevel, IReward loot, IReward firstVictoryLoot, string failReason)
        {
            string action = isVictory ? "defense_finish" : "defense_fail";
            LocationModel location = _manager.EntityContext.Location;
            int basePower = location != null ? location.CalcBasePower() : 0;
            List<SingleRewardInfo> rewardInfos = new List<SingleRewardInfo>();
            if (loot != null)
            {
                rewardInfos.AddRange(RewardInfoCalculator.GetInfo(loot, _manager, _arguments));
            }

            if (firstVictoryLoot != null)
            {
                rewardInfos.AddRange(RewardInfoCalculator.GetInfo(firstVictoryLoot, _manager, _arguments));
            }

            int currency1 = GetRewardAmount(rewardInfos, _viewDescription != null ? _viewDescription.FirstCurrencyStackId : null);
            int currency2 = GetRewardAmount(rewardInfos, _viewDescription != null ? _viewDescription.SecondCurrencyStackId : null);
            Dictionary<string, object> additionalFields = new Dictionary<string, object>();
            additionalFields.Add("sublabel_2", basePower.ToString());
            additionalFields.Add("sublabel_3", ((int)Math.Round(progress * 100f)).ToString());
            additionalFields.Add("value_1", currency2);
            _manager.AnalyticsManager.CustomTrack(true, true, "halloween_2026", action, difficultyLevel.ToString(), currency1, failReason, additionalFields);
            _manager.AnalyticsManager.RadioDefenceStats?.SendRunSummary(isVictory, difficultyLevel, currency1, currency2);
        }

        // PORTED_RVA: 0x4ed092c
        private string ResolveFailReason()
        {
            string param = GetParam(FailReasonParam, string.Empty);
            if (!string.IsNullOrEmpty(param))
            {
                return param;
            }

            var stats = _manager.AnalyticsManager.RadioDefenceStats;
            if (stats != null)
            {
                return stats.GetFailCause(false);
            }

            return InterruptedFailReason;
        }

        // PORTED_RVA: 0x4ed1cfc
        private static int GetRewardAmount(IReadOnlyList<SingleRewardInfo> rewardInfos, string rewardId)
        {
            if (rewardInfos == null || string.IsNullOrEmpty(rewardId))
            {
                return 0;
            }

            double sum = 0d;
            foreach (SingleRewardInfo info in rewardInfos)
            {
                if (info.Id == rewardId)
                {
                    sum += info.Amount;
                }
            }

            return (int)Math.Round((float)sum);
        }

        // PORTED_RVA: 0x4ed04ec
        private RadioDefenceStateViewDescription ResolveViewDescription()
        {
            string contentViewId = _description != null && _description.Params != null
                ? _description.Params.GetString(ContentViewParam, string.Empty)
                : null;
            if (string.IsNullOrEmpty(contentViewId))
            {
                return null;
            }

            return _manager.References.ContentViews.TryGetValue(contentViewId, out var contentView)
                ? new RadioDefenceStateViewDescription(contentView.ParamsNode)
                : null;
        }

        // PORTED_RVA: 0x4ed25f8
        public RadioGetRewardsDialog()
        {
        }
    }
}
