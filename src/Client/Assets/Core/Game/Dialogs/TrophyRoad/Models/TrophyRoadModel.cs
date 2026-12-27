#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
// PORTED_CLASS: Assets.Core.Game.Dialogs.TrophyRoad.Models.TrophyRoadModel
using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Any;
using Assets.Core.Game.Dialogs.TrophyRoad.Descriptions;
using Assets.Core.Game.Shop.RewardInfo;
using Assets.Core.Manager;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Description;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Model;
using Assets.Core.Models.QuestsNew;
using Assets.Core.Models.SerializableModels;
using Common.ReactCore;
using Extensions;
using Models.Model.Marks;
using Models.Model.TrophyRoad;

namespace Assets.Core.Game.Dialogs.TrophyRoad.Models
{
    public class TrophyRoadModel : BaseCoreController, ITrophyRoadModel, IModel, ISerializableObject, IController
    {
        public const string NewBaseSectionId = "chapters_second";

        // PORTED_RVA: 0x4e02180
        // PORTED_RVA: 0x4e0221c
        public event Action Awarded;

        // PORTED_RVA: 0x4e022b8
        // PORTED_RVA: 0x4e02354
        public event Action PremiumStateChanged;

        // PORTED_RVA: 0x4e023f0
        // PORTED_RVA: 0x4e0248c
        public event Action ChapterCompleted;

        // PORTED_RVA: 0x4e02528
        // PORTED_RVA: 0x4e025c4
        public event Action SyncRewardsChanged;

        // PORTED_RVA: 0x4e02660
        // PORTED_RVA: 0x4e026fc
        public event Action PartChanged;

        // PORTED_RVA: 0x4e02798
        // PORTED_RVA: 0x4e02834
        public event Action SectionStateChanged;

        // PORTED_RVA: 0x4e028d0
        IProperty<bool> ITrophyRoadModel.HasNewSections => HasNewSections;

        // PORTED_RVA: 0x4e028d8
        public Property<bool> HasNewSections { get; }

        // PORTED_RVA: 0x4e028e0
        public IDictionary<string, ITrophyRoadSection> Sections { get; }

        private readonly EntityContext _context;
        private readonly ITrophyRoad _syncModel;
        private readonly Marks _marksSyncModels;
        private bool _isPremiumUnlocked;
        private readonly HashSet<string> _trophyRoadQuestIds;
        private readonly List<TrophyRoadSectionModel> _sectionModels;
        private readonly IDictionary<string, object> _rawChaptersNode;
        private readonly Dictionary<string, string> _chainIds;
        private bool _sectionsBuilt;
        private string _lastCompletedQuestId;
        private string _lastCompletedTaskId;

        // PORTED_RVA: 0x4e028e8
        public IEnumerable<ITrophyRoadChapter> AllChapters => Sections.Values.SelectMany(section => section.Chapters.Values);

        // PORTED_RVA: 0x4e02a68
        public TrophyRoadDescription Description => _context.References.TrophyRoad;

        // PORTED_RVA: 0x4e02a8c
        public bool IsSerializable => true;

        // PORTED_RVA: 0x4e02a94
        public TrophyRoadModel(EntityContext context, IDictionary<string, object> initNode)
        {
            HasNewSections = new Property<bool>(false);
            Sections = new Descriptions<ITrophyRoadSection>();
            _trophyRoadQuestIds = new HashSet<string>();
            _sectionModels = new List<TrophyRoadSectionModel>();
            _chainIds = new Dictionary<string, string>();
            _context = context;
            _syncModel = _context.SyncModels.UserEntities.UserEntity.TrophyRoad;
            _marksSyncModels = _context.SyncModels.UserEntities.UserEntity.Marks;
            _rawChaptersNode = initNode.TryGetNode("chapters");
            IDictionary<string, object> chainsNode = initNode.TryGetNode("chains");
            foreach (string key in chainsNode.Keys)
            {
                _chainIds[key] = chainsNode.GetString(key, string.Empty);
            }
            _lastCompletedQuestId = initNode.GetString("last_completed_quest_id", string.Empty);
            _lastCompletedTaskId = initNode.GetString("last_completed_task_id", string.Empty);
        }

