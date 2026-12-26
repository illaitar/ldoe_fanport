// PORTED_CLASS: Assets.Core.Game.Dialogs.Radio.RadioDefenceModel
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using Assets.Core.Game.Dialogs.Radio.RadioStates;
using Assets.Core.Manager;
using Assets.Core.Models.Actions;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.DomainSpecificLanguage.Price.SyncPrices;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Assets.Core.Models.Resources;
using Assets.Core.Models.Users;
using LocalPackages.Producer.Runtime;

namespace Assets.Core.Game.Dialogs.Radio
{
    public sealed class RadioDefenceModel
    {
        public const string DifficultyKey = "difficulty";
        public const string DurationKey = "defence_duration";
        public const string VictoryLootKey = "victory_loot";
        public const string DefeatLootKey = "defeat_loot";
        public const string ProgressRewardKey = "progress_reward";
        public const string FirstVictoryLootKey = "first_victory_loot";
        public const string LevelArgument = "defence_level";
        private const string EmptyRewardId = "empty_reward";

        private readonly GameManager _manager;
        private readonly Arguments _arguments;
        private readonly IResource _levelResource;
        private readonly IResource _attemptsResource;
        private readonly IActionDescription[] _startActions;
        private readonly ISyncPriceAction _refillAction;
        private int _selectedLevel;

        // PORTED_RVA: 0x4eca83c
        // PORTED_RVA: 0x4eca8d8
        public event Action Changed = delegate { };

        // PORTED_RVA: 0x4eca974
        public RadioDefenceStateViewDescription ViewDescription { get; }

        // PORTED_RVA: 0x4eca0f8
        public IReadOnlyList<RadioDefenceDifficultyDescription> Difficulties => ViewDescription.Difficulties;

        // PORTED_RVA: 0x4ecb1e8
        public int UnlockedLevel => _levelResource != null ? (int)_levelResource.GetAmount() : 0;

        // PORTED_RVA: 0x4ecb0f8
        public int MaxUnlockedLevel => Math.Min(UnlockedLevel, ViewDescription.Difficulties.Count - 1);

        // PORTED_RVA: 0x4ecb2ac
        public int UnlockedCount => Math.Min(UnlockedLevel + 1, ViewDescription.Difficulties.Count);

        // PORTED_RVA: 0x4ecb39c
        public int AttemptsLeft => _attemptsResource != null ? (int)_attemptsResource.GetAmount() : 0;

        // PORTED_RVA: 0x4ecb460
        public int AttemptsMax => _attemptsResource is IMaximizedResource maximized ? (int)maximized.Maximum : 0;

        // PORTED_RVA: 0x4ecb524
        public TimeSpan AttemptsResetIn
        {
            get
            {
                string timerId = ViewDescription.AttemptsResetTimerId;
                if (string.IsNullOrEmpty(timerId))
                {
                    return TimeSpan.Zero;
                }

                return _manager.EntityContext.GlobalTimersModelView.GlobalTimers.TryGetValue(timerId, out var timer)
                    ? timer.GetActivityInfo().Item2
                    : TimeSpan.Zero;
            }
        }

        // PORTED_RVA: 0x4ecb6c4
        public bool IsRunning => _manager.Player.Context.ProducerManager.IsAnyRunning(ViewDescription.ProducerId);

        // PORTED_RVA: 0x4eca110
        public int BasePower
        {
            get
            {
                LocationModel location = _manager.EntityContext.Location;
                if (location == null || location.BuilderModel == null)
                {
                    return 0;
                }

                double sum = 0d;
                foreach (IBuilding building in location.BuilderModel.IterateBuildings())
                {
                    sum += building.Description.Power;
                }

                return (int)Math.Round(sum);
            }
        }

        // PORTED_RVA: 0x4ecb70c
        public int SelectedLevel => _selectedLevel;

        // PORTED_RVA: 0x4ecb714
        public RadioDefenceDifficultyDescription Selected => _selectedLevel >= 0 && _selectedLevel < ViewDescription.Difficulties.Count
            ? ViewDescription.Difficulties[_selectedLevel]
            : null;

        // PORTED_RVA: 0x4ecb860
        public bool CanStart => CanStartLevel(_selectedLevel);

        // PORTED_RVA: 0x4ecbbfc
        public bool CanRefillAttempts => _refillAction != null && _refillAction.CheckRequirement(_manager.Player, _arguments);

