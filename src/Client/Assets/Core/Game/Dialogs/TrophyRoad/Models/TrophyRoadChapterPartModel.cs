#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
// PORTED_CLASS: Assets.Core.Game.Dialogs.TrophyRoad.Models.TrophyRoadChapterPartModel
using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Any;
using Assets.Core.Factory;
using Assets.Core.Game.Dialogs.TrophyRoad.Descriptions;
using Assets.Core.Game.Shop.RewardInfo;
using Assets.Core.Manager;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Model;
using Assets.Core.Models.QuestsNew;
using Assets.Core.Models.QuestsNew.Nodes;
using Assets.Core.Models.SerializableModels;
using Common.ReactCore;
using Extensions;
using Framework.Legacy.Core.Awaiter;
using Framework.Legacy.Core.Either;
using Framework.Legacy.Core.Value;

namespace Assets.Core.Game.Dialogs.TrophyRoad.Models
{
    public class TrophyRoadChapterPartModel : BaseCoreController, ITrophyRoadChapterPart, IModel, ISerializableObject, IController
    {
        // PORTED_RVA: 0x4dfcae0
        // PORTED_RVA: 0x4dfcb7c
        public event Action Changed;

        // PORTED_RVA: 0x4dfcc18
        // PORTED_RVA: 0x4dfccb4
        public event Action RewardsAvailabilityChanged;

        // PORTED_RVA: 0x4dfcd50
        // PORTED_RVA: 0x4dfcdec
        public event Action PartCompleted;

        // PORTED_RVA: 0x4dfce88
        // PORTED_RVA: 0x4dfcf24
        public event Action StepTaskCompleted;

        // PORTED_RVA: 0x4dfcfc0
        // PORTED_RVA: 0x4dfd05c
        public event Action TaskProgressChanged;

        // PORTED_RVA: 0x4dfd0f8
        public PartDescription Description { get; }

        // PORTED_RVA: 0x4dfd1ac
        // PORTED_RVA: 0x4dfd1b4
        public bool Started { get; private set; }

        // PORTED_RVA: 0x4dfd1bc
        // PORTED_RVA: 0x4dfd1c4
        public bool Completed { get; private set; }

        // PORTED_RVA: 0x4dfd1cc
        // PORTED_RVA: 0x4dfd1d4
        public bool FreeRewardsClaimed { get; private set; }

        // PORTED_RVA: 0x4dfd1dc
        // PORTED_RVA: 0x4dfd1e4
        public bool PremiumRewardsClaimed { get; private set; }

        private readonly ITrophyRoadChapter _chapterModel;
        private readonly EntityContext _context;
        private readonly HashSet<string> _tasks;
        private bool _migrated;
        private bool _migrateToComplete;
        private SingleRewardInfo[] _freeRewards;
        private SingleRewardInfo[] _premiumRewards;
        private SingleRewardInfo[] _unfoldedFreeRewards;
        private SingleRewardInfo[] _unfoldedPremiumRewards;
        private SingleRewardInfo[] _freeSyncRewards;
        private SingleRewardInfo[] _premiumSyncRewards;

        // PORTED_RVA: 0x4dfd100
        public bool IsPremiumUnlocked => _chapterModel.IsPremiumUnlocked;

        // PORTED_RVA: 0x4dfd1a4
        public bool IsSerializable => true;

        // PORTED_RVA: 0x4dfd1ec
        public bool InProgress => Started && !Completed;

        // PORTED_RVA: 0x4df8068
        public TrophyRoadChapterPartModel(EntityContext context, PartDescription description, ITrophyRoadChapter chapterModel, IDictionary<string, object> initNode)
        {
            _tasks = new HashSet<string>();
            _context = context;
            Description = description;
            _chapterModel = chapterModel;
            Started = initNode.GetBool("started", false);
            Completed = initNode.GetBool("completed", false);
            FreeRewardsClaimed = initNode.GetBool("free_rewards_claimed", false);
            PremiumRewardsClaimed = initNode.GetBool("premium_rewards_claimed", false);
            _migrated = initNode.GetBool("migrated", false);
            _migrateToComplete = initNode.GetBool("migrate_to_complete", false);
        }

