// PORTED_CLASS: Assets.Core.Models.RegionalEncounters.RegionalEncountersModel
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Any;
using Assets.Core.Extensions;
using Assets.Core.Game.Dialogs.OverlayDialogs.CurrencyLimitWarningDialog;
using Assets.Core.Game.Shop.RewardInfo;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Identified;
using Assets.Core.Models.Model;
using Assets.Core.Models.Resources;
using Assets.Core.Models.SerializableModels;
using Assets.Core.Models.Users.LocalTimers;
using Client.Models.Users.EventModel;
using Extensions;
using Framework.Legacy.Core.Awaiter;
using Models.Model.GlobalTimers;

namespace Assets.Core.Models.RegionalEncounters
{
    public sealed class RegionalEncountersModel : IEventModel, IModel, ISerializableObject, IIdentified
    {
        public enum BossState
        {
            Locked = 0,
            Unlocked = 1,
            Killed = 2,
        }

        private readonly EntityContext _entityContext;
        private readonly EncountersStageModel _encountersStageModel;
        private readonly BossStageModel _bossStageModel;
        private readonly IModelAdapter _modelAdapter;
        private readonly IStagesExecutor _stagesExecutor;
        private readonly RegionalEncountersAnalyticsSender _analyticsSender;
        private readonly IAvailabilityObserver _availableObserver;
        private bool _isModelExist;
        private readonly string _activeStage;

        // PORTED_RVA: 0x5e08714
        // PORTED_RVA: 0x5e087b0
        public event Action Changed = delegate { };

        // PORTED_RVA: 0x5dfe4a0
        // PORTED_RVA: 0x5dfe7c4
        public event Action<RegionalEncountersModel> AvailableCompleted = delegate { };

        // PORTED_RVA: 0x5dfe550
        // PORTED_RVA: 0x5dfe874
        public event Action<RegionalEncountersModel> AvailableIncompleted = delegate { };

        public event Action<EncountersStageDescription, ValueTuple<string, string, int, double>> ActiveEncounterCompleted
        {
            // PORTED_RVA: 0x5dfe600
            add => _encountersStageModel.ActiveEncounterCompleted += value;
            // PORTED_RVA: 0x5dfe924
            remove => _encountersStageModel.ActiveEncounterCompleted -= value;
        }

        public event Action<EncountersStageDescription, ValueTuple<string, string>> ActiveEncounterCancelled
        {
            // PORTED_RVA: 0x5e0884c
            add => _encountersStageModel.ActiveEncounterCancelled += value;
            // PORTED_RVA: 0x5e08864
            remove => _encountersStageModel.ActiveEncounterCancelled -= value;
        }

        public event Action<EncountersStageDescription, ValueTuple<string, string>> ActiveEncounterExpired
        {
            // PORTED_RVA: 0x5e0887c
            add => _encountersStageModel.ActiveEncounterExpired += value;
            // PORTED_RVA: 0x5e08894
            remove => _encountersStageModel.ActiveEncounterExpired -= value;
        }

        // PORTED_RVA: 0x5e088ac
        // PORTED_RVA: 0x5e0895c
        public event Action<BossState> BossStateChanged = delegate { };

        // PORTED_RVA: 0x5e08a0c
        public string Id { get; }

        public bool IsSerializable
        {
            // PORTED_RVA: 0x5e08a14
            get => true;
        }

        // PORTED_RVA: 0x5e08a1c
        public RegionDescription Description { get; }

        // PORTED_RVA: 0x5e08a24
        // PORTED_RVA: 0x5e08a2c
        public BossState CurrentBossState { get; private set; }

        public bool IsBossAccessUnlocked
        {
            // PORTED_RVA: 0x5dfd8b8
            get => _encountersStageModel.IsCompleted;
        }

        public bool IsBossKilled
        {
            // PORTED_RVA: 0x5e08a34
            get => _encountersStageModel.IsCompleted && _bossStageModel != null && _bossStageModel.IsBossCompleted;
        }