        // PORTED_RVA: 0x4e03358
        protected override void OnActivate()
        {
            BuildSections();
            foreach (ITrophyRoadSection section in Sections.Values)
            {
                section.Activate();
                section.ChapterCompleted += OnChapterCompleted;
                section.PremiumStateChanged += OnChapterPremiumChanged;
                section.PartChanged += OnSectionPartChanged;
                section.PartCompleted += RefreshSeenState;
                section.StateChanged += OnSectionStateChanged;
            }
            InitializeSeenState();
            _isPremiumUnlocked = ThereIsAnyPremium();
            _context.ModelView.SecondsRate.OnTick += OnSecondsRateTick;
            _syncModel.Updated += OnSyncModelUpdated;
            _marksSyncModels.Updated += OnSyncMarksUpdated;
            foreach (string questId in AllChapters.SelectMany(chapter => chapter.Parts.Values).Select(part => part.Description.QuestId))
            {
                _trophyRoadQuestIds.Add(questId);
            }
            _context.Player.QuestsCollection.QuestCompleted += OnTrophyRoadQuestCompletedRecord;
            _context.Player.QuestsCollection.TaskCompleted += OnTrophyRoadTaskCompletedRecord;
        }

        // PORTED_RVA: 0x4e04098
        private void BuildSections()
        {
            if (_sectionsBuilt)
            {
                return;
            }
            foreach (SectionDescription sectionDesc in Description.Sections.Values)
            {
                ITrophyRoadChainDescription chain = ResolveChain(sectionDesc);
                Descriptions<ITrophyRoadChapter> chapters = new Descriptions<ITrophyRoadChapter>();
                foreach (string chapterId in chain.ChapterIds)
                {
                    if (!Description.Chapters.TryGetValue(chapterId, out ChapterDescription chapterDesc))
                    {
                        throw new InvalidOperationException($"Trophy road chain '{chain.Id}' refers to chapter '{chapterId}' that is missing in trophy_road_chapters");
                    }
                    TrophyRoadChapterModel chapter = new TrophyRoadChapterModel(_context, chapterDesc, _rawChaptersNode.TryGetNode(chapterId));
                    chapters.Add(chapterId, chapter);
                }
                TrophyRoadSectionModel section = new TrophyRoadSectionModel(_context, sectionDesc, chapters, chain.Id);
                _sectionModels.Add(section);
                Sections.Add(sectionDesc.Id, section);
                _chainIds[sectionDesc.Id] = chain.Id;
            }
            _sectionsBuilt = true;
        }

        // PORTED_RVA: 0x4e04a20
        private void InitializeSeenState()
        {
            if (TrophyRoadSeenStorage.IsInitialized)
            {
                RefreshSeenState();
                return;
            }
            TrophyRoadSeenStorage.MarkInitialized();
            if (!HasTrophyRoadProgress())
            {
                foreach (ITrophyRoadSection section in Sections.Values)
                {
                    TrophyRoadSeenStorage.SetSeenCount(section.Description.Id, GetReachedChaptersCount(section));
                }
            }
            TrophyRoadSeenStorage.Save();
            RefreshSeenState();
        }

        // PORTED_RVA: 0x4e04e24
        public bool ThereIsAnyPremium(ITrophyRoadChapter chapter = null)
        {
            if (GetRawPremiumData().Item1)
            {
                return true;
            }
            return chapter != null && chapter.IsPremiumUnlocked;
        }

        // PORTED_RVA: 0x4e04ee8
        private ITrophyRoadChainDescription ResolveChain(SectionDescription section)
        {
            if (_chainIds.TryGetValue(section.Id, out string savedChainId) &&
                !string.IsNullOrEmpty(savedChainId) &&
                Description.Chains.TryGetValue(savedChainId, out ITrophyRoadChainDescription savedChain) &&
                savedChain is TrophyRoadChainDescription)
            {
                return savedChain;
            }
            ITrophyRoadChainDescription resolved = section.Chain.Resolve(_context.Player);
            if (string.IsNullOrEmpty(resolved.Id))
            {
                throw new InvalidOperationException($"Trophy road section '{section.Id}' resolved to an inline chain without id, chains must live in trophy_road_chains");
            }
            return resolved;
        }

        // PORTED_RVA: 0x4e05178
        public void MarkSectionSeen(ITrophyRoadSection section)
        {
            TrophyRoadSeenStorage.SetSeenCount(section.Description.Id, GetReachedChaptersCount(section));
            TrophyRoadSeenStorage.Save();
            RefreshSeenState();
        }

        // PORTED_RVA: 0x4e0524c
        private static int GetReachedChaptersCount(ITrophyRoadSection section)
        {
            return section.Chapters.Values.Count(chapter => chapter.Started);
        }