        // PORTED_RVA: 0x4ecbcd0
        public bool CanAffordRefill => _refillAction != null && _refillAction.CheckPrice(_manager.Player, _arguments);

        // PORTED_RVA: 0x4ecbda4
        public double RefillPrice => _refillAction != null ? _refillAction.SyncPrice.GetAmount(_manager.Player, _arguments) : 0d;

        // PORTED_RVA: 0x4ecbef4
        public string RefillCurrencyId => _refillAction != null ? _refillAction.SyncPrice.ResourceId : null;

        // PORTED_RVA: 0x4eca97c
        public RadioDefenceModel(GameManager manager, Arguments arguments, RadioDefenceStateViewDescription viewDescription)
        {
            _manager = manager;
            _arguments = arguments;
            ViewDescription = viewDescription;
            _levelResource = TryResolveResource(viewDescription.LevelResourceId);
            _attemptsResource = TryResolveResource(viewDescription.AttemptsResourceId);
            _startActions = new IActionDescription[viewDescription.Difficulties.Count];
            for (int i = 0; i < _startActions.Length; i++)
            {
                RadioDefenceDifficultyDescription difficulty = viewDescription.Difficulties[i];
                _manager.References.Actions.TryGetValue(difficulty.StartActionId, out _startActions[i]);
                _ = string.IsNullOrEmpty(difficulty.ProducerId);
                VerifyRewardId(i, VictoryLootKey, difficulty.VictoryLootId);
                VerifyRewardId(i, DefeatLootKey, difficulty.DefeatLootId);
                VerifyRewardId(i, ProgressRewardKey, difficulty.ProgressRewardId);
                VerifyRewardId(i, FirstVictoryLootKey, difficulty.FirstVictoryLootId);
            }

            if (!string.IsNullOrEmpty(viewDescription.RefillPriceActionId))
            {
                _manager.References.SyncActions.TryGetValue(viewDescription.RefillPriceActionId, out _refillAction);
            }

            if (!string.IsNullOrEmpty(viewDescription.AttemptsResetTimerId))
            {
                _manager.EntityContext.GlobalTimersModelView.GlobalTimers.ContainsKey(viewDescription.AttemptsResetTimerId);
            }

            if (_levelResource != null)
            {
                _levelResource.AmountChanged += OnResourceAmountChanged;
            }

            if (_attemptsResource != null)
            {
                _attemptsResource.AmountChanged += OnResourceAmountChanged;
            }

            _selectedLevel = MaxUnlockedLevel;
        }

        // PORTED_RVA: 0x4ec9ec0
        public bool IsUnlocked(int level)
        {
            if (level >= 0 && level < ViewDescription.Difficulties.Count)
            {
                return level <= UnlockedLevel;
            }

            return false;
        }

        // PORTED_RVA: 0x4eca514
        public bool IsCompleted(int level)
        {
            if (level >= 0 && level < ViewDescription.Difficulties.Count)
            {
                return level < UnlockedLevel;
            }

            return false;
        }

        // PORTED_RVA: 0x4ecb868
        public bool CanStartLevel(int level)
        {
            if (!IsUnlocked(level))
            {
                return false;
            }

            IActionDescription action = _startActions[level];
            return action != null && action.Check(_manager.Player, _arguments);
        }

        // PORTED_RVA: 0x4ec9f94
        public bool TrySelect(int level)
        {
            bool unlocked = IsUnlocked(level);
            if (unlocked && _selectedLevel != level)
            {
                _selectedLevel = level;
                Changed();
            }

            return unlocked;
        }

        // PORTED_RVA: 0x4eca7e0
        public IReward GetVictoryLoot(int level)
        {
            RadioDefenceDifficultyDescription difficulty = GetDifficulty(level);
            return ResolveReward(difficulty != null ? difficulty.VictoryLootId : null);
        }

        // PORTED_RVA: 0x4ecbbcc
        public IReward GetDefeatLoot(int level)
        {
            RadioDefenceDifficultyDescription difficulty = GetDifficulty(level);
            return ResolveReward(difficulty != null ? difficulty.DefeatLootId : null);
        }

        // PORTED_RVA: 0x4eca4e4
        public IReward GetFirstVictoryLoot(int level)
        {
            RadioDefenceDifficultyDescription difficulty = GetDifficulty(level);
            return ResolveReward(difficulty != null ? difficulty.FirstVictoryLootId : null);
        }

