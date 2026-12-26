// PORTED_CLASS: Assets.Core.Models.Resources.ExperienceLevelsDescription
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Extensions;

namespace Assets.Core.Models.Resources
{
    public class ExperienceLevelsDescription : global::Assets.Core.Models.Description.Description
    {
        // PORTED_RVA: 0x5c13c54
        public IRequirement Requirement { get; }

        // PORTED_RVA: 0x5c13c5c
        public IList<ExperienceLevelDescription> Levels { get; }

        // PORTED_RVA: 0x5c13c64
        public ExperienceLevelsDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Requirement = BuildTypedDescription<IRequirement>(descrNode.TryGetNode("requirement", Consts.EmptyNode));
            Levels = new List<ExperienceLevelDescription>();
            IList<IDictionary<string, object>> levels = descrNode.GetNodeList("levels");
            for (int i = 0; i < levels.Count; i++)
            {
                Levels.Add(new ExperienceLevelDescription(i.ToString(), levels[i]));
            }
        }
    }
}
