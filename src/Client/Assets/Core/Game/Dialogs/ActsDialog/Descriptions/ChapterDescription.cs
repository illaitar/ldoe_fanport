// PORTED_CLASS: Assets.Core.Game.Dialogs.ActsDialog.Descriptions.ChapterDescription
using System.Collections.Generic;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Extensions;

namespace Assets.Core.Game.Dialogs.ActsDialog.Descriptions
{
    public class ChapterDescription : ExpandingActsItemDescription
    {
        // PORTED_RVA: 0x52e55f8
        public string TitleTerm { get; }

        // PORTED_RVA: 0x52e5600
        public string DescriptionTerm { get; }

        // PORTED_RVA: 0x52e5608
        public string Image { get; }

        // PORTED_RVA: 0x52e5610
        public IRequirement CompleteRequirement { get; }

        // PORTED_RVA: 0x52e5618
        public ActRewardDescription PreviewActReward { get; }

        // PORTED_RVA: 0x52e5620
        public List<MissionDescription> Missions { get; }

        // PORTED_RVA: 0x52e43d0
        public ChapterDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            TitleTerm = descrNode.GetString("title", "");
            DescriptionTerm = descrNode.GetString("description", "");
            Image = descrNode.GetString("image", "");
            CompleteRequirement = BuildTypedDescription<IRequirement>(descrNode.TryGetNode("complete_requirement"));
            PreviewActReward = new ActRewardDescription("", descrNode.GetNode("preview_act_reward"));
            IList<IDictionary<string, object>> missionNodes = descrNode.GetNodeList("missions");
            Missions = new List<MissionDescription>(missionNodes.Count);
            foreach (IDictionary<string, object> node in missionNodes)
            {
                Missions.Add(new MissionDescription(node.GetString("id", ""), node));
            }
        }

        // PORTED_RVA: 0x52e5bec
        public IEnumerable<IReward> GetPremiumRewards()
        {
            foreach (MissionDescription mission in Missions)
            {
                if (mission.PremiumReward != null)
                {
                    yield return mission.PremiumReward;
                }
            }
        }
    }
}
