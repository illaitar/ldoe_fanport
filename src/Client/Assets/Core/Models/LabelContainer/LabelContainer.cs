// PORTED_CLASS: Assets.Core.Models.LabelContainer.LabelContainer
using System.Collections.Generic;
using Assets.Core.Models.DomainSpecificLanguage.Labels;

namespace Assets.Core.Models.LabelContainer
{
    public class LabelContainer : global::Assets.Core.Models.Description.Description, global::Assets.Core.Models.LabelContainer.ILabelContainer
    {
        // PORTED_RVA: 0x5d53a2c
        public ILabel Label { get; }

        // PORTED_RVA: 0x5d53a34
        public LabelContainer(string id, IDictionary<string, object> descrNode) : base(id, descrNode)
        {
            Label = BuildTypedDescription<ILabel>(descrNode);
        }
    }
}