        // PORTED_RVA: 0x4e05440
        private void RefreshSeenState()
        {
            bool hasProgress = HasTrophyRoadProgress();
            bool hasNewSections = false;
            bool isFirst = true;
            foreach (TrophyRoadSectionModel sectionModel in _sectionModels)
            {
                bool isNew = !isFirst && hasProgress && !TrophyRoadSeenStorage.HasSeen(sectionModel.Description.Id);
                sectionModel.IsNew.Value = isNew;
                isFirst = false;
                hasNewSections |= isNew;
            }
            HasNewSections.Value = hasNewSections;
        }

        // PORTED_RVA: 0x4e05630
        public bool HasTrophyRoadProgress()
        {
            return AllChapters.Any(chapter => chapter.Parts.Values.Any(part => part.Completed));
        }

        // PORTED_RVA: 0x4e0573c
        private void ResetSeenState()
        {
            foreach (ITrophyRoadSection section in Sections.Values)
            {
                TrophyRoadSeenStorage.ClearSeenCount(section.Description.Id);
            }
            TrophyRoadSeenStorage.ClearInitialized();
            TrophyRoadSeenStorage.Save();
            RefreshSeenState();
        }

        // PORTED_RVA: 0x4e05b04
        public (string, string) GetLastCompletedQuestAndTask()
        {
            if (!string.IsNullOrEmpty(_lastCompletedQuestId) && !IsNewBaseSectionQuest(_lastCompletedQuestId))
            {
                return (_lastCompletedQuestId, _lastCompletedTaskId);
            }
            return GetLastCompletedQuestAndTaskFallback();
        }

        // PORTED_RVA: 0x4e05b94
        public bool IsNewBaseSectionQuest(string quest)
        {
            if (!TryGetChapterByQuest(quest, out ITrophyRoadChapter foundChapter))
            {
                return false;
            }
            if (!Sections.TryGetValue(NewBaseSectionId, out ITrophyRoadSection section))
            {
                return false;
            }
            return section.Chapters.Values.Any(x => x == foundChapter);
        }

        // PORTED_RVA: 0x4e05e1c
        private (string, string) GetLastCompletedQuestAndTaskFallback()
        {
            return GetLastCompletedQuestAndTaskInChapters(
                Sections.Where(section => section.Key != NewBaseSectionId)
                    .SelectMany(section => section.Value.Chapters.Values));
        }

        // PORTED_RVA: 0x4e05fec
        private (string, string) GetLastCompletedQuestAndTaskInChapters(IEnumerable<ITrophyRoadChapter> chapters)
        {
            IReadOnlyList<ITrophyRoadChapter> chapterList = (chapters as IReadOnlyList<ITrophyRoadChapter>) ?? chapters.ToList();
            ITrophyRoadChapter inProgressChapter = chapterList.FirstOrDefault(chapterModel => !chapterModel.Completed && chapterModel.GetProgress() > 0f);
            if (inProgressChapter != null)
            {
                ITrophyRoadChapterPart activePart = inProgressChapter.Parts.Values.LastOrDefault(part => part.GetProgressValue() > 0f);
                if (activePart != null)
                {
                    return (activePart.Description.QuestId, GetLastCompletedTaskInPart(activePart));
                }
            }
            ITrophyRoadChapter lastCompletedChapter = chapterList.LastOrDefault(chapterModel => chapterModel.Completed);
            if (lastCompletedChapter == null)
            {
                return (string.Empty, string.Empty);
            }
            ITrophyRoadChapterPart lastPart = lastCompletedChapter.Parts.Last().Value;
            return (lastPart.Description.QuestId, GetLastCompletedTaskInPart(lastPart));
        }

        // PORTED_RVA: 0x4e065c0
        public (string, string) GetNewBaseLastCompletedQuestAndTask()
        {
            if (!Sections.TryGetValue(NewBaseSectionId, out ITrophyRoadSection section))
            {
                return (string.Empty, string.Empty);
            }
            return GetLastCompletedQuestAndTaskInChapters(section.Chapters.Values);
        }

        // PORTED_RVA: 0x4e067dc
        private string GetLastCompletedTaskInPart(ITrophyRoadChapterPart partModel)
        {
            ITaskInfo lastTask = _context.Player.QuestsCollection
                .GetQuestInfo(partModel.Description.QuestId)
                .GetAllTaskInfo()
                .LastOrDefault(task => task.State == TaskState.Completed);
            return lastTask != null ? lastTask.Id : string.Empty;
        }

