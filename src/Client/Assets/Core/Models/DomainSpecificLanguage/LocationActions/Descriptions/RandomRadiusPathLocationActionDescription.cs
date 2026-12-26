// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.RandomRadiusPathLocationActionDescription
using Extensions;
using System.Collections.Generic;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions
{
    public class RandomRadiusPathLocationActionDescription : LocationActionDescriptionBase
    {
        public float Radius
        {
            // PORTED_RVA: 0x45e190c
            get;
            // PORTED_RVA: 0x45e1914
            private set;
        }

        // PORTED_RVA: 0x45e191c
        public RandomRadiusPathLocationActionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Radius = descrNode.GetFloat("radius");
        }
    }
}
