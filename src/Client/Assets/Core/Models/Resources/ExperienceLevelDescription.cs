// PORTED_CLASS: Assets.Core.Models.Resources.ExperienceLevelDescription
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Extensions;

namespace Assets.Core.Models.Resources
{
    public class ExperienceLevelDescription : global::Assets.Core.Models.Description.Description
    {
        private readonly int _experience;

        // PORTED_RVA: 0x5c13a1c
        public int ExperienceAmount => _experience;

        // PORTED_RVA: 0x5c13a24
        public IReward Reward { get; }

        // PORTED_RVA: 0x5c13a2c
        public IRequirement LevelRequirement { get; }

        // PORTED_RVA: 0x5c13a34
        public ExperienceLevelDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _experience = descrNode.GetInt("experience", 0);
            IDictionary<string, object> rewardNode = descrNode.TryGetNode("reward");
            Reward = FactoryManager.Factory.Build<IReward>(rewardNode.GetString("type", "empty"), rewardNode);
            LevelRequirement = BuildTypedDescription<IRequirement>(descrNode.TryGetNode("level_requirement"));
        }
    }
}
