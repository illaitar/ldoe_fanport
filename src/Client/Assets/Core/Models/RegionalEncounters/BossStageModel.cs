// PORTED_CLASS: Assets.Core.Models.RegionalEncounters.BossStageModel
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Extensions;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Identified;
using Assets.Core.Models.Model;
using Assets.Core.Models.QuestsNew;
using Assets.Core.Models.Resources;
using Assets.Core.Models.SerializableModels;
using Assets.Core.Models.Users.LocalTimers;
using Client.Models.Common;
using Extensions;

namespace Assets.Core.Models.RegionalEncounters
{
    public sealed class BossStageModel : IStageModel, IModel, ISerializableObject, IUpdated, IIdentified
    {
        private readonly EntityContext _context;
        private readonly BossStageDescription _description;
        private readonly IDebugLogger _logger;
        private int _totalBossKillsCount;
        private bool _forcedTransitionToNextCycleAllowed;
        private IFixedLocalTimer _endOfCycleTimer;

        // PORTED_RVA: 0x5e0d8f8
        // PORTED_RVA: 0x5e0d994
        public event Action Changed = delegate { };

        // PORTED_RVA: 0x5e08214
        // PORTED_RVA: 0x5e08664
        public event Action<double> BossKilled = delegate { };

        public string Id
        {
            // PORTED_RVA: 0x5e0da30
            get => _description.Id;
        }

        public bool IsSerializable
        {
            // PORTED_RVA: 0x5e0da48
            get => true;
        }

        public bool IsCompleted
        {
            // PORTED_RVA: 0x5e0da50
            get => !IsBossLocationEntered && IsNextCycleTransitionReady;
        }

        public bool IsBossCompleted
        {
            // PORTED_RVA: 0x5e08a70
            get => _context.Player.QuestsCollection.IsQuestComplete(_description.Quest);
        }

        public int TotalBossKillsCount
        {
            // PORTED_RVA: 0x5e0db8c
            get => _totalBossKillsCount;
        }

        public ILocalTimer EndOfCycleTimer
        {
            // PORTED_RVA: 0x5e0db94
            get => _endOfCycleTimer;
        }

        private bool IsNextCycleTransitionReady
        {
            // PORTED_RVA: 0x5e0dac4
            get => (_endOfCycleTimer?.IsCompleted ?? IsBossCompleted) || _forcedTransitionToNextCycleAllowed;
        }

        private bool IsBossLocationEntered
        {
            // PORTED_RVA: 0x5e0da78
            get => _context.Player.GlobalMapMovement.GlobalMapLocationDescription.Id == _description.Location;
        }

        // PORTED_RVA: 0x5e08c94
        public BossStageModel(EntityContext context, IDictionary<string, object> initNode, BossStageDescription description, IDebugLogger logger)
        {
            _context = context;
            _description = description;
            _logger = logger;
            _totalBossKillsCount = initNode.GetInt("total_boss_kills_count", 0);
        }

        // PORTED_RVA: 0x5e0db9c
        void IStageModel.Reset()
        {
            _totalBossKillsCount = 0;
            _forcedTransitionToNextCycleAllowed = false;
            _context.LocalTimersStorage.ReleaseTimer(_description.EndOfCycleLocalTimerId);
            TryCancelActiveBossQuest();
            CallChanged();
        }

        // PORTED_RVA: 0x5e0dc20
        public void SetDependencies()
        {
            if (!_context.Player.QuestsCollection.GetQuestInfo(_description.Quest).InProgress)
            {
                StartBossQuest();
            }
        }

        // PORTED_RVA: 0x5e0dbfc
        public void ResetDependencies()
        {
            TryCancelActiveBossQuest();
        }

        // PORTED_RVA: 0x5e0de08
        void IStageModel.Start()
        {
            _context.GlobalMap.ReloadLocation(_context.Player, _description.Location);
            StartBossQuest();
            CallChanged();
        }

        // PORTED_RVA: 0x5e0de90
        void IStageModel.Attach()
        {
            if (_description.EndOfCycleLocalTimerDuration != null)
            {
                _endOfCycleTimer = _context.LocalTimersStorage.RentFixedTimer(_description.EndOfCycleLocalTimerId, _description.EndOfCycleLocalTimerDuration.Amount);
            }

            _context.Player.QuestsCollection.QuestCompleted += OnQuestCompleted;
        }

        // PORTED_RVA: 0x5e0dff0
        void IUpdated.Update(double deltaTime)
        {
            _ = _endOfCycleTimer?.IsCompleted;
        }

        // PORTED_RVA: 0x5e0e09c
        private void OnQuestCompleted(string questId)
        {
            if (questId != _description.Quest)
            {
                return;
            }

            _totalBossKillsCount++;
            if (_description.AdditionalResourceAmount > 0.0 && _description.Region.TryGetAdditionalResource(_context, out IResource additionalResource))
            {
                additionalResource.AddAmount(_description.AdditionalResourceAmount);
            }

            if (_endOfCycleTimer != null && _description.EndOfCycleLocalTimerDuration.AfterBossKillAmount.HasValue)
            {
                _endOfCycleTimer.Reset(_description.EndOfCycleLocalTimerDuration.AfterBossKillAmount.Value);
            }

            CallBossKilled(_description.AdditionalResourceAmount);
        }

        // PORTED_RVA: 0x5e09fc8
        public void AllowForcedTransitionToNextCycle()
        {
            _forcedTransitionToNextCycleAllowed = true;
        }

        // PORTED_RVA: 0x5e0dd0c
        private void StartBossQuest()
        {
            QuestsCollection quests = _context.Player.QuestsCollection;
            if (IsBossCompleted)
            {
                quests.RestartQuest(_description.Quest);
            }
            else
            {
                quests.StartNewQuest(_description.Quest);
            }
        }

        // PORTED_RVA: 0x5e0dd88
        private void TryCancelActiveBossQuest()
        {
            QuestsCollection quests = _context.Player.QuestsCollection;
            if (!IsBossCompleted && quests.ContainsQuest(_description.Quest))
            {
                quests.CancelQuest(_description.Quest);
            }
        }

        // PORTED_RVA: 0x5e0dc00
        private void CallChanged()
        {
            Changed();
        }

        // PORTED_RVA: 0x5e0e328
        private void CallBossKilled(double additionalResourceAmount)
        {
            BossKilled(additionalResourceAmount);
        }

        // PORTED_RVA: 0x5e0e348
        void IStageModel.Detach()
        {
            _context.Player.QuestsCollection.QuestCompleted -= OnQuestCompleted;
            if (_endOfCycleTimer != null)
            {
                _context.LocalTimersStorage.ReleaseTimer(_endOfCycleTimer.Id);
                _endOfCycleTimer = null;
            }

            _forcedTransitionToNextCycleAllowed = false;
            TryCancelActiveBossQuest();
        }

        // PORTED_RVA: 0x5e0e4b0
        public void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            writer.WriteKeyValue("total_boss_kills_count", _totalBossKillsCount);
            writer.WriteDictionaryEnd();
        }
    }
}
