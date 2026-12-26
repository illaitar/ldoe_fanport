// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Labels.StringFromArgumentsLabel
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Labels
{
    public class StringFromArgumentsLabel : ILabel
    {
        private string _stringId;

        // PORTED_RVA: 0x4673270
        public StringFromArgumentsLabel(IDictionary<string, object> descrNode)
        {
            _stringId = descrNode.GetString("string_id");
        }

        // PORTED_RVA: 0x46732fc
        public string GetLabel(IEntity entity, IArguments arguments = default)
        {
            return arguments?.GetString(_stringId) ?? string.Empty;
        }
    }
}
