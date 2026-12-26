// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.CharacterSneakLocationActionDescription
using Extensions;
using System.Collections.Generic;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions
{
    internal class CharacterSneakLocationActionDescription : LocationActionDescriptionBase
    {
        public string StealthActionOnId
        {
            // PORTED_RVA: 0x45d92c4
            get;
            // PORTED_RVA: 0x45d92cc
            private set;
        }

        public string StealthActionOffId
        {
            // PORTED_RVA: 0x45d92d4
            get;
            // PORTED_RVA: 0x45d92dc
            private set;
        }

        // PORTED_RVA: 0x45d92e4
        public CharacterSneakLocationActionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            StealthActionOffId = descrNode.GetString("stealth_action_off_id", string.Empty);
            StealthActionOnId = descrNode.GetString("stealth_action_on_id", string.Empty);
        }
    }
}
