// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.InvestigationBoard.InvestigationBoardViewDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using System.Linq;
using Assets.Core.Manager;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.DomainSpecificLanguage.Amount.AmountContainer;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementContainer;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Assets.Core.Models.Randoms;
using Assets.Core.Models.Users;
using Extensions;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.InvestigationBoard
{
    public sealed class InvestigationBoardViewDescription : Description
    {
        private readonly IList<string> _dailyQuestIds;

        // PORTED_RVA: 0x4f89b34
        public int MaxDailyQuestCount { get; }

        // PORTED_RVA: 0x4f89b3c
        public int StoryQuestBoardPosition { get; }

        // PORTED_RVA: 0x4f89b44
        public int ItemsOnBoard { get; }

        // PORTED_RVA: 0x4f89b4c
        public IRequirement GenerateNewQuestsRequirement { get; }

        // PORTED_RVA: 0x4f89b54
        public IAmount ResetTSAmount { get; }

        // PORTED_RVA: 0x4f89b5c
        public IReward ResetTimerReward { get; }

        // PORTED_RVA: 0x4f89b64
        public string RandomId { get; }

        // PORTED_RVA: 0x4f89b6c
        public string ClaimRewardTextTerm { get; }

        // PORTED_RVA: 0x4f89b74
        public IDictionary<string, InvestigationQuestViewDescription> DailyQuestsViewDescriptions { get; }

        // PORTED_RVA: 0x4f89b7c
        public IDictionary<string, InvestigationDealViewDescription> DealsViewDescriptions { get; }

        // PORTED_RVA: 0x4f89b84
        public IDictionary<string, InvestigationNoteViewDescriptions> NotesViewDescriptions { get; }

        // PORTED_RVA: 0x4f8518c
        public InvestigationBoardViewDescription(GameManager manager, IDictionary<string, object> descrNode)
            : base(string.Empty, descrNode)
        {
            DailyQuestsViewDescriptions = new Dictionary<string, InvestigationQuestViewDescription>();
            DealsViewDescriptions = new Dictionary<string, InvestigationDealViewDescription>();
            NotesViewDescriptions = new Dictionary<string, InvestigationNoteViewDescriptions>();
            RandomId = descrNode.GetString("random_id", string.Empty);
            GenerateNewQuestsRequirement = manager.References.Requirements[descrNode.GetString("generate_new_quests_requirement", string.Empty)].Requirement;
            ResetTSAmount = manager.References.Amounts[descrNode.GetString("reset_ts_amount", string.Empty)].Amount;
            ResetTimerReward = manager.References.Rewards[descrNode.GetString("reset_timer_reward", string.Empty)].Reward;
            MaxDailyQuestCount = descrNode.GetInt("max_daily_quest_count", 0);
            StoryQuestBoardPosition = descrNode.GetInt("story_quest_board_position", 0);
            ItemsOnBoard = descrNode.GetInt("items_on_board", 0);
            ClaimRewardTextTerm = descrNode.GetString("claim_reward_text", string.Empty);

            IDictionary<string, object> dailyQuestsNode = descrNode.GetNode("daily_quests");
            foreach (string key in dailyQuestsNode.Keys)
            {
                DailyQuestsViewDescriptions.Add(key, new InvestigationQuestViewDescription(key, dailyQuestsNode.GetNode(key)));
            }

            IDictionary<string, object> dealsNode = descrNode.GetNode("deals");
            foreach (string key in dealsNode.Keys)
            {
                DealsViewDescriptions.Add(key, new InvestigationDealViewDescription(key, dealsNode.GetNode(key)));
            }

            IDictionary<string, object> notesNode = descrNode.GetNode("notes");
            foreach (string key in notesNode.Keys)
            {
                NotesViewDescriptions.Add(key, new InvestigationNoteViewDescriptions(key, notesNode.GetNode(key)));
            }

            _dailyQuestIds = DailyQuestsViewDescriptions.Keys.ToList();
        }

        // PORTED_RVA: 0x4f892e4
        public IList<string> GenerateDailyQuests(GameManager manager, PlayerStorageModel boardStorageModel)
        {
            IList<string> currentDailyQuests = boardStorageModel.PropertiesNode.GetStringList("current_daily_quests");
            if (GenerateNewQuestsRequirement.Check(manager.Player))
            {
                DeactivateDailyQuests(manager, currentDailyQuests);
                currentDailyQuests = GenerateNewDailyQuests(manager, currentDailyQuests);
                boardStorageModel.SetProperty("current_daily_quests", currentDailyQuests);
                ResetTimerReward.Award(manager.Player);
            }

            return currentDailyQuests;
        }

        // PORTED_RVA: 0x4f8a67c
        private IList<string> GenerateNewDailyQuests(GameManager manager, IList<string> currentQuests)
        {
            IRandomModel random = manager.Player.RandomModels[RandomId];
            HashSet<string> previousQuests = new HashSet<string>(currentQuests);
            currentQuests.Clear();
            IList<string> candidateIds = _dailyQuestIds;
            if (candidateIds.Count > 1)
            {
                candidateIds = candidateIds.Except(previousQuests).ToList();
            }

            List<string> reqMatchingIds = candidateIds
                .Where(id => DailyQuestsViewDescriptions[id].ShowRequirement.Check(manager.Player))
                .ToList();
            if (reqMatchingIds.Count > MaxDailyQuestCount)
            {
                return FillCollectionWithRandomElements(currentQuests, reqMatchingIds, random);
            }

            return reqMatchingIds;
        }

        // PORTED_RVA: 0x4f8a984
        private IList<string> FillCollectionWithRandomElements(IList<string> currentQuests, IReadOnlyList<string> reqMatchingIds, IRandomModel random)
        {
            for (int i = 0; i < MaxDailyQuestCount; i++)
            {
                int randIndex = random.FromRange(0, reqMatchingIds.Count);
                string questId = reqMatchingIds[randIndex];
                if (!currentQuests.Contains(questId))
                {
                    currentQuests.Add(questId);
                }
                else
                {
                    i--;
                }
            }

            return currentQuests;
        }

        // PORTED_RVA: 0x4f8a3a0
        private void DeactivateDailyQuests(GameManager manager, IList<string> currentQuests)
        {
            foreach (string questId in currentQuests)
            {
                if (manager.Player.QuestsCollection.ContainsQuest(questId))
                {
                    manager.Player.QuestsCollection.CancelQuest(questId);
                }
            }
        }
    }
}