        // PORTED_RVA: 0x4e06a9c
        public int GetUnclaimedUnlockedRewardsCount(GameManager manager)
        {
            return GetUnclaimedUnlockedRewardsCount(manager, AllChapters);
        }

        // PORTED_RVA: 0x4e06ac8
        private int GetUnclaimedUnlockedRewardsCount(GameManager manager, IEnumerable<ITrophyRoadChapter> chapters)
        {
            int count = 0;
            foreach (ITrophyRoadChapter chapter in chapters)
            {
                bool hasPremium = ThereIsAnyPremium(chapter);
                foreach (ITrophyRoadChapterPart part in chapter.Parts.Values)
                {
                    if (!part.Completed)
                    {
                        continue;
                    }
                    PartRewardsInfo rewardsInfo = part.GetPartRewardsInfo(manager, true, false);
                    count += rewardsInfo.FreeRewardsInfo.Count();
                    count += rewardsInfo.FreeSyncRewardsInfo.Count();
                    if (hasPremium)
                    {
                        count += rewardsInfo.PremiumRewardsInfo.Count();
                        count += rewardsInfo.PremiumSyncRewardsInfo.Count();
                    }
                }
            }
            return count;
        }

        // PORTED_RVA: 0x4e07254
        public int GetUnclaimedUnlockedRewardsCount(GameManager manager, ITrophyRoadSection section)
        {
            return GetUnclaimedUnlockedRewardsCount(manager, section.Chapters.Values);
        }

