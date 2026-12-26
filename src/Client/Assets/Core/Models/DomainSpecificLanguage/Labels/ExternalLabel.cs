// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Labels.ExternalLabel
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Labels
{
    public class ExternalLabel : ILabel
    {
        // PORTED_RVA: 0x46706f4
        public string Id { get; }

        // PORTED_RVA: 0x46706fc
        public ExternalLabel(IDictionary<string, object> descrNode)
        {
            Id = descrNode.GetString("id");
        }

        // PORTED_RVA: 0x4670788
        public string GetLabel(IEntity entity, IArguments arguments = default)
        {
            return entity.Context.References.Labels[Id].Label.GetLabel(entity, arguments);
        }
    }
}
