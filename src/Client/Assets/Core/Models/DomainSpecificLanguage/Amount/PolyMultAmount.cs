// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.PolyMultAmount
using System;
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount
{
    public class PolyMultAmount : Amount
    {
        private readonly List<IAmount> _amounts = new List<IAmount>();

        // PORTED_RVA: 0x47e139c
        public PolyMultAmount(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            foreach (IDictionary<string, object> node in descrNode.GetNodeList("amounts"))
            {
                _amounts.Add(BuildTyped<IAmount>(node));
            }
        }

        // PORTED_RVA: 0x47e1768
        protected override double OnGenerate(IEntity entity, IArguments arguments = null)
        {
            double result = 1.0;
            foreach (IAmount amount in _amounts)
            {
                result *= amount.Generate(entity, arguments);
                if (Math.Abs(result) < 0.0001)
                {
                    return 0.0;
                }
            }
            return result;
        }
    }
}
