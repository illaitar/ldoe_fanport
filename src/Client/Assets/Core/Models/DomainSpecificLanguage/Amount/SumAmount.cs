// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.SumAmount
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Amount.AmountObserver;
using Assets.Core.Models.Entity;
using Core.Models.Typed;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount
{
    public class SumAmount : Amount, IMultipleProxyAmount, IAmount, ITyped
    {
        private readonly List<IAmount> _amounts = new List<IAmount>();

        public IEnumerable<IAmount> Amounts
        {
            // PORTED_RVA: 0x47e8f90
            get => _amounts;
        }

        // PORTED_RVA: 0x47e8f98
        public SumAmount(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            foreach (IDictionary<string, object> node in descrNode.GetNodeList("amounts"))
            {
                _amounts.Add(BuildTyped<IAmount>(node));
            }
        }

        // PORTED_RVA: 0x47e935c
        protected override double OnGenerate(IEntity entity, IArguments arguments = null)
        {
            double sum = 0.0;
            foreach (IAmount amount in _amounts)
            {
                sum += amount.Generate(entity, arguments);
            }
            return sum;
        }
    }
}
