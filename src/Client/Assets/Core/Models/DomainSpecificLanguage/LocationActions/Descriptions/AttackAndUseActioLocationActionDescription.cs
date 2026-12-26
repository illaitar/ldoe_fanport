// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.AttackAndUseActioLocationActionDescription
using Extensions;
using System.Collections.Generic;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions
{
    public class AttackAndUseActioLocationActionDescription : WeaponAttackLocationActionDescription
    {
        public string ActionId
        {
            // PORTED_RVA: 0x45d6580
            get;
            // PORTED_RVA: 0x45d6588
            private set;
        }

        // PORTED_RVA: 0x45d6590
        public AttackAndUseActioLocationActionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            ActionId = descrNode.GetString("action_id", string.Empty);
        }
    }
}