        public ValueTuple<int, int> BossPointsInPeriod
        {
            // PORTED_RVA: 0x5e08ab0
            get => _encountersStageModel.BossPointsInPeriod;
        }

        public ValueTuple<int, int> BossPointsInCycle
        {
            // PORTED_RVA: 0x5e08ac8
            get => _encountersStageModel.BossPointsInCycle;
        }

        public IReadOnlyDictionary<string, string> ActiveEncounters
        {
            // PORTED_RVA: 0x5dfd158
            get => _encountersStageModel.ActiveEncounters;
        }

        public IReadOnlyDictionary<string, int> CompletedEncountersCooldowns
        {
            // PORTED_RVA: 0x5e08ae0
            get => _encountersStageModel.CompletedEncountersCooldowns;
        }

        public IGlobalTimer NextEncountersResetTimer
        {
            // PORTED_RVA: 0x5e08af8
            get => _encountersStageModel.NextEncountersResetTimer;
        }

        public ILocalTimer EndOfCycleTimer
        {
            // PORTED_RVA: 0x5e08b10
            get => _bossStageModel?.EndOfCycleTimer;
        }

        public int TotalCompletedEncountersCount
        {
            // PORTED_RVA: 0x5e08b28
            get => _encountersStageModel.TotalCompletedEncountersCount;
        }

        public int VisitedLocationsCount
        {
            // PORTED_RVA: 0x5e08b40
            get => _encountersStageModel.VisitedLocationsCount;
        }

        public ValueTuple<int, int> DespawnedVisitedLocationsCount
        {
            // PORTED_RVA: 0x5e08b58
            get => _encountersStageModel.DespawnedVisitedLocationsCount;
        }

        public int TotalBossKillsCount
        {
            // PORTED_RVA: 0x5e08b70
            get => _bossStageModel?.TotalBossKillsCount ?? 0;
        }

        public bool Available
        {
            // PORTED_RVA: 0x5dfd0b4
            get => _availableObserver.Check();
        }

        public bool HasLeftoverState
        {
            // PORTED_RVA: 0x5e08b88
            get => _encountersStageModel.ActiveEncounters.Count > 0 || _encountersStageModel.VisitedLocationsCount > 0;
        }

        // PORTED_RVA: 0x5e08c5c
        public EventModelContext Context { get; }

        // PORTED_RVA: 0x5e08c64
        // PORTED_RVA: 0x5e08c6c
        public bool IsNextCycleTransitionAllowed { get; private set; }

        // PORTED_RVA: 0x5e08c74
        public IDebugLogger Logger { get; }

        public GlobalMapEventsHandler GlobalMapEventsHandler
        {
            // PORTED_RVA: 0x5e08c7c
            get => _encountersStageModel.GlobalMapEventsHandler;
        }

        // PORTED_RVA: 0x5e02f7c
        public RegionalEncountersModel(EventModelContext context, IDictionary<string, object> initNode, RegionalEncountersModelDescription eventModelDescription)
        {
            Id = eventModelDescription.Id;
            Context = context;
            _entityContext = context.Player.Context;
            _availableObserver = context.AvailabilityObserver;
            Description = _entityContext.References.Regions[eventModelDescription.RegionId];
            IsNextCycleTransitionAllowed = initNode.GetBool("is_next_cycle_transition_allowed", false);
            _isModelExist = initNode.ContainsKey(Description.EncountersStage.Id);

            _encountersStageModel = new EncountersStageModel(
                _entityContext,
                initNode.TryGetNode(Description.EncountersStage.Id),
                Description.EncountersStage,
                Logger);

            _bossStageModel = Description.BossStage != null
                ? new BossStageModel(_entityContext, initNode.TryGetNode(Description.BossStage.Id), Description.BossStage, Logger)
                : null;

            IModelAdapter[] adapters = _bossStageModel != null
                ? new IModelAdapter[]
                {
                    new NextCycleTransitionAllowedAdapter(this, initNode, Description.BossStage.Id),
                    new MissingBossKillQuestAdapter(_entityContext, Description, this, _encountersStageModel, _bossStageModel),
                }
                : Array.Empty<IModelAdapter>();

            _modelAdapter = new CompositeModelAdapter(adapters);

            switch (Description.StagesExecutionMode)
            {
                case RegionDescription.ExecutionMode.Single:
                    _stagesExecutor = new SingleStagesExecutor(_encountersStageModel, _bossStageModel);
                    break;
                case RegionDescription.ExecutionMode.Additive:
                    _stagesExecutor = new AdditiveStagesExecutor(_encountersStageModel, _bossStageModel);
                    break;
                case RegionDescription.ExecutionMode.OnlyEncounters:
                    _stagesExecutor = new OnlyEncountersStagesExecutor(_encountersStageModel);
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }

            _activeStage = initNode.GetString("active_stage", _stagesExecutor.TargetStageModel.Id);
            _analyticsSender = new RegionalEncountersAnalyticsSender(_entityContext.AnalyticsManager, this, _encountersStageModel, _bossStageModel);
            CurrentBossState = CalculateActualBossState();
        }

