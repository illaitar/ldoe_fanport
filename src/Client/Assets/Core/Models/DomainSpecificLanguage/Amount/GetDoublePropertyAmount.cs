// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.GetDoublePropertyAmount
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Property;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount
{
    public class GetDoublePropertyAmount : Amount
    {
        private readonly string _property;

        // PORTED_RVA: 0x47d3440
        public GetDoublePropertyAmount(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _property = descrNode.GetString("property", string.Empty);
        }

        // PORTED_RVA: 0x47d34cc
        protected override double OnGenerate(IEntity entity, IArguments arguments = null)
        {
            return entity.TryGet<DoubleProperty>(_property)?.Value ?? 0.0;
        }
    }
}
