// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.BunkerTerminalLocationActionDescription
using Extensions;
using System.Collections.Generic;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions
{
    public class BunkerTerminalLocationActionDescription : LocationActionDescriptionBase
    {
        public float Duration
        {
            // PORTED_RVA: 0x45d7b48
            get;
            // PORTED_RVA: 0x45d7b50
            private set;
        }

        // PORTED_RVA: 0x45d7b58
        public BunkerTerminalLocationActionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Duration = descrNode.GetFloat("duration");
        }
    }
}
