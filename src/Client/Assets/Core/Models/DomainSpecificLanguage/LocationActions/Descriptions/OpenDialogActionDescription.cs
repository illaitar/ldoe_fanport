// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.OpenDialogActionDescription
using Extensions;
using System.Collections.Generic;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions
{
    public class OpenDialogActionDescription : LocationActionDescriptionBase
    {
        public string DialogId
        {
            // PORTED_RVA: 0x45dfe58
            get;
        }

        public IDictionary<string, object> Params
        {
            // PORTED_RVA: 0x45dfe60
            get;
        }

        // PORTED_RVA: 0x45dfe68
        public OpenDialogActionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            DialogId = descrNode.GetString("dialog_id", string.Empty);
            Params = RawNodeDetacher.DetachRawNode(descrNode.TryGetNode("params"));
        }
    }
}
