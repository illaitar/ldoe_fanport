// PORTED_CLASS: Assets.Core.Game.Dialogs.TrophyRoad.Descriptions.ChapterDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Game.Dialogs.TrophyRoad.Models;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Extensions;

namespace Assets.Core.Game.Dialogs.TrophyRoad.Descriptions
{
    public class ChapterDescription : global::Assets.Core.Models.Description.Description
    {
        // PORTED_RVA: 0x4e12a48
        public IRequirement OldPlayersCompleteRequirement { get; }

        // PORTED_RVA: 0x4e12a50
        public IReward StartReward { get; }

        // PORTED_RVA: 0x4e12a58
        public IReward CompleteReward { get; }

        // PORTED_RVA: 0x4e12a60
        public string Name { get; }

        // PORTED_RVA: 0x4e12a68
        public string ButtonIcon { get; }

        // PORTED_RVA: 0x4e12a70
        public string VideoView { get; }

        // PORTED_RVA: 0x4e12a78
        public string PremiumPackId { get; }

        // PORTED_RVA: 0x4e12a80
        public List<string> Descriptions { get; }

        // PORTED_RVA: 0x4e12a88
        public NotifyDescription CompleteChapterNotify { get; }

        // PORTED_RVA: 0x4e12a90
        public Descriptions<PartDescription> Parts { get; }

        // PORTED_RVA: 0x4e12a98
        public IReward ShowcaseReward { get; }

        // PORTED_RVA: 0x4e12aa0
        public IReward ShowcasePremiumReward { get; }

        // PORTED_RVA: 0x4e12aa8
        public ChapterDescription(string id, IDictionary<string, object> descrNode) : base(id, descrNode)
        {
            IDictionary<string, object> oldPlayersNode = descrNode.TryGetNode("old_players_complete_requirement");
            OldPlayersCompleteRequirement = oldPlayersNode.Count == 0
                ? Requirement.False
                : BuildTypedDescription<IRequirement>(oldPlayersNode);
            StartReward = BuildTypedDescription<IReward>(descrNode.TryGetNode("start_reward"));
            CompleteReward = BuildTypedDescription<IReward>(descrNode.TryGetNode("complete_reward"));
            Name = descrNode.GetString("name", string.Empty);
            ButtonIcon = descrNode.GetString("button_icon", string.Empty);
            Descriptions = descrNode.GetStringList("descriptions");
            CompleteChapterNotify = new NotifyDescription(descrNode.GetNode("complete_chapter_notify"));
            VideoView = descrNode.GetString("video_view", string.Empty);
            PremiumPackId = descrNode.GetString("premium_pack_id", string.Empty);
            Parts = CreateDescriptions<PartDescription>(descrNode.GetNode("parts"));
            IDictionary<string, object> showcaseNode = descrNode.TryGetNode("chapter_showcase_reward");
            ShowcaseReward = BuildTypedDescription<IReward>(showcaseNode.TryGetNode("reward"));
            ShowcasePremiumReward = BuildTypedDescription<IReward>(showcaseNode.TryGetNode("premium_reward"));
        }

        // PORTED_RVA: 0x4e130a0
        public string GetCurrentDescription(ITrophyRoadChapter model)
        {
            return (model.Started, model.InProgress, model.Completed) switch
            {
                (false, _, _) => Descriptions[0],
                (true, true, _) => Descriptions[1],
                (true, false, true) => Descriptions[2],
            };
        }
    }
}