        // PORTED_RVA: 0x4ecc01c
        public bool TryRefillAttempts(string placeAnalytics, Action executed, Action failed)
        {
            if (_refillAction == null)
            {
                return false;
            }

            return _refillAction.Make(placeAnalytics, _manager.Player, delegate
            {
                OnRefillExecuted(executed);
            }, failed, _arguments);
        }

        // PORTED_RVA: 0x4ecc1b8
        private static void OnRefillExecuted(Action executed)
        {
            CryptoManager.SetForcedSave();
            executed?.Invoke();
        }

        // PORTED_RVA: 0x4ecc22c
        public bool TryStart(int level)
        {
            if (!TrySelect(level))
            {
                return false;
            }

            return TryStart();
        }

        // PORTED_RVA: 0x4ecc254
        public bool TryStart()
        {
            if (!CanStartLevel(_selectedLevel))
            {
                return false;
            }

            RadioDefenceDifficultyDescription selected = Selected;
            _arguments.AddDouble(LevelArgument, _selectedLevel);
            _arguments.AddDouble(DurationKey, selected.Duration);
            _startActions[_selectedLevel].Make(_manager.Player, _arguments);

            ProducerManager manager = _manager.ProducerService.Manager;
            ProducerScope scope = _manager.ProducerService.Scopes.ForLocation(_manager.EntityContext.Location);
            Dictionary<string, object> overrides = new Dictionary<string, object>();
            overrides[DifficultyKey] = selected.ProducerId;
            overrides[DurationKey] = (float)selected.Duration;
            overrides[VictoryLootKey] = selected.VictoryLootId;
            overrides[DefeatLootKey] = selected.DefeatLootId;
            overrides[ProgressRewardKey] = selected.ProgressRewardId;
            overrides[FirstVictoryLootKey] = IsCompleted(_selectedLevel) ? EmptyRewardId : selected.FirstVictoryLootId;
            manager.StartUnique(ViewDescription.ProducerId, scope, new ProducerStartArgs(overrides));
            SendStartDefenceAnalytic(_selectedLevel);
            Changed();
            return true;
        }

        // PORTED_RVA: 0x4ecc614
        private void SendStartDefenceAnalytic(int difficulty)
        {
            Dictionary<string, object> additionalFields = new Dictionary<string, object>();
            additionalFields.Add("sublabel_2", BasePower.ToString());
            _manager.AnalyticsManager.CustomTrack(true, true, "halloween_2026", "defense_start", difficulty.ToString(), 1, string.Empty, additionalFields);
        }

        // PORTED_RVA: 0x4ecb070
        private void VerifyRewardId(int level, string field, string rewardId)
        {
            if (!string.IsNullOrEmpty(rewardId))
            {
                _manager.References.Rewards.ContainsKey(rewardId);
            }
        }

        // PORTED_RVA: 0x4ecb96c
        private RadioDefenceDifficultyDescription GetDifficulty(int level)
        {
            if (level >= 0 && level < ViewDescription.Difficulties.Count)
            {
                return ViewDescription.Difficulties[level];
            }

            return null;
        }

        // PORTED_RVA: 0x4ecbab4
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

        // PORTED_RVA: 0x4ecc76c
        public void Refresh()
        {
            if (!IsUnlocked(_selectedLevel))
            {
                _selectedLevel = MaxUnlockedLevel;
            }

            Changed();
        }

        // PORTED_RVA: 0x4ecc7ac
        public void Dispose()
        {
            if (_levelResource != null)
            {
                _levelResource.AmountChanged -= OnResourceAmountChanged;
            }

            if (_attemptsResource != null)
            {
                _attemptsResource.AmountChanged -= OnResourceAmountChanged;
            }
        }

        // PORTED_RVA: 0x4ecaf78
        private IResource TryResolveResource(string resourceId)
        {
            if (string.IsNullOrEmpty(resourceId))
            {
                return null;
            }

            return _manager.Player.Resources.TryGetValue(resourceId, out IResource resource)
                ? resource
                : null;
        }

        // PORTED_RVA: 0x4ecc93c
        private void OnResourceAmountChanged(IResource resource, double oldValue, double newValue)
        {
            Changed();
        }
    }
}