        // PORTED_RVA: 0x5e08ef8
        void IEventModel.Reset()
        {
            IsNextCycleTransitionAllowed = false;
            _isModelExist = false;
            _stagesExecutor.Reset();
        }

        // PORTED_RVA: 0x5e08fa4
        void IEventModel.Init()
        {
            SyncActiveStage();
            _stagesExecutor.Activate();
            _stagesExecutor.ModelChanged += CallChanged;
            _modelAdapter.Activate();
            _encountersStageModel.GlobalMapEventsHandler.Activate();
            _analyticsSender.Activate();
            _availableObserver.Attach();
            _availableObserver.Completed += OnAvailableObserverCompleted;
            _availableObserver.Incompleted += OnAvailableObserverIncompleted;
            if (Available)
            {
                CallAvailableCompleted();
            }
            else
            {
                CallAvailableIncompleted();
            }
        }

        // PORTED_RVA: 0x5e095f0
        void IEventModel.Update(double deltaTime)
        {
            UpdateStages(deltaTime);
            _encountersStageModel.GlobalMapEventsHandler.FlushCommands();
            UpdateBossState();
        }

        // PORTED_RVA: 0x5e099d4
        void IEventModel.Dispose()
        {
            if (!Available)
            {
                CallAvailableIncompleted();
            }

            _modelAdapter.Deactivate();
            _stagesExecutor.ModelChanged -= CallChanged;
            _stagesExecutor.ResetDependencies();
            _stagesExecutor.Deactivate();
            _encountersStageModel.GlobalMapEventsHandler.Deactivate();
            _encountersStageModel.GlobalMapEventsHandler.FlushCommands();
            _analyticsSender.Deactivate();
            _availableObserver.Completed -= OnAvailableObserverCompleted;
            _availableObserver.Incompleted -= OnAvailableObserverIncompleted;
            _availableObserver.Detach();
        }

        // PORTED_RVA: 0x5e09384
        private void SyncActiveStage()
        {
            if (_activeStage == _stagesExecutor.TargetStageModel.Id && _isModelExist)
            {
                return;
            }

            IsNextCycleTransitionAllowed = false;
            _isModelExist = true;
            _stagesExecutor.ResetDependencies();
            _stagesExecutor.StartTargetStageModel();
        }

        // PORTED_RVA: 0x5e09620
        private void UpdateStages(double deltaTime)
        {
            _stagesExecutor.Update(deltaTime);
            if (!_stagesExecutor.TargetStageModel.IsCompleted)
            {
                return;
            }

            if (_stagesExecutor.IsLastStage
                && Description.NextCycleTransitionMode == RegionDescription.TransitionMode.Manual
                && !IsNextCycleTransitionAllowed)
            {
                return;
            }

            if (_stagesExecutor.IsLastStage)
            {
                SetCycleCompletionBoolFlag();
            }

            if (_availableObserver.Check())
            {
                _stagesExecutor.SetNextStage();
                IsNextCycleTransitionAllowed = false;
            }
        }

