// PORTED_CLASS: Assets.Core.Game.Dialogs.ActsDialog.Core.ActsPanelModel
using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Any;
using Assets.Core.Game.Dialogs.ActsDialog.Descriptions;
using Assets.Core.Manager;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Model;
using Assets.Core.Models.QuestsNew;
using Assets.Core.Models.SerializableModels;

namespace Assets.Core.Game.Dialogs.ActsDialog.Core
{
    public class ActsPanelModel : IPanelModel, IModel, ISerializableObject
    {
        private readonly EntityContext _context;
        private readonly ActsDescription _description;
        private bool _isPanelInDefaultState;
        private readonly Dictionary<string, string> _missionQuestAssociations;
        private readonly QuestsCollection _activeQuests;
        private readonly List<string> _firstQuestInActList;

        // PORTED_RVA: 0x52eb230
        // PORTED_RVA: 0x52eb2e0
        public event Action<IPanelModel> ModelUpdated;

        // PORTED_RVA: 0x52eb390
        // PORTED_RVA: 0x52eb42c
        public event Action PremiumUnlocked;

        // PORTED_RVA: 0x52e6c30
        public string Id => "acts";

        // PORTED_RVA: 0x52eb4c8
        public bool IsSerializable => false;

        // PORTED_RVA: 0x52eb4d0
        public bool IsInit => true;

        // PORTED_RVA: 0x52eb4d8
        // PORTED_RVA: 0x52eb4e0
        public bool IsPanelInDefaultState
        {
            get => _isPanelInDefaultState;
            set
            {
                _isPanelInDefaultState = value;
                ModelUpdated?.Invoke(this);
            }
        }

        // PORTED_RVA: 0x52e77a4
        public ActsPanelModel(EntityContext context, ActsDescription description, IDictionary<string, object> initNode)
        {
            _firstQuestInActList = new List<string>();
            _isPanelInDefaultState = true;
            _context = context;
            _description = description;
            _activeQuests = _context.Player.QuestsCollection;
            _firstQuestInActList.Clear();
            _missionQuestAssociations = new Dictionary<string, string>();
            foreach (MissionDescription mission in _description.Acts.SelectMany(act => act.ChaptersDescriptions).SelectMany(chapter => chapter.Missions))
            {
                if (mission.IsFirstActMission)
                {
                    _firstQuestInActList.Add(mission.Id);
                }

                _missionQuestAssociations.Add(mission.Id, mission.QuestId);
            }

            Attach();
        }

        // PORTED_RVA: 0x52eb508
        private void Attach()
        {
            foreach (KeyValuePair<string, string> pair in _missionQuestAssociations)
            {
                if (_activeQuests.ContainsQuest(pair.Value))
                {
                    IQuest quest = _activeQuests.ActiveQuests[pair.Value];
                    quest.TaskFinishedEvent += OnTaskCompleted;
                    quest.QuestFinishedEvent += OnQuestCompleted;
                }
            }

            _activeQuests.AddEvent += OnQuestAdd;
            _activeQuests.CancelEvent += OnQuestCancel;
        }

        // PORTED_RVA: 0x52eb948
        private void OnQuestAdd(IQuestInfo questInfo)
        {
            if (!_missionQuestAssociations.ContainsValue(questInfo.Id))
            {
                return;
            }

            if (_firstQuestInActList.Contains(questInfo.Id))
            {
                ModelUpdated?.Invoke(this);
            }

            IQuest quest = _activeQuests.ActiveQuests[questInfo.Id];
            quest.TaskFinishedEvent += OnTaskCompleted;
            quest.QuestFinishedEvent += OnQuestCompleted;
        }

        // PORTED_RVA: 0x52ebd18
        public int GetActiveActsCount(GameManager manager)
        {
            return _description.Acts.Count(act => act.AccessRequirement.Check(manager.Player, manager.EntityContext.Arguments));
        }

        // PORTED_RVA: 0x52ebe08
        private void OnQuestCancel(IQuest quest)
        {
            if (!_missionQuestAssociations.ContainsValue(quest.Id))
            {
                return;
            }

            quest.TaskFinishedEvent -= OnTaskCompleted;
            quest.QuestFinishedEvent -= OnQuestCompleted;
        }

        // PORTED_RVA: 0x52ec03c
        public int GetCountNotify()
        {
            return _description.Acts.Sum(act => GetAvailableRewardsCountForAct(act));
        }

        // PORTED_RVA: 0x52ec0e4
        public int GetAvailableRewardsCountForAct(IActDescription actDescription)
        {
            return actDescription.ChaptersDescriptions.Sum(chapter => GetAvailableRewardsCountForChapter(chapter, actDescription));
        }

        // PORTED_RVA: 0x52ec25c
        public int GetAvailableRewardsCountForChapter(ChapterDescription chapterDescription, IActDescription actDescription)
        {
            return chapterDescription.Missions.Sum(mission => GetAvailableRewardsCountForMission(mission, actDescription));
        }

        // PORTED_RVA: 0x52ec35c
        public int GetAvailableRewardsCountForMission(MissionDescription mission, IActDescription actDescription)
        {
            if (!mission.CompleteRequirement.Check(_context.Player, _context.Arguments))
            {
                return 0;
            }

            int count = 0;
            if (!mission.PremiumRewardWasTakenRequirement.Check(_context.Player, _context.Arguments) &&
                actDescription.PremiumUnlockRequirement.Check(_context.Player, _context.Arguments))
            {
                count = (int)mission.PremiumRewardsCount.Generate(_context.Player, _context.Arguments);
            }

            if (!mission.RewardWasTakenRequirement.Check(_context.Player, _context.Arguments))
            {
                count += (int)mission.RewardsCount.Generate(_context.Player, _context.Arguments);
            }

            return count;
        }

        // PORTED_RVA: 0x52ec820
        private void OnTaskCompleted(string questId, string taskId)
        {
        }

        // PORTED_RVA: 0x52ec824
        private void OnQuestCompleted(string questId)
        {
            if (!string.IsNullOrEmpty(_missionQuestAssociations.FirstOrDefault(association => association.Value == questId).Key))
            {
                ModelUpdated?.Invoke(this);
            }
        }

        // PORTED_RVA: 0x52ec97c
        public void CallPremiumUnlocked()
        {
            PremiumUnlocked?.Invoke();
        }

        // PORTED_RVA: 0x52ec95c
        public void CallModelUpdate()
        {
            ModelUpdated?.Invoke(this);
        }

        // PORTED_RVA: 0x52ec998
        public void Serialize(ISerializeWriter writer)
        {
        }
    }
}
