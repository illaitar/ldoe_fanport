// PORTED_CLASS: Assets.Core.Models.Effect.Views.ViewDescriptions.CompositeEffectViewDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.Effect.Views.ViewDescriptions
{
    public sealed class CompositeEffectViewDescription : EffectViewDescription
    {
        // PORTED_RVA: 0x5df8d20
        public IList<IEffectViewDescription> Effects { get; }

        // PORTED_RVA: 0x5df8d28
        public CompositeEffectViewDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Effects = CreateTypedDescriptionListWithId<IEffectViewDescription>(descrNode.GetNodeList("effects"));
        }
    }
}
