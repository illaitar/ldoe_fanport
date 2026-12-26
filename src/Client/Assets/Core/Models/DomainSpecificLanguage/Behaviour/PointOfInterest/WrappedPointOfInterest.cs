// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.PointOfInterest.WrappedPointOfInterest
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.PointOfInterest
{
    public abstract class WrappedPointOfInterest : PointOfInterest
    {
        protected readonly IPointOfInterest _point;

        // PORTED_RVA: 0x46a6c48
        public WrappedPointOfInterest(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _point = BuildTypedDescription<IPointOfInterest>(descrNode.GetNode("point"));
        }
    }
}