        // PORTED_RVA: 0x4dfd20c
        protected override void OnActivate()
        {
            InvalidateSyncRewards();
            _context.Player.TrophyRoad.SyncRewardsChanged += InvalidateSyncRewards;
            if (!_migrated)
            {
                _migrated = true;
                _migrateToComplete = Description.OldPlayersCompleteRequirement.Check(_context.Player, _context.Arguments);
            }
            IQuestInfo questInfo = _context.Player.QuestsCollection.GetQuestInfo(Description.QuestId);
            if (questInfo != null)
            {
                foreach (ITaskInfo task in questInfo.GetAllTaskInfo())
                {
                    _tasks.Add(task.Id);
                }
            }
            if (!Completed)
            {
                _context.Player.QuestsCollection.QuestCompleted += OnQuestCompleted;
                _context.Player.QuestsCollection.TaskCompleted += OnTaskCompleted;
                _context.Player.QuestsCollection.TaskStarted += OnTaskStarted;
                _context.Player.QuestsCollection.TaskProgressChanged += OnTaskProgressChanged;
            }
        }

        // PORTED_RVA: 0x4dfd980
        private void InvalidateSyncRewards()
        {
            _freeSyncRewards = null;
            _premiumSyncRewards = null;
        }

        // PORTED_RVA: 0x4dfd9a8
        protected override void OnDeactivate()
        {
            _context.Player.TrophyRoad.SyncRewardsChanged -= InvalidateSyncRewards;
            InvalidateSyncRewards();
            _context.Player.QuestsCollection.QuestCompleted -= OnQuestCompleted;
            _context.Player.QuestsCollection.TaskCompleted -= OnTaskCompleted;
            _context.Player.QuestsCollection.TaskStarted -= OnTaskStarted;
            _context.Player.QuestsCollection.TaskProgressChanged -= OnTaskProgressChanged;
            _tasks.Clear();
        }

        // PORTED_RVA: 0x4dfdc90
        public void Start()
        {
            Started = true;
            Description.StartReward.Award(_context.Player, _context.Arguments);
            _context.Player.QuestsCollection.StartNewQuest(Description.QuestId);
            if (_migrateToComplete)
            {
                Complete();
                return;
            }
            CallChanged();
        }

        // PORTED_RVA: 0x4dfddf4
        public void Complete()
        {
            if (Completed)
            {
                return;
            }
            Completed = true;
            _context.Player.QuestsCollection.QuestCompleted -= OnQuestCompleted;
            _context.Player.QuestsCollection.TaskCompleted -= OnTaskCompleted;
            _context.Player.QuestsCollection.TaskStarted -= OnTaskStarted;
            _context.Player.QuestsCollection.TaskProgressChanged -= OnTaskProgressChanged;
            Description.CompleteReward.Award(_context.Player, _context.Arguments);
            CancelNotCompletedQuest();
            RewardsAvailabilityChanged?.Invoke();
            Changed?.Invoke();
            CallCompleted();
        }

        // PORTED_RVA: 0x4dfe0d4
        private void CallChanged()
        {
            Changed?.Invoke();
        }

        // PORTED_RVA: 0x4dfe0f0
        public bool IsAnyRewardReadyForClaim()
        {
            if (!Completed)
            {
                return false;
            }
            if (!FreeRewardsClaimed)
            {
                return true;
            }
            if (PremiumRewardsClaimed)
            {
                return false;
            }
            return _context.Player.Context.Player.TrophyRoad.ThereIsAnyPremium(_chapterModel);
        }

        // PORTED_RVA: 0x4dfe1f4
        public void SynchronizeChapterPartAndQuestState()
        {
            IQuestInfo questInfo = _context.Player.QuestsCollection.GetQuestInfo(Description.QuestId);
            if (questInfo != null && questInfo.IsCompleted && !Completed)
            {
                _context.AnalyticsManager.SendTrophyRoadQuestComplete(Description.QuestId);
                Complete();
            }
        }

        // PORTED_RVA: 0x4dfe30c
        public float GetProgress()
        {
            if (Completed)
            {
                return 1f;
            }
            return _context.Player.QuestsCollection.GetQuestInfo(Description.QuestId).GetProgress();
        }

