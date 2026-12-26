// PORTED_CLASS: Assets.Core.Game.Dialogs.ActsDialog.Descriptions.ActDescription
using System.Collections.Generic;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Extensions;

namespace Assets.Core.Game.Dialogs.ActsDialog.Descriptions
{
    public class ActDescription : ExpandingActsItemDescription, IActDescription, IExpandingActsItemDescription
    {
        // PORTED_RVA: 0x52e30f4
        public string TitleTerm { get; }

        // PORTED_RVA: 0x52e30fc
        public string LongTitleTerm { get; }

        // PORTED_RVA: 0x52e3104
        public string RoadmapTitleTerm { get; }

        // PORTED_RVA: 0x52e310c
        public string DescriptionTerm { get; }

        // PORTED_RVA: 0x52e3114
        public string MissionTerm { get; }

        // PORTED_RVA: 0x52e311c
        public string RoadmapImage { get; }

        // PORTED_RVA: 0x52e3124
        public string Image { get; }

        // PORTED_RVA: 0x52e312c
        public string IconImage { get; }

        // PORTED_RVA: 0x52e3134
        public IRequirement CompleteRequirement { get; }

        // PORTED_RVA: 0x52e313c
        public IRequirement PremiumUnlockRequirement { get; }

        // PORTED_RVA: 0x52e3144
        public List<ActRewardDescription> PreviewActRewards { get; }

        // PORTED_RVA: 0x52e314c
        public List<ChapterDescription> ChaptersDescriptions { get; }

        // PORTED_RVA: 0x52e3154
        public IRequirement PremiumButtonRequirement { get; }

        // PORTED_RVA: 0x52e315c
        public IRequirement ShowOnRoadmapRequirement { get; }

        // PORTED_RVA: 0x52e3164
        public IRequirement ShowInListRequirement { get; }

        // PORTED_RVA: 0x52e316c
        public ActPremiumWindowDescription PremiumWindowDescription { get; }

        // PORTED_RVA: 0x52e3174
        public bool ShowRoadmapLongTitle { get; }

        // PORTED_RVA: 0x52e317c
        public ActDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            TitleTerm = descrNode.GetString("title", "");
            LongTitleTerm = descrNode.GetString("long_title", "");
            RoadmapTitleTerm = descrNode.GetString("roadmap_title", "");
            DescriptionTerm = descrNode.GetString("description", "");
            MissionTerm = descrNode.GetString("mission_term", "");
            RoadmapImage = descrNode.GetString("roadmap_image", "");
            Image = descrNode.GetString("image", "");
            IconImage = descrNode.GetString("icon_image", "");
            CompleteRequirement = BuildTypedDescription<IRequirement>(descrNode.TryGetNode("complete_requirement"));
            PremiumUnlockRequirement = BuildTypedDescription<IRequirement>(descrNode.TryGetNode("premium_unlock_requirement"));
            ShowRoadmapLongTitle = descrNode.GetBool("show_roadmap_long_title", true);

            IList<IDictionary<string, object>> rewardNodes = descrNode.GetNodeList("preview_act_rewards");
            PreviewActRewards = new List<ActRewardDescription>(rewardNodes.Count);
            foreach (IDictionary<string, object> node in rewardNodes)
            {
                PreviewActRewards.Add(new ActRewardDescription("", node));
            }

            IList<IDictionary<string, object>> chapterNodes = descrNode.GetNodeList("chapters");
            ChaptersDescriptions = new List<ChapterDescription>(chapterNodes.Count);
            foreach (IDictionary<string, object> node in chapterNodes)
            {
                ChaptersDescriptions.Add(new ChapterDescription("", node));
            }

            PremiumButtonRequirement = BuildTypedDescription<IRequirement>(descrNode.GetNode("premium_button_requirement"));
            ShowOnRoadmapRequirement = BuildTypedDescription<IRequirement>(descrNode.GetNode("show_on_roadmap_requirement"));
            ShowInListRequirement = BuildTypedDescription<IRequirement>(descrNode.TryGetNode("show_in_list_requirement"));
            PremiumWindowDescription = new ActPremiumWindowDescription(id, descrNode.GetNode("premium_window_description"));
        }
    }
}
