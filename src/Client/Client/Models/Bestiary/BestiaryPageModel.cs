// PORTED_CLASS: Client.Models.Bestiary.BestiaryPageModel
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Assets.Core.Any;
using Assets.Core.Factory;
using Assets.Core.Game.Shop.RewardInfo;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Assets.Core.Models.Model;
using Assets.Core.Models.QuestsNew;
using Assets.Core.Models.SerializableModels;
using Assets.Core.Models.Users;
using Extensions;
using I2.Loc;
using Utils;

namespace Client.Models.Bestiary
{
    public class BestiaryPageModel : IBestiaryPageModel, IModel, ISerializableObject
    {
        private readonly Player _player;
        private readonly HashSet<string> _awardedQuests;
        private readonly IBestiaryPageModel _previousPage;
        private readonly QuestsCollection _questsCollection;
        private readonly IRequirementObserver _requirementObserver;
        private readonly HashSet<string> _activeQuests = new HashSet<string>();
        private readonly string _mainQuestAllQuestsTerm;
        private readonly string _mainQuestPreviousPageTerm;
        private readonly string _analyticsCategory;
        private readonly string _analyticsAction;
        private readonly Action<string> _pinBestiaryQuestAction;
        private readonly string _claimRewardTerm;
        private readonly string _awardedQuestTerm;
        private const string AnalyticsClaimLabel = "claim_button";

        // PORTED_RVA: 0x4d8aa24
        // PORTED_RVA: 0x4d8aac0
        public event Action PageChanged;

        // PORTED_RVA: 0x4d8ab5c
        public bool IsSerializable => true;

        // PORTED_RVA: 0x4d8ab64
        public BestiaryPageDescription Description { get; }

        // PORTED_RVA: 0x4d8a4c0
        public BestiaryPageModel(Player player, BestiaryPageDescription description, IBestiaryPageModel previousPage, BestiaryDescription bestiaryDescription, Action<string> pinBestiaryQuestAction, IDictionary<string, object> initNode)
        {
            _player = player;
            _awardedQuests = initNode.GetHashSetString("awarded_quests");
            _previousPage = previousPage;
            Description = description;
            _questsCollection = _player.QuestsCollection;
            _requirementObserver = FactoryManager.Factory.Build<IRequirementObserver>(Description.AvailableRequirement.Type, _player, Description.AvailableRequirement);
            _mainQuestAllQuestsTerm = bestiaryDescription.MainQuestCompleteTasksTerm;
            _mainQuestPreviousPageTerm = bestiaryDescription.MainQuestCompletePreviousTasksTerm;
            _analyticsCategory = bestiaryDescription.AnalyticsCategory;
            _analyticsAction = bestiaryDescription.AnalyticsAction;
            _claimRewardTerm = bestiaryDescription.ClaimRewardTerm;
            _awardedQuestTerm = bestiaryDescription.AwardedQuestTerm;
            _pinBestiaryQuestAction = pinBestiaryQuestAction;
        }

        // PORTED_RVA: 0x4d8ab6c
        public void Init()
        {
            TryToStartQuests();
            _requirementObserver.Attach();
            _requirementObserver.Changed += OnRequirementChanged;
            _previousPage.PageChanged += OnPreviousChanged;
            _questsCollection.QuestCompleted += OnQuestCompleted;
        }

        // PORTED_RVA: 0x4d8ae44
        public void Dispose()
        {
            _requirementObserver.Changed -= OnRequirementChanged;
            _requirementObserver.Detach();
            _previousPage.PageChanged -= OnPreviousChanged;
            _questsCollection.QuestCompleted -= OnQuestCompleted;
        }

        // PORTED_RVA: 0x4d8b0b8
        public void Activate()
        {
        }

        // PORTED_RVA: 0x4d8b0bc
        public void Deactivate()
        {
            CancelQuests();
        }

        // PORTED_RVA: 0x4d8b3b0
        private void OnPreviousChanged()
        {
            TryToStartMainQuest();
        }

        // PORTED_RVA: 0x4d8b574
        public bool IsAvailable()
        {
            return Description.AvailableRequirement.Check(_player, _player.Context.Arguments);
        }

        // PORTED_RVA: 0x4d8b640
        public bool IsMainQuestActive()
        {
            return _questsCollection.GetQuestInfo(Description.MainQuestId).IsActive;
        }