        // PORTED_RVA: 0x4dfe3f8
        private void OnQuestCompleted(string questId)
        {
            if (!IsThisNecessaryQuestAndTask(questId))
            {
                return;
            }
            _context.AnalyticsManager.SendTrophyRoadQuestComplete(questId);
            Complete();
        }

        // PORTED_RVA: 0x4dfe48c
        private bool IsThisNecessaryQuestAndTask(string questId, string taskId = "")
        {
            return Description.QuestId == questId && (_tasks.Contains(taskId) || string.IsNullOrEmpty(taskId));
        }

        // PORTED_RVA: 0x4dfe538
        private void OnTaskCompleted(string questId, string taskId)
        {
            if (!IsThisNecessaryQuestAndTask(questId, taskId))
            {
                return;
            }
            _context.AnalyticsManager.SendTrophyRoadTaskComplete(questId, taskId);
            CallStepTaskCompleted();
        }

        // PORTED_RVA: 0x4dfe594
        private void CallStepTaskCompleted()
        {
            StepTaskCompleted?.Invoke();
        }

        // PORTED_RVA: 0x4dfe5d8
        private void OnTaskStarted(string questId, string taskId)
        {
            if (IsThisNecessaryQuestAndTask(questId, taskId))
            {
                Changed?.Invoke();
            }
        }

        // PORTED_RVA: 0x4dfe60c
        private void OnTaskProgressChanged(string questId, string taskId)
        {
            if (IsThisNecessaryQuestAndTask(questId, taskId))
            {
                CallTaskProgressChanged();
            }
        }

        // PORTED_RVA: 0x4dfe630
        private void CallTaskProgressChanged()
        {
            TaskProgressChanged?.Invoke();
        }

        // PORTED_RVA: 0x4dfe674
        public int GetCurrentStepTaskCount()
        {
            return _context.Player.QuestsCollection.GetActiveQuest(Description.QuestId).GetCurrentStepTasks().Count();
        }

        // PORTED_RVA: 0x4dfe764
        private void CancelNotCompletedQuest()
        {
            if (!_context.Player.QuestsCollection.IsQuestComplete(Description.QuestId))
            {
                _context.Player.QuestsCollection.CancelQuest(Description.QuestId);
            }
        }

        // PORTED_RVA: 0x4dfe7e0
        private void CallCompleted()
        {
            PartCompleted?.Invoke();
        }

        // PORTED_RVA: 0x4dfe824
        public async IAwaiter<IEither<IValue, IEnumerable<SingleRewardInfo>>> ClaimPremiumRewards(GameManager manager)
        {
            if (!_context.Player.TrophyRoad.ThereIsAnyPremium(_chapterModel) || !Completed || PremiumRewardsClaimed)
            {
                return new Right<IValue, IEnumerable<SingleRewardInfo>>(new List<SingleRewardInfo>());
            }
            List<SingleRewardInfo> result = new List<SingleRewardInfo>();
            if (!Description.PremiumSyncRewards.ClaimedCheck(manager))
            {
                IEither<IValue, IValue> syncResult = await TrophyRoadSender.ClaimReward(manager.Player, Description.PremiumSyncRewards.ActionId);
                if (syncResult.IsLeft)
                {
                    return new Left<IValue, IEnumerable<SingleRewardInfo>>(syncResult.AsLeft);
                }
                Description.PremiumAfterSyncRewards.Award(_context.Player, _context.Arguments);
                result.AddRange(Description.PremiumSyncRewards.GetRewardsInfo(manager).Select(info =>
                {
                    info.SetRewardType(info.RewardType < RewardType.BluePrint ? RewardType.Premium : info.RewardType);
                    return info;
                }));
            }
            Description.PremiumReward.Award(_context.Player, _context.Arguments);
            PremiumRewardsClaimed = true;
            RewardsAvailabilityChanged?.Invoke();
            result.AddRange(FactoryManager.Factory
                .Build<IRewardInfo>(Description.PremiumReward.Type, manager, Description.PremiumReward)
                .GetInfo(true)
                .Select(info =>
                {
                    info.SetRewardType(info.RewardType < RewardType.BluePrint ? RewardType.Premium : info.RewardType);
                    return info;
                }));
            if (result.Count > 0)
            {
                Changed?.Invoke();
            }
            SendClaimRewardAnalytics(false);
            return new Right<IValue, IEnumerable<SingleRewardInfo>>(result);
        }

