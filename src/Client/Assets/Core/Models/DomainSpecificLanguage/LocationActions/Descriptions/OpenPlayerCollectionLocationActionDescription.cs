// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.OpenPlayerCollectionLocationActionDescription
using Extensions;
using System.Collections.Generic;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions
{
    public class OpenPlayerCollectionLocationActionDescription : OpenDialogActionDescription
    {
        public string CollectionId
        {
            // PORTED_RVA: 0x45dff40
            get;
        }

        // PORTED_RVA: 0x45dff48
        public OpenPlayerCollectionLocationActionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            CollectionId = descrNode.GetString("collection_id", string.Empty);
        }
    }
}
