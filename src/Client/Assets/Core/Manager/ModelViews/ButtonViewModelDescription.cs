// PORTED_CLASS: Assets.Core.Manager.ModelViews.ButtonViewModelDescription
using System.Collections.Generic;
using Assets.Core.Manager.Triggers.Description;
using Assets.Core.Models.Description;
using Extensions;

namespace Assets.Core.Manager.ModelViews
{
    public class ButtonViewModelDescription : TypedDescription
    {
        // PORTED_RVA: 0x5837bd4
        public List<string> StateDescriptionIds { get; }

        // PORTED_RVA: 0x5837bdc
        public Descriptions<TriggerDescription> Triggers { get; }

        // PORTED_RVA: 0x5837be4
        public ButtonViewModelDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            StateDescriptionIds = descrNode.GetStringList("states");
            Triggers = Description.CreateTypedDescriptions<TriggerDescription>(descrNode.TryGetNode("triggers"));
        }
    }
}
