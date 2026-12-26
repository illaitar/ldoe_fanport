// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Labels.SwitchLabel
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Labels
{
    public class SwitchLabel : ILabel
    {
        private readonly List<RequirementLabelPair> _cases;
        private readonly RequirementLabelPair _default;

        // PORTED_RVA: 0x4673514
        public SwitchLabel(IDictionary<string, object> descrNode)
        {
            _cases = descrNode.GetNodeList("cases").Select((IDictionary<string, object> raw) => new RequirementLabelPair(raw)).ToList();
            _default = new RequirementLabelPair(descrNode.TryGetNode("default"));
        }

        // PORTED_RVA: 0x46736f4
        public string GetLabel(IEntity entity, IArguments arguments = default)
        {
            foreach (RequirementLabelPair @case in _cases)
            {
                if (@case.Requirement.Check(entity, arguments))
                {
                    return @case.Label.GetLabel(entity, arguments);
                }
            }

            return _default.Label.GetLabel(entity, arguments) ?? string.Empty;
        }
    }
}
