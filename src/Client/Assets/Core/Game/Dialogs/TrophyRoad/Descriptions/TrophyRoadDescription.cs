// PORTED_CLASS: Assets.Core.Game.Dialogs.TrophyRoad.Descriptions.TrophyRoadDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.Labels;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Extensions;

namespace Assets.Core.Game.Dialogs.TrophyRoad.Descriptions
{
    public class TrophyRoadDescription : global::Assets.Core.Models.Description.Description
    {
        // PORTED_RVA: 0x4e14aa8
        public Descriptions<SectionDescription> Sections { get; }

        // PORTED_RVA: 0x4e14ab0
        public Descriptions<ITrophyRoadChainDescription> Chains { get; }

        // PORTED_RVA: 0x4e14ab8
        public Descriptions<ChapterDescription> Chapters { get; }

        // PORTED_RVA: 0x4e14ac0
        public string MoreChapterRewardsDialogDescriptionTerm { get; }

        // PORTED_RVA: 0x4e14ac8
        public string GetRewardsDialogCaption { get; }

        // PORTED_RVA: 0x4e14ad0
        public string FailClaimRewardsTerm { get; }

        // PORTED_RVA: 0x4e14ad8
        public IRequirement StayHomeRequirement { get; }

        // PORTED_RVA: 0x4e14ae0
        public IRequirement IsPremiumByChaptersModeRequirement { get; }

        // PORTED_RVA: 0x4e14ae8
        public ILabel ChapterTitleLock { get; }

        // PORTED_RVA: 0x4e14af0
        public TrophyRoadDescription(IDictionary<string, object> descrNode, IDictionary<string, object> chainsNode, IDictionary<string, object> chaptersNode) : base("trophy_road", descrNode)
        {
            Sections = CreateDescriptions<SectionDescription>(descrNode.GetNode("sections"));
            Chains = CreateTypedDescriptions<ITrophyRoadChainDescription>(chainsNode);
            Chapters = CreateDescriptions<ChapterDescription>(chaptersNode);
            MoreChapterRewardsDialogDescriptionTerm = descrNode.GetString("more_chapter_rewards_dialog_description_term", string.Empty);
            GetRewardsDialogCaption = descrNode.GetString("get_rewards_dialog_caption", string.Empty);
            FailClaimRewardsTerm = descrNode.GetString("fail_claim_rewards_term", string.Empty);
            StayHomeRequirement = BuildTypedDescription<IRequirement>(descrNode.TryGetNode("stay_home_requirement", Consts.FalseRequirementNode));
            IsPremiumByChaptersModeRequirement = BuildTypedDescription<IRequirement>(descrNode.TryGetNode("is_premium_by_chapters_mode_requirement", Consts.FalseRequirementNode));
            ChapterTitleLock = BuildTypedDescription<ILabel>(descrNode.GetValue<object>("default_chapter_title_lock_term"));
        }
    }
}
