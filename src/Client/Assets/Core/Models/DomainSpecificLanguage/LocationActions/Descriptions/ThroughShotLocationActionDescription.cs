// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.ThroughShotLocationActionDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions
{
    public class ThroughShotLocationActionDescription : WeaponPerkAttackLocationActionDescription
    {
        public float ShotLenght
        {
            // PORTED_RVA: 0x45e5d50
            get;
            // PORTED_RVA: 0x45e5d58
            private set;
        }

        // PORTED_RVA: 0x45e5d60
        public ThroughShotLocationActionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            ShotLenght = descrNode.GetFloat("shot_lenght");
        }
    }
}