        // PORTED_RVA: 0x4d8b718
        public bool IsCompleted()
        {
            return _questsCollection.GetQuestInfo(Description.MainQuestId).IsCompleted;
        }

        // PORTED_RVA: 0x4d8b7d8
        public bool IsAwarded(string questId)
        {
            return _awardedQuests.Contains(questId);
        }

        // PORTED_RVA: 0x4d8b830
        public string GetLocalizedMainQuestDescription(GameManager manager)
        {
            if (_activeQuests.Count > 0)
            {
                string term = LocalizationManager.GetTermTranslation(_mainQuestAllQuestsTerm);
                int remaining = Math.Max(0, Description.SimpleQuests.Count - _activeQuests.Count);
                return string.Format(term, remaining, Description.SimpleQuests.Count);
            }
            if (!_previousPage.IsCompleted())
            {
                string term = LocalizationManager.GetTermTranslation(_mainQuestPreviousPageTerm);
                string prevName = LocalizationManager.GetTermTranslation(_previousPage.Description.Name);
                return string.Format(term, "\"" + prevName + "\"");
            }
            IQuestInfo mainQuest = _questsCollection.GetQuestInfo(Description.MainQuestId);
            if (IsAwarded(Description.MainQuestId))
            {
                string term = LocalizationManager.GetTermTranslation(_awardedQuestTerm);
                string questName = LocalizationManager.GetTermTranslation(mainQuest.Description.QuestName);
                return string.Format(term, "\"" + questName + "\"");
            }
            ITaskInfo activeTask = mainQuest.GetAllTaskInfo().FirstOrDefault(task => task.State == TaskState.Paused || task.State == TaskState.InProcess);
            string taskTerm = activeTask == null ? _claimRewardTerm : activeTask.Description.Title;
            return LocalizationManager.GetTermTranslation(taskTerm);
        }

        // PORTED_RVA: 0x4d8bfd0
        public string GetLocalizedDescriptions()
        {
            StringBuilder sb = new StringBuilder(LocalizationManager.GetTermTranslation(Description.Descriptions[0]));
            if (_activeQuests.Count == 0)
            {
                sb.AppendLine();
                sb.AppendLine();
                sb.Append(LocalizationManager.GetTermTranslation(Description.Descriptions[1]));
            }
            IQuestInfo mainQuest = _questsCollection.GetQuestInfo(Description.MainQuestId);
            if (mainQuest.IsActive && mainQuest.IsCompleted)
            {
                sb.AppendLine();
                sb.AppendLine();
                sb.AppendLine(LocalizationManager.GetTermTranslation(Description.Descriptions[2]));
            }
            return sb.ToString();
        }

        // PORTED_RVA: 0x4d8c3f4
        public bool TryAwardQuestReward(string questId, GameManager manager)
        {
            IQuestInfo questInfo = _questsCollection.GetQuestInfo(questId);
            if (_awardedQuests.Contains(questId) || !questInfo.IsCompleted)
            {
                return false;
            }
            if (!Description.RewardByQuestIdCollection.TryGetValue(questId, out IReward reward))
            {
                return false;
            }
            _awardedQuests.Add(questId);
            reward.Award(_player, _player.Context.Arguments);
            BestiaryQuestInfo info = GetBestiaryQuestInfo(questId, manager);
            SingleRewardInfo singleReward = RewardInfoCalculator.GetInfo(info.RewardInfo, false).First();
            _player.Context.AnalyticsManager.CustomTrack(true, true, _analyticsCategory, _analyticsAction, AnalyticsClaimLabel, (int)singleReward.Amount, questId);
            PageChanged?.Invoke();
            return true;
        }

        // PORTED_RVA: 0x4d8adec
        private void TryToStartQuests()
        {
            if (IsAvailable() && !IsCompleted())
            {
                ClearQuests();
                StartQuests();
                TryToStartMainQuest();
                PageChanged?.Invoke();
            }
        }

        // PORTED_RVA: 0x4d8ce6c
        public IEnumerable<BestiaryQuestInfo> GetSimpleQuests(GameManager manager)
        {
            return Description.SimpleQuests.Select(questId => GetBestiaryQuestInfo(questId, manager));
        }

        // PORTED_RVA: 0x4d8cf6c
        public BestiaryQuestInfo GetMainQuest(GameManager manager)
        {
            return GetBestiaryQuestInfo(Description.MainQuestId, manager);
        }

