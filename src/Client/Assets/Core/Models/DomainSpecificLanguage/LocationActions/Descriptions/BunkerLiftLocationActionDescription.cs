// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.BunkerLiftLocationActionDescription
using Extensions;
using System.Collections.Generic;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions
{
    public class BunkerLiftLocationActionDescription : LocationActionDescriptionBase
    {
        public string ContentView
        {
            // PORTED_RVA: 0x45d7aa4
            get;
        }

        // PORTED_RVA: 0x45d7aac
        public BunkerLiftLocationActionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            ContentView = descrNode.GetString("content_view", string.Empty);
        }
    }
}
