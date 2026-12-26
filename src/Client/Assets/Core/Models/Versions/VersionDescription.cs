// PORTED_CLASS: Assets.Core.Models.Versions.VersionDescription
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Extensions;

namespace Assets.Core.Models.Versions
{
    public class VersionDescription : global::Assets.Core.Models.Description.Description
    {
        // PORTED_RVA: 0x5b7c148
        // PORTED_RVA: 0x5b7c150
        public bool Active { get; private set; }

        // PORTED_RVA: 0x5b7c158
        // PORTED_RVA: 0x5b7c160
        public IRequirement Requirement { get; private set; }

        // PORTED_RVA: 0x5b7c168
        public VersionDescription(string id, IDictionary<string, object> descrNode) : base(id, descrNode)
        {
            Active = descrNode.GetBool("active");
            IDictionary<string, object> node = descrNode.GetNode("requirement");
            Requirement = FactoryManager.Factory.Build<IRequirement>(node.GetString("type", ""), node);
        }
    }
}