        // PORTED_RVA: 0x4dfe90c
        public async IAwaiter<IEither<IValue, IEnumerable<SingleRewardInfo>>> ClaimFreeRewards(GameManager manager)
        {
            if (!Completed || FreeRewardsClaimed)
            {
                return new Right<IValue, IEnumerable<SingleRewardInfo>>(new List<SingleRewardInfo>());
            }
            List<SingleRewardInfo> result = new List<SingleRewardInfo>();
            if (!Description.FreeSyncRewards.ClaimedCheck(manager))
            {
                IEither<IValue, IValue> syncResult = await TrophyRoadSender.ClaimReward(manager.Player, Description.FreeSyncRewards.ActionId);
                if (syncResult.IsLeft)
                {
                    return new Left<IValue, IEnumerable<SingleRewardInfo>>(syncResult.AsLeft);
                }
                Description.FreeAfterSyncRewards.Award(_context.Player, _context.Arguments);
                result.AddRange(Description.FreeSyncRewards.GetRewardsInfo(manager).Select(info =>
                {
                    info.SetRewardType(info.RewardType < RewardType.BluePrint ? RewardType.Common : info.RewardType);
                    return info;
                }));
            }
            Description.Reward.Award(_context.Player, _context.Arguments);
            FreeRewardsClaimed = true;
            RewardsAvailabilityChanged?.Invoke();
            result.AddRange(FactoryManager.Factory
                .Build<IRewardInfo>(Description.Reward.Type, manager, Description.Reward)
                .GetInfo(true)
                .Select(info =>
                {
                    info.SetRewardType(info.RewardType < RewardType.BluePrint ? RewardType.Common : info.RewardType);
                    return info;
                }));
            if (result.Count > 0)
            {
                Changed?.Invoke();
            }
            SendClaimRewardAnalytics(true);
            return new Right<IValue, IEnumerable<SingleRewardInfo>>(result);
        }

        // PORTED_RVA: 0x4dfe9f4
        private void SendClaimRewardAnalytics(bool isFree)
        {
            if (_context.Player.TrophyRoad.IsNewBaseSectionQuest(Description.QuestId))
            {
                _context.AnalyticsManager.SendNewBaseClaimReward(Description.QuestId, isFree);
            }
            else
            {
                _context.AnalyticsManager.SendTrophyRoadClaimReward(Description.QuestId, isFree);
            }
        }

        // PORTED_RVA: 0x4dfeb24
        public float GetProgressValue()
        {
            if (Completed)
            {
                return 1f;
            }
            if (!_context.Player.QuestsCollection.ActiveQuests.TryGetValue(Description.QuestId, out IQuest quest))
            {
                return 0f;
            }
            return (float)quest.Tasks.Values.Count(task => task.State == TaskState.Completed) / quest.Tasks.Count;
        }

        // PORTED_RVA: 0x4dfef34
        public bool IsActive()
        {
            if (Completed)
            {
                return false;
            }
            return _context.Player.QuestsCollection.ActiveQuests.TryGetValue(Description.QuestId, out IQuest quest) && quest.State == QuestNodeState.InProcess;
        }

        // PORTED_RVA: 0x4dff0a4
        public void SetAwarded()
        {
            Changed?.Invoke();
        }

        // PORTED_RVA: 0x4dff0c0
        public PartRewardsInfo GetPartRewardsInfo(GameManager manager)
        {
            return GetPartRewardsInfo(manager, false, false);
        }