        // PORTED_RVA: 0x4d8cfb0
        public int GetNotificationsCount()
        {
            return GetRewardsCount() + (IsNew() ? 1 : 0);
        }

        // PORTED_RVA: 0x4d8cfe0
        public int GetRewardsCount()
        {
            int count = Description.SimpleQuests.Count(questId => _questsCollection.GetQuestInfo(questId).IsCompleted && !_awardedQuests.Contains(questId));
            IQuestInfo mainQuest = _questsCollection.GetQuestInfo(Description.MainQuestId);
            if (mainQuest.IsCompleted && !_awardedQuests.Contains(mainQuest.Id))
            {
                count++;
            }
            return count;
        }

        // PORTED_RVA: 0x4d8d1d0
        public bool IsNew()
        {
            return IsAvailable() && !LdoePlayerPrefs.HasKey("bestiary_tab_" + Description.Id);
        }

        // PORTED_RVA: 0x4d8d280
        public void SetViewed()
        {
            LdoePlayerPrefs.SetInt("bestiary_tab_" + Description.Id, 1);
            PageChanged?.Invoke();
        }

        // PORTED_RVA: 0x4d8d338
        public bool GetNotificationNew()
        {
            return LdoePlayerPrefs.GetInt(Description.Id, 0) < 1;
        }

        // PORTED_RVA: 0x4d8d3b0
        public void PinBestiaryQuest(GameManager manager, string questId)
        {
            _pinBestiaryQuestAction(questId);
            PageChanged?.Invoke();
        }

        // PORTED_RVA: 0x4d8c730
        private BestiaryQuestInfo GetBestiaryQuestInfo(string questId, GameManager manager)
        {
            IReward reward = Description.RewardByQuestIdCollection[questId];
            IRewardInfo rewardInfo = FactoryManager.Factory.Build<IRewardInfo>(reward.Type, manager, reward);
            return new BestiaryQuestInfo(_questsCollection.GetQuestInfo(questId), rewardInfo, _awardedQuests.Contains(questId));
        }

        // PORTED_RVA: 0x4d8b700
        private IQuestInfo GetQuestInfo(string id)
        {
            return _questsCollection.GetQuestInfo(id);
        }

        // PORTED_RVA: 0x4d8ca64
        private void StartQuests()
        {
            foreach (string questId in Description.SimpleQuests)
            {
                IQuestInfo questInfo = _questsCollection.GetQuestInfo(questId);
                if (!questInfo.IsCompleted)
                {
                    if (!questInfo.IsActive)
                    {
                        _questsCollection.StartNewQuest(questId);
                    }
                    _activeQuests.Add(questId);
                }
            }
        }

        // PORTED_RVA: 0x4d8b0c0
        private void CancelQuests()
        {
            ClearQuests();
            foreach (string questId in Description.SimpleQuests)
            {
                _player.QuestsCollection.CancelQuest(questId);
            }
            _player.QuestsCollection.CancelQuest(Description.MainQuestId);
        }

        // PORTED_RVA: 0x4d8ca14
        private void ClearQuests()
        {
            _activeQuests.Clear();
        }

        // PORTED_RVA: 0x4d8b3b4
        private void TryToStartMainQuest()
        {
            IQuestInfo mainQuest = _questsCollection.GetQuestInfo(Description.MainQuestId);
            if (IsAvailable() && !mainQuest.IsActive && !mainQuest.IsCompleted && _activeQuests.Count == 0 && _previousPage.IsCompleted())
            {
                _player.QuestsCollection.StartNewQuest(Description.MainQuestId);
                PageChanged?.Invoke();
            }
        }

        // PORTED_RVA: 0x4d8d43c
        private void OnRequirementChanged(IRequirementObserver observer)
        {
            TryToStartQuests();
        }

        // PORTED_RVA: 0x4d8d440
        private void OnQuestCompleted(string questId)
        {
            if (_activeQuests.Remove(questId))
            {
                TryToStartMainQuest();
            }
            else if (questId != Description.MainQuestId)
            {
                return;
            }
            PageChanged?.Invoke();
        }

        // PORTED_RVA: 0x4d8c9f8
        private void CallChanged()
        {
            PageChanged?.Invoke();
        }

        // PORTED_RVA: 0x4d8d4e8
        public void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            writer.WriteKeyValue("awarded_quests", _awardedQuests);
            writer.WriteDictionaryEnd();
        }
    }
}
