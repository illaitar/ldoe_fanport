// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.OverlayDialogLocationActionDescriptionWithParams
using Extensions;
using System.Collections.Generic;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions
{
    public class OverlayDialogLocationActionDescriptionWithParams : OverlayDialogLocationActionDescription
    {
        public string DialogId
        {
            // PORTED_RVA: 0x45e0198
            get;
        }

        public IDictionary<string, object> Params
        {
            // PORTED_RVA: 0x45e01a0
            get;
        }

        // PORTED_RVA: 0x45e01a8
        public OverlayDialogLocationActionDescriptionWithParams(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            DialogId = descrNode.GetString("dialog_id", string.Empty);
            Params = RawNodeDetacher.DetachRawNode(descrNode.TryGetNode("params"));
        }
    }
}
