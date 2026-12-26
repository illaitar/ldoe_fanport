// PORTED_CLASS: Assets.Core.Models.Resources.Description.ExperienceResourceDescription
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.Entity;
using Extensions;

namespace Assets.Core.Models.Resources.Description
{
    public class ExperienceResourceDescription : ResourceDescription
    {
        private static readonly HashSet<string> _emptySpilloverBlockedSources = new HashSet<string>();

        // PORTED_RVA: 0x5c3e690
        public IList<ExperienceLevelsDescription> LevelsProgression { get; }

        // PORTED_RVA: 0x5c3e698
        public IAmount Modifier { get; }

        // PORTED_RVA: 0x5c3e6a0
        public IAmount TagModifier { get; }

        // PORTED_RVA: 0x5c3e6a8
        public string SpilloverResource { get; }

        // PORTED_RVA: 0x5c3e6b0
        public HashSet<string> SpilloverBlockedSources { get; }

        // PORTED_RVA: 0x5c3e6b8
        public ExperienceResourceDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            LevelsProgression = new List<ExperienceLevelsDescription>();
            IList<IDictionary<string, object>> levelsNodes = descrNode.GetNodeList("levels_progression");
            for (int i = 0; i < levelsNodes.Count; i++)
            {
                LevelsProgression.Add(new ExperienceLevelsDescription(i.ToString(), levelsNodes[i]));
            }

            Modifier = BuildTypedDescription<IAmount>(descrNode.GetValue("modifier", 0));
            TagModifier = BuildTypedDescription<IAmount>(descrNode.GetValue("tag_modifier", 0));
            SpilloverResource = descrNode.GetString("spillover_resource", string.Empty);
            SpilloverBlockedSources = descrNode.GetHashSetString("spillover_blocked_sources", _emptySpilloverBlockedSources);
        }

        // PORTED_RVA: 0x5c3eb88
        public IList<ExperienceLevelDescription> GetCurrentLevels(IEntity entity, IArguments arguments)
        {
            foreach (ExperienceLevelsDescription levels in LevelsProgression)
            {
                if (levels.Requirement.Check(entity, arguments))
                {
                    return levels.Levels;
                }
            }

            return LevelsProgression.First().Levels;
        }

        // PORTED_RVA: 0x5c3ef28
        public double GetCurrentMaxExperienceAmount(IEntity entity, IArguments arguments)
        {
            IList<ExperienceLevelDescription> levels = GetCurrentLevels(entity, arguments);
            return levels[levels.Count - 2].ExperienceAmount;
        }
    }
}
