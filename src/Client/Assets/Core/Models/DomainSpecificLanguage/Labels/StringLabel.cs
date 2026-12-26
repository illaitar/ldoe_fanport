// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Labels.StringLabel
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Labels
{
    public class StringLabel : ILabel
    {
        private readonly string _label;

        // PORTED_RVA: 0x46713f4
        public StringLabel(IDictionary<string, object> descrNode)
        {
            _label = descrNode.GetString("label");
        }

        // PORTED_RVA: 0x467350c
        public string GetLabel(IEntity entity, IArguments arguments = default)
        {
            return _label;
        }
    }
}