        // PORTED_RVA: 0x4dff0f8
        public PartRewardsInfo GetPartRewardsInfo(GameManager manager, bool onlyUnclaimed, bool unfoldRewards)
        {
            if (unfoldRewards)
            {
                if (_unfoldedFreeRewards == null)
                {
                    _unfoldedFreeRewards = FactoryManager.Factory
                        .Build<IRewardInfo>(Description.Reward.Type, manager, Description.Reward)
                        .GetInfo(true)
                        .ToArray();
                }
                if (_unfoldedPremiumRewards == null)
                {
                    _unfoldedPremiumRewards = FactoryManager.Factory
                        .Build<IRewardInfo>(Description.PremiumReward.Type, manager, Description.PremiumReward)
                        .GetInfo(true)
                        .ToArray();
                }
            }
            else
            {
                if (_freeRewards == null)
                {
                    _freeRewards = FactoryManager.Factory
                        .Build<IRewardInfo>(Description.Reward.Type, manager, Description.Reward)
                        .GetInfo(false)
                        .ToArray();
                }
                if (_premiumRewards == null)
                {
                    _premiumRewards = FactoryManager.Factory
                        .Build<IRewardInfo>(Description.PremiumReward.Type, manager, Description.PremiumReward)
                        .GetInfo(false)
                        .ToArray();
                }
            }
            bool freeSyncClaimed = Description.FreeSyncRewards.ClaimedCheck(manager);
            bool premiumSyncClaimed = Description.PremiumSyncRewards.ClaimedCheck(manager);
            if (_freeSyncRewards == null)
            {
                _freeSyncRewards = Description.FreeSyncRewards.GetRewardsInfo(manager).ToArray();
            }
            if (_premiumSyncRewards == null)
            {
                _premiumSyncRewards = Description.PremiumSyncRewards.GetRewardsInfo(manager).ToArray();
            }
            SingleRewardInfo[] freeRewards = onlyUnclaimed && FreeRewardsClaimed
                ? Array.Empty<SingleRewardInfo>()
                : (unfoldRewards ? _unfoldedFreeRewards : _freeRewards);
            SingleRewardInfo[] freeSyncRewards = onlyUnclaimed && freeSyncClaimed
                ? Array.Empty<SingleRewardInfo>()
                : _freeSyncRewards;
            SingleRewardInfo[] premiumRewards = onlyUnclaimed && PremiumRewardsClaimed
                ? Array.Empty<SingleRewardInfo>()
                : (unfoldRewards ? _unfoldedPremiumRewards : _premiumRewards);
            SingleRewardInfo[] premiumSyncRewards = onlyUnclaimed && premiumSyncClaimed
                ? Array.Empty<SingleRewardInfo>()
                : _premiumSyncRewards;
            return new PartRewardsInfo
            {
                FreeRewardsInfo = freeRewards,
                FreeSyncRewardsInfo = freeSyncRewards,
                PremiumRewardsInfo = premiumRewards,
                PremiumSyncRewardsInfo = premiumSyncRewards,
                ClaimAvailable = Completed,
                IsFreeRewardsClaimed = FreeRewardsClaimed,
                IsFreeSyncRewardsClaimed = freeSyncClaimed,
                IsPremiumRewardsClaimed = PremiumRewardsClaimed,
                IsPremiumSyncRewardsClaimed = premiumSyncClaimed,
                FreeRewardsShowSyncFirst = Description.FreeSyncRewards.ShowSyncFirst,
                PremiumRewardsShowSyncFirst = Description.PremiumSyncRewards.ShowSyncFirst,
                IsPremiumAvailable = _context.Player.TrophyRoad.ThereIsAnyPremium(_chapterModel),
                IsFreeRewardsLocked = !Started
            };
        }

        // PORTED_RVA: 0x4dffcd0
        public void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            writer.WriteKeyValue("started", Started);
            writer.NextValue();
            writer.WriteKeyValue("migrated", _migrated);
            writer.NextValue();
            writer.WriteKeyValue("migrate_to_complete", _migrateToComplete);
            writer.NextValue();
            writer.WriteKeyValue("completed", Completed);
            writer.NextValue();
            writer.WriteKeyValue("free_rewards_claimed", FreeRewardsClaimed);
            writer.NextValue();
            writer.WriteKeyValue("premium_rewards_claimed", PremiumRewardsClaimed);
            writer.WriteDictionaryEnd();
        }
    }
}