        // PORTED_RVA: 0x5e09e18
        private void SetCycleCompletionBoolFlag()
        {
            if (string.IsNullOrEmpty(Description.CycleCompletionBoolFlag))
            {
                return;
            }

            _entityContext.Player.BoolFlags[Description.CycleCompletionBoolFlag].SetActive(true);
        }

        // PORTED_RVA: 0x5e099a0
        private void UpdateBossState()
        {
            BossState actualBossState = CalculateActualBossState();
            if (actualBossState != CurrentBossState)
            {
                CurrentBossState = actualBossState;
                CallBossStateChanged();
            }
        }

        // PORTED_RVA: 0x5e08eac
        private BossState CalculateActualBossState()
        {
            if (!_encountersStageModel.IsCompleted)
            {
                return BossState.Locked;
            }

            return IsBossKilled ? BossState.Killed : BossState.Unlocked;
        }

        // PORTED_RVA: 0x5e09efc
        public bool TryGetBossPointsRewardInfo(string questId, out SingleRewardInfo bossPointsRewardInfo)
        {
            bossPointsRewardInfo = null;
            if (_encountersStageModel.IsCompleted)
            {
                return false;
            }

            return Description.EncountersStage.TryGetBossPointsRewardInfo(questId, out bossPointsRewardInfo);
        }

        // PORTED_RVA: 0x5e09f6c
        public void UnlockBossAccess()
        {
            _encountersStageModel.SetBossPointsInCycleToTarget();
        }

        // PORTED_RVA: 0x5e09f84
        public void ForceNextCycle()
        {
            if (_encountersStageModel.IsCompleted && _bossStageModel != null)
            {
                _bossStageModel.AllowForcedTransitionToNextCycle();
            }

            _encountersStageModel.ForceNextCycle();
        }

        // PORTED_RVA: 0x5e07ee8
        public void AllowNextCycleTransition()
        {
            IsNextCycleTransitionAllowed = true;
        }

        // PORTED_RVA: 0x5e09fd4
        public void TryAutoPassEncounterByLocation(string locationId)
        {
            string questId;
            if (_encountersStageModel.ActiveEncounters.TryGetValue(locationId, out string activeQuestId))
            {
                questId = activeQuestId;
            }
            else if (TryGetBossEncounterByLocation(locationId, out string bossQuestId))
            {
                questId = bossQuestId;
            }
            else
            {
                throw new ArgumentOutOfRangeException();
            }

            _analyticsSender.BeginAutoPassingEncounterComplete();
            _entityContext.Player.QuestsCollection.GetActiveQuest(questId).ForceComplete();
            _analyticsSender.EndAutoPassingEncounterComplete();
        }

        // PORTED_RVA: 0x5e0a23c
        public bool TryGetBossEncounterByLocation(string locationId, out string questId)
        {
            questId = null;
            BossStageDescription bossStage = Description.BossStage;
            if (bossStage != null)
            {
                questId = bossStage.Location == locationId ? bossStage.Quest : null;
                return questId != null;
            }

            return false;
        }

        // PORTED_RVA: 0x5e0a2b8
        public bool TryGetFirstEncounterByLocation(string locationId, out string questId)
        {
            questId = null;
            if (Description.EncountersStage.EncountersProvider.LocationsPool.TryGetValue(locationId, out RegionalLocationDescription location))
            {
                questId = location.EncountersPool.Keys.First();
                return questId != null;
            }

            return false;
        }

        // PORTED_RVA: 0x5e0a3b8
        public double GetRemainingEncounterLifetime(string locationId)
        {
            return _encountersStageModel.GetRemainingLifetime(locationId);
        }

        // PORTED_RVA: 0x5e0a3d0
        public ILocalTimer GetVisitTimer(string locationId)
        {
            return _encountersStageModel.GetVisitTimer(locationId);
        }

