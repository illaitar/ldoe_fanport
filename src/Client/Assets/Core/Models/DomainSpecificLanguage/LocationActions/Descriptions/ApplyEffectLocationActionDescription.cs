// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.ApplyEffectLocationActionDescription
using Extensions;
using System.Collections.Generic;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions
{
    public class ApplyEffectLocationActionDescription : LocationActionDescriptionBase
    {
        public string EffectId
        {
            // PORTED_RVA: 0x45d6424
            get;
        }

        public double Delay
        {
            // PORTED_RVA: 0x45d642c
            get;
        }

        // PORTED_RVA: 0x45d6434
        public ApplyEffectLocationActionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            EffectId = descrNode.GetString("effect_id", string.Empty);
            Delay = descrNode.GetDouble("delay");
        }
    }
}
