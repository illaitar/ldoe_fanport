// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Labels.CurrentLocationLabel
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;

namespace Assets.Core.Models.DomainSpecificLanguage.Labels
{
    public class CurrentLocationLabel : ILabel
    {
        // PORTED_RVA: 0x46703f4
        public CurrentLocationLabel(IDictionary<string, object> descrNode)
        {
        }

        // PORTED_RVA: 0x46703fc
        public string GetLabel(IEntity entity, IArguments arguments = default)
        {
            return entity.Context.Location != null ? entity.Context.Location.Id : string.Empty;
        }
    }
}