        // PORTED_RVA: 0x4e0738c
        public bool HasUnclaimedUnlockedRewards(GameManager manager, ITrophyRoadSection section)
        {
            foreach (ITrophyRoadChapter chapter in section.Chapters.Values)
            {
                bool hasPremium = ThereIsAnyPremium(chapter);
                foreach (ITrophyRoadChapterPart part in chapter.Parts.Values)
                {
                    if (!part.Completed)
                    {
                        continue;
                    }
                    PartRewardsInfo rewardsInfo = part.GetPartRewardsInfo(manager, true, false);
                    if (rewardsInfo.FreeRewardsInfo.Any() || rewardsInfo.FreeSyncRewardsInfo.Any())
                    {
                        return true;
                    }
                    if (hasPremium && (rewardsInfo.PremiumRewardsInfo.Any() || rewardsInfo.PremiumSyncRewardsInfo.Any()))
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        // PORTED_RVA: 0x4e07c5c
        public bool GetIsStayHome(IEntity entity, IArguments arguments)
        {
            return Description.StayHomeRequirement.Check(entity, arguments);
        }

        // PORTED_RVA: 0x4e07d20
        private void OnSyncModelUpdated()
        {
            _isPremiumUnlocked = ThereIsAnyPremium();
            PremiumStateChanged?.Invoke();
        }

        // PORTED_RVA: 0x4e07d5c
        private void CallPremiumStateChanged()
        {
            PremiumStateChanged?.Invoke();
        }

        // PORTED_RVA: 0x4e07d78
        private void OnSyncMarksUpdated()
        {
            SyncRewardsChanged?.Invoke();
        }

        // PORTED_RVA: 0x4e07d94
        private void OnSecondsRateTick()
        {
            if (_isPremiumUnlocked && !ThereIsAnyPremium())
            {
                _isPremiumUnlocked = false;
                PremiumStateChanged?.Invoke();
            }
        }

        // PORTED_RVA: 0x4e07dd8
        private void CallChapterCompleted()
        {
            ChapterCompleted?.Invoke();
        }

        // PORTED_RVA: 0x4e07df4
        private void OnChapterCompleted(string chapterId)
        {
            _context.AnalyticsManager.SendTrophyRoadChapterComplete(chapterId);
            ChapterCompleted?.Invoke();
        }

        // PORTED_RVA: 0x4e07e3c
        private void OnTrophyRoadQuestCompletedRecord(string questId)
        {
            if (!_trophyRoadQuestIds.Contains(questId))
            {
                return;
            }
            _lastCompletedQuestId = questId;
        }

        // PORTED_RVA: 0x4e07eb4
        private void OnTrophyRoadTaskCompletedRecord(string questId, string taskId)
        {
            if (!_trophyRoadQuestIds.Contains(questId))
            {
                return;
            }
            _lastCompletedQuestId = questId;
            _lastCompletedTaskId = taskId;
        }

        // PORTED_RVA: 0x4e07f4c
        private void OnChapterPremiumChanged()
        {
            PremiumStateChanged?.Invoke();
        }

        // PORTED_RVA: 0x4e07f68
        private void OnSectionPartChanged()
        {
            PartChanged?.Invoke();
        }

        // PORTED_RVA: 0x4e07f84
        private void OnSectionStateChanged()
        {
            SectionStateChanged?.Invoke();
        }

        // PORTED_RVA: 0x4e07fa0
        public bool TryGetChapter(string key, out ITrophyRoadChapter foundChapter)
        {
            foundChapter = AllChapters.FirstOrDefault(chapter => chapter.Description.Id == key);
            return foundChapter != null;
        }

        // PORTED_RVA: 0x4e080b8
        public bool TryGetChapterByQuest(string quest, out ITrophyRoadChapter foundChapter)
        {
            foundChapter = AllChapters.FirstOrDefault(chapter => chapter.Parts.Any(part => part.Value.Description.QuestId == quest));
            return foundChapter != null;
        }

        // PORTED_RVA: 0x4e081d0
        public IEnumerable<PartRewardsInfo> GetAllChaptersRewardsInfo(GameManager manager, bool onlyUnclaimed)
        {
            return AllChapters.SelectMany(chapter => chapter.GetChapterRewardsInfo(manager, onlyUnclaimed));
        }

        // PORTED_RVA: 0x4e082d0
        public (bool, bool, long) GetRawPremiumData()
        {
            return (_syncModel.PremiumEndTs > _context.TsNow.NowMilliseconds, _syncModel.IsPremiumPlus, _syncModel.PremiumEndTs);
        }

        // PORTED_RVA: 0x4e08514
        public (bool, bool, double) GetPremiumInfo()
        {
            (bool isPremium, bool isPlus, long endTs) = GetRawPremiumData();
            long now = _context.TsNow.NowMilliseconds;
            return (isPremium, isPlus, (endTs - now) * 0.001);
        }

        // PORTED_RVA: 0x4e08638
        public bool TryGetActiveChapter(out ITrophyRoadChapter activeChapter)
        {
            activeChapter = AllChapters.FirstOrDefault(model => model.InProgress);
            return activeChapter != null;
        }

        // PORTED_RVA: 0x4e08770
        public void SetAwarded()
        {
            Awarded?.Invoke();
        }

        // PORTED_RVA: 0x4e0878c
        protected override void OnDeactivate()
        {
            foreach (ITrophyRoadSection section in Sections.Values)
            {
                section.ChapterCompleted -= OnChapterCompleted;
                section.PremiumStateChanged -= OnChapterPremiumChanged;
                section.PartChanged -= OnSectionPartChanged;
                section.PartCompleted -= RefreshSeenState;
                section.StateChanged -= OnSectionStateChanged;
                section.Deactivate();
            }
            _syncModel.Updated -= OnSyncModelUpdated;
            _marksSyncModels.Updated -= OnSyncMarksUpdated;
            _context.ModelView.SecondsRate.OnTick -= OnSecondsRateTick;
            _context.Player.QuestsCollection.QuestCompleted -= OnTrophyRoadQuestCompletedRecord;
            _context.Player.QuestsCollection.TaskCompleted -= OnTrophyRoadTaskCompletedRecord;
        }

        // PORTED_RVA: 0x4e09084
        public void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            writer.WriteKey("chains");
            writer.WriteDictionaryStart();
            bool needComma = false;
            foreach (KeyValuePair<string, string> pair in _chainIds)
            {
                if (needComma)
                {
                    writer.NextValue();
                }
                writer.WriteKeyValue(pair.Key, pair.Value);
                needComma = true;
            }
            writer.WriteDictionaryEnd();
            writer.NextValue();
            writer.WriteKeyValue("last_completed_quest_id", _lastCompletedQuestId ?? string.Empty);
            writer.NextValue();
            writer.WriteKeyValue("last_completed_task_id", _lastCompletedTaskId ?? string.Empty);
            writer.NextValue();
            writer.WriteKey("chapters");
            if (_sectionsBuilt)
            {
                writer.WriteDictionaryStart();
                bool chapterComma = false;
                foreach (ITrophyRoadChapter chapter in AllChapters)
                {
                    if (chapter.IsSerializable)
                    {
                        if (chapterComma)
                        {
                            writer.NextValue();
                        }
                        writer.WriteKey(chapter.Description.Id);
                        writer.WriteValue(chapter);
                        chapterComma = true;
                    }
                }
                writer.WriteDictionaryEnd();
            }
            else
            {
                writer.WriteValue(_rawChaptersNode);
            }
            writer.WriteDictionaryEnd();
        }
    }
}
