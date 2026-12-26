// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.DelayProxyLocationActionDescription
using Extensions;
using System.Collections.Generic;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions
{
    public class DelayProxyLocationActionDescription : ProxyLocationActionDescription
    {
        public double Delay
        {
            // PORTED_RVA: 0x45db8ec
            get;
        }

        public HashSet<string> InterruptionStates
        {
            // PORTED_RVA: 0x45db8f4
            get;
        }

        public bool InterruptOnCharacterDeath
        {
            // PORTED_RVA: 0x45db8fc
            get;
        }

        // PORTED_RVA: 0x45db904
        public DelayProxyLocationActionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Delay = descrNode.GetDouble("delay");
            InterruptionStates = descrNode.GetHashSetString("interruption_states");
            InterruptOnCharacterDeath = descrNode.GetBool("interrupt_on_character_death");
        }
    }
}
