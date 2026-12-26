// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.EvaQuests.EvaQuestContracts.Descriptions.EvaQuestDialogViewDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Linq;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.EvaQuests.EvaQuestContracts.Descriptions
{
    public sealed class EvaQuestDialogViewDescription : global::Assets.Core.Models.Description.Description
    {
        // PORTED_RVA: 0x4f96c0c
        public global::Assets.Core.Models.DomainSpecificLanguage.Amount.IAmount ResetTsAmount { get; }
        // PORTED_RVA: 0x4f96c14
        public global::Assets.Core.Models.DomainSpecificLanguage.Reward.IReward ResetTimerReward { get; }
        // PORTED_RVA: 0x4f96c1c
        public global::Assets.Core.Models.DomainSpecificLanguage.Reward.IReward OnGenerateNewQuestsReward { get; }
        // PORTED_RVA: 0x4f96c24
        public global::Assets.Core.Models.DomainSpecificLanguage.Requirement.IRequirement GenerateNewQuestsRequirement { get; }
        // PORTED_RVA: 0x4f96c2c
        public string RandomId { get; }
        // PORTED_RVA: 0x4f96c34
        public string AvatarIcon { get; }
        // PORTED_RVA: 0x4f96c3c
        public string LocalizeDescription { get; }
        // PORTED_RVA: 0x4f96c44
        public global::System.Collections.Generic.IDictionary<string, global::Assets.Core.Game.Dialogs.OverlayDialogs.EvaQuests.Models.EvaQuestViewDescription> EvaQuestViews { get; }
        // PORTED_RVA: 0x4f96c4c
        public global::System.Collections.Generic.IDictionary<string, global::System.Collections.Generic.IList<string>> EvaQuest { get; }

        // PORTED_RVA: 0x4f93330
        public EvaQuestDialogViewDescription(global::Assets.Core.Manager.GameManager manager, global::System.Collections.Generic.IDictionary<string, object> descrNode)
            : base(string.Empty, descrNode)
        {
            EvaQuestViews = new global::System.Collections.Generic.Dictionary<string, global::Assets.Core.Game.Dialogs.OverlayDialogs.EvaQuests.Models.EvaQuestViewDescription>();
            LocalizeDescription = global::Extensions.RawNodeExtension.GetString(descrNode, "description", string.Empty);
            AvatarIcon = global::Extensions.RawNodeExtension.GetString(descrNode, "avatar_icon", string.Empty);
            RandomId = global::Extensions.RawNodeExtension.GetString(descrNode, "random_id", string.Empty);
            GenerateNewQuestsRequirement = manager.References.Requirements[global::Extensions.RawNodeExtension.GetString(descrNode, "generate_new_quests_requirement_id", string.Empty)].Requirement;
            OnGenerateNewQuestsReward = manager.References.Rewards[global::Extensions.RawNodeExtension.GetString(descrNode, "on_generate_new_quests_reward_id", "null")].Reward;
            ResetTimerReward = manager.References.Rewards[global::Extensions.RawNodeExtension.GetString(descrNode, "reset_time_reward_id", string.Empty)].Reward;
            ResetTsAmount = manager.References.Amounts[global::Extensions.RawNodeExtension.GetString(descrNode, "reset_time_amount_id", string.Empty)].Amount;
            global::System.Collections.Generic.IDictionary<string, object> viewsNode = global::Extensions.RawNodeExtension.GetNode(descrNode, "eva_quests_view");
            foreach (string key in viewsNode.Keys)
            {
                EvaQuestViews.Add(key, new global::Assets.Core.Game.Dialogs.OverlayDialogs.EvaQuests.Models.EvaQuestViewDescription(key, (global::System.Collections.Generic.IDictionary<string, object>)viewsNode[key]));
            }
            EvaQuest = global::Extensions.RawNodeExtension.GetDictionaryStringList(descrNode, "eva_quests");
        }

        // PORTED_RVA: 0x4f953e8
        public global::System.Collections.Generic.IList<string> GenerateQuests(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Models.Users.PlayerStorageModel evaQuestsStorage)
        {
            global::System.Collections.Generic.IList<string> currentQuests = global::Extensions.RawNodeExtension.GetStringList(evaQuestsStorage.PropertiesNode, "current_quests");
            if (currentQuests.Count != 0 && !GenerateNewQuestsRequirement.Check(manager.Player, manager.Player.Context.Arguments))
            {
                return currentQuests;
            }
            DeactivateCurrentQuests(manager, currentQuests);
            GenerateNewQuests(manager, currentQuests);
            evaQuestsStorage.SetProperty("current_quests", currentQuests);
            OnGenerateNewQuestsReward.Award(manager.Player, manager.EntityContext.Arguments);
            return currentQuests;
        }

        // PORTED_RVA: 0x4f96fd8
        private global::System.Collections.Generic.IList<string> GenerateNewQuests(global::Assets.Core.Manager.GameManager manager, global::System.Collections.Generic.IList<string> currentQuests)
        {
            global::Assets.Core.Models.Randoms.IRandomModel random = manager.Player.RandomModels[RandomId];
            global::System.Collections.Generic.HashSet<string> prevQuests = new global::System.Collections.Generic.HashSet<string>(currentQuests);
            currentQuests.Clear();
            global::System.Func<string, bool> notInPrev = null;
            foreach (string category in EvaQuest.Keys)
            {
                global::System.Collections.Generic.IList<string> categoryQuests = EvaQuest[category];
                global::System.Collections.Generic.IList<string> nonRepeating = categoryQuests.Count > 1
                    ? categoryQuests.Where(notInPrev ??= questId => !prevQuests.Contains(questId)).ToList()
                    : categoryQuests;
                global::System.Collections.Generic.List<string> candidates = categoryQuests.Where(questId =>
                    EvaQuestViews[questId].ShowRequirement.Check(manager.Player, manager.EntityContext.Arguments) &&
                    nonRepeating.Contains(questId)).ToList();
                if (candidates.Count != 0)
                {
                    int index = random.FromRange(0, candidates.Count, true);
                    currentQuests.Add(candidates[index]);
                }
            }
            return currentQuests;
        }

        // PORTED_RVA: 0x4f96c54
        private void DeactivateCurrentQuests(global::Assets.Core.Manager.GameManager manager, global::System.Collections.Generic.IList<string> currentQuests)
        {
            global::Assets.Core.Models.QuestsNew.QuestsCollection questsCollection = manager.Player.QuestsCollection;
            foreach (string questId in currentQuests)
            {
                if (questsCollection.TryGetActiveQuest(questId, out global::Assets.Core.Models.QuestsNew.IQuest quest) &&
                    quest.State == global::Assets.Core.Models.QuestsNew.Nodes.QuestNodeState.InProcess)
                {
                    questsCollection.CancelQuest(questId);
                }
            }
        }
    }
}
