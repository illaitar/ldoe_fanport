// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.MultipleShotLocationActionDescription
using Extensions;
using System.Collections.Generic;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions
{
    public class MultipleShotLocationActionDescription : WeaponPerkAttackLocationActionDescription
    {
        public int ShotCount
        {
            // PORTED_RVA: 0x45df0ac
            get;
            // PORTED_RVA: 0x45df0b4
            private set;
        }

        public double ShotDelay
        {
            // PORTED_RVA: 0x45df0bc
            get;
            // PORTED_RVA: 0x45df0c4
            private set;
        }

        // PORTED_RVA: 0x45df0cc
        public MultipleShotLocationActionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            ShotCount = descrNode.GetInt("shot_count");
            ShotDelay = descrNode.GetDouble("shot_delay");
        }
    }
}
