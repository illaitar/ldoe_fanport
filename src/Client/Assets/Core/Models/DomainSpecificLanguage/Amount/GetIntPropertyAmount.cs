// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.GetIntPropertyAmount
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Property;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount
{
    public class GetIntPropertyAmount : Amount
    {
        private readonly string _property;

        // PORTED_RVA: 0x47d35ac
        public GetIntPropertyAmount(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _property = descrNode.GetString("property", string.Empty);
        }

        // PORTED_RVA: 0x47d3638
        protected override double OnGenerate(IEntity entity, IArguments arguments = null)
        {
            return entity.TryGet<IntProperty>(_property)?.Value ?? 0;
        }
    }
}
