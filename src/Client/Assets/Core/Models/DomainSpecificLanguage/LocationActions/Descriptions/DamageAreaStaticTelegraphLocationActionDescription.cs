// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.DamageAreaStaticTelegraphLocationActionDescription
using Extensions;
using System.Collections.Generic;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions
{
    public class DamageAreaStaticTelegraphLocationActionDescription : DamageAreaStaticLocationActionDescription
    {
        public float TelegraphDuration
        {
            // PORTED_RVA: 0x45db78c
            get;
        }

        // PORTED_RVA: 0x45db794
        public DamageAreaStaticTelegraphLocationActionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            TelegraphDuration = descrNode.GetFloat("telegraph_duration");
            Time += TelegraphDuration;
        }
    }
}
