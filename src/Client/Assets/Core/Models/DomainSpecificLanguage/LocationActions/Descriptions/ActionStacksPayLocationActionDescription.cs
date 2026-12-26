// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.ActionStacksPayLocationActionDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions
{
    public class ActionStacksPayLocationActionDescription : OverlayDialogLocationActionDescription
    {
        public string ActionId
        {
            // PORTED_RVA: 0x45d5e98
            get;
        }

        public string ShopPackId
        {
            // PORTED_RVA: 0x45d5ea0
            get;
        }

        public IDictionary<string, object> DescriptionNode
        {
            // PORTED_RVA: 0x45d5ea8
            get;
        }

        // PORTED_RVA: 0x45d5eb0
        public ActionStacksPayLocationActionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            ActionId = descrNode.GetString("action_id", string.Empty);
            ShopPackId = descrNode.GetString("shop_pack_id", string.Empty);
            DescriptionNode = descrNode;
        }
    }
}
