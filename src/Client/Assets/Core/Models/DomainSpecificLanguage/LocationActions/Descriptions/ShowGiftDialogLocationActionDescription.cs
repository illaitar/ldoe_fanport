// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.ShowGiftDialogLocationActionDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions
{
    public class ShowGiftDialogLocationActionDescription : LocationActionDescriptionBase
    {
        public string Action
        {
            // PORTED_RVA: 0x45e2f18
            get;
        }

        public string Content
        {
            // PORTED_RVA: 0x45e2f20
            get;
        }

        public string SyncRule
        {
            // PORTED_RVA: 0x45e2f28
            get;
        }

        // PORTED_RVA: 0x45e2f30
        public ShowGiftDialogLocationActionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Action = descrNode.GetString("action");
            Content = descrNode.GetString("content");
            SyncRule = descrNode.GetString("sync_rule");
        }
    }
}
