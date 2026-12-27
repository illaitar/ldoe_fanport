// PORTED_CLASS: Assets.Core.Game.Dialogs.TrophyRoad.Descriptions.SectionDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Models.DomainSpecificLanguage.Labels;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Extensions;

namespace Assets.Core.Game.Dialogs.TrophyRoad.Descriptions
{
    public class SectionDescription : global::Assets.Core.Models.Description.Description
    {
        // PORTED_RVA: 0x4e13b08
        public ILabel Name { get; }

        // PORTED_RVA: 0x4e13b10
        public string Icon { get; }

        // PORTED_RVA: 0x4e13b18
        public IRequirement Requirement { get; }

        // PORTED_RVA: 0x4e13b20
        public ILabel ChapterTitleRequirementLock { get; }

        // PORTED_RVA: 0x4e13b28
        public ITrophyRoadChainDescription Chain { get; }

        // PORTED_RVA: 0x4e13b30
        public SectionDescription(string id, IDictionary<string, object> descrNode) : base(id, descrNode)
        {
            Name = BuildTypedDescription<ILabel>(descrNode.GetValue<object>("name"));
            Icon = descrNode.GetString("icon", string.Empty);
            Requirement = BuildTypedDescription<IRequirement>(descrNode.TryGetNode("requirement"));
            ChapterTitleRequirementLock = BuildTypedDescription<ILabel>(descrNode.GetValue<object>("chapter_title_requirement_lock_term"));
            Chain = BuildTypedDescription<ITrophyRoadChainDescription>(string.Empty, descrNode.GetNode("chain"));
        }
    }
}
