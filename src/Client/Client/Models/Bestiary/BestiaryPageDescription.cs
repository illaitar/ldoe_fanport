// PORTED_CLASS: Client.Models.Bestiary.BestiaryPageDescription
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.Labels;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Extensions;

namespace Client.Models.Bestiary
{
    public class BestiaryPageDescription : Description
    {
        // PORTED_RVA: 0x4d8a9c4
        public IRequirement AvailableRequirement { get; }

        // PORTED_RVA: 0x4d8a9cc
        public string UnavailableTooltipCaption { get; }

        // PORTED_RVA: 0x4d8a9d4
        public ILabel UnavailableTooltipLabel { get; }

        // PORTED_RVA: 0x4d8a9dc
        public string Name { get; }

        // PORTED_RVA: 0x4d8a9e4
        public string PageSprite { get; }

        // PORTED_RVA: 0x4d8a9ec
        public string TabSprite { get; }

        // PORTED_RVA: 0x4d8a9f4
        public string ShortDescription { get; }

        // PORTED_RVA: 0x4d8a9fc
        public IList<string> Descriptions { get; }

        // PORTED_RVA: 0x4d8aa04
        public string MainQuestId { get; }

        // PORTED_RVA: 0x4d8aa0c
        public IReward MainQuestReward { get; }

        // PORTED_RVA: 0x4d8aa14
        public ICollection<string> SimpleQuests { get; } = new List<string>();

        // PORTED_RVA: 0x4d8aa1c
        public IDictionary<string, IReward> RewardByQuestIdCollection { get; } = new Dictionary<string, IReward>();

        // PORTED_RVA: 0x4d86604
        public BestiaryPageDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            AvailableRequirement = BuildTypedDescription<IRequirement>(descrNode.TryGetNode("available_requirement"));
            UnavailableTooltipCaption = descrNode.GetString("unavailable_tooltip_caption", string.Empty);
            UnavailableTooltipLabel = FactoryManager.Factory.Build<ILabel>(descrNode.GetValue("unavailable_tooltip_label", (object)string.Empty));
            Name = descrNode.GetString("name", string.Empty);
            PageSprite = descrNode.GetString("page_sprite", string.Empty);
            TabSprite = descrNode.GetString("tab_sprite", string.Empty);
            ShortDescription = descrNode.GetString("short_description", string.Empty);
            Descriptions = descrNode.GetStringList("descriptions");
            MainQuestId = descrNode.GetString("main_quest", string.Empty);
            MainQuestReward = BuildTypedDescription<IReward>(descrNode.TryGetNode("main_quest_reward"));
            SimpleQuests = new List<string>();
            foreach (IDictionary<string, object> questNode in descrNode.GetNodeList("quests"))
            {
                string questId = questNode.GetString("quest_id", string.Empty);
                IReward reward = BuildTypedDescription<IReward>(questNode.TryGetNode("reward"));
                SimpleQuests.Add(questId);
                RewardByQuestIdCollection.Add(questId, reward);
            }
            RewardByQuestIdCollection.Add(MainQuestId, MainQuestReward);
        }
    }
}
