// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.ConeSpawnLocationActionDescription
using Extensions;
using System.Collections.Generic;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions
{
    public class ConeSpawnLocationActionDescription : ConeWeaponAttackLocationActionDescription
    {
        public float Delay
        {
            // PORTED_RVA: 0x45da358
            get;
            // PORTED_RVA: 0x45da360
            set;
        }

        public string ActionId
        {
            // PORTED_RVA: 0x45da368
            get;
            // PORTED_RVA: 0x45da370
            set;
        }

        // PORTED_RVA: 0x45da378
        public ConeSpawnLocationActionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Delay = descrNode.GetFloat("delay");
            ActionId = descrNode.GetString("action_id", string.Empty);
        }
    }
}