        // PORTED_RVA: 0x5e0a3e8
        public void ForceExpireVisit(string locationId)
        {
            _encountersStageModel.ForceExpireVisit(locationId);
        }

        // PORTED_RVA: 0x5e0a400
        public void HandleLocationEntered(string locationId)
        {
            _encountersStageModel.HandleLocationEntered(locationId);
        }

        // PORTED_RVA: 0x5e0a418
        public int GetEncounterLevel(string locationId)
        {
            return _encountersStageModel.GetEncounterLevel(locationId);
        }

        // PORTED_RVA: 0x5e0a430
        public bool TryGetOpenedLevel(string locationId, out int level)
        {
            return _encountersStageModel.TryGetOpenedLevel(locationId, out level);
        }

        // PORTED_RVA: 0x5e0a448
        public void ReloadUnopenedEncounterLevel(string locationId)
        {
            _encountersStageModel.ReloadUnopenedEncounterLevel(locationId);
        }

        // PORTED_RVA: 0x5e0a460
        // PORTED_RVA: 0x5e0b014
        // PORTED_RVA: 0x5e0b4f8
        public async IAwaiter<bool> CheckAdditionalResourceLimitAsync(string questId)
        {
            BossStageDescription bossStage = Description.BossStage;
            double addedAmount = questId == bossStage?.Quest
                ? Description.BossStage.AdditionalResourceAmount
                : _encountersStageModel.GetRealAwardedEncounterPoints(questId).Item2;

            if (addedAmount > 0.0 && Description.TryGetAdditionalResource(_entityContext, out IResource resource))
            {
                return await CurrencyLimitChecker.CheckByResourceAsync(
                    _entityContext.Player,
                    resource,
                    resource.GetAmount() + addedAmount,
                    false,
                    true,
                    null);
            }

            return true;
        }

        // PORTED_RVA: 0x5e0a548
        public ValueTuple<int, double> GetRealAwardedEncounterPoints(string questId)
        {
            return _encountersStageModel.GetRealAwardedEncounterPoints(questId);
        }

        // PORTED_RVA: 0x5e0a560
        private void OnAvailableObserverCompleted(IAvailabilityObserver _)
        {
            _stagesExecutor.SetDependencies();
            CallAvailableCompleted();
        }

        // PORTED_RVA: 0x5e0a620
        private void OnAvailableObserverIncompleted(IAvailabilityObserver _)
        {
            _stagesExecutor.ResetDependencies();
            CallAvailableIncompleted();
        }

        // PORTED_RVA: 0x5e095a8
        private void CallAvailableCompleted()
        {
            AvailableCompleted(this);
        }

        // PORTED_RVA: 0x5e095cc
        private void CallAvailableIncompleted()
        {
            AvailableIncompleted(this);
        }

        // PORTED_RVA: 0x5e09eb8
        private void CallBossStateChanged()
        {
            BossStateChanged(CurrentBossState);
            CallChanged();
        }

        // PORTED_RVA: 0x5e0a6e0
        public void CallChanged()
        {
            Changed();
        }

        // PORTED_RVA: 0x5e0a700
        void ISerializableObject.Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            bool hasWritten = false;
            foreach (IStageModel stage in _stagesExecutor.GetStageModels())
            {
                if (stage.IsSerializable)
                {
                    if (hasWritten)
                    {
                        writer.NextValue();
                    }

                    writer.WriteKeyValue(stage.Id, stage);
                    hasWritten = true;
                }
            }

            if (Description.StagesExecutionMode != RegionDescription.ExecutionMode.OnlyEncounters)
            {
                if (hasWritten)
                {
                    writer.NextValue();
                }

                writer.WriteKeyValue("active_stage", _stagesExecutor.TargetStageModel.Id);
            }

            if (Description.NextCycleTransitionMode == RegionDescription.TransitionMode.Manual)
            {
                writer.NextValue();
                writer.WriteKeyValue("is_next_cycle_transition_allowed", IsNextCycleTransitionAllowed);
            }

            writer.WriteDictionaryEnd();
        }
    }
}
