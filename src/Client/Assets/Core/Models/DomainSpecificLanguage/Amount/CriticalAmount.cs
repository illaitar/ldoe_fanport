// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.CriticalAmount
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Amount.AmountObserver;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Assets.Core.Models.Entity;
using Core.Models.Typed;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount
{
    public class CriticalAmount : Amount, IMultipleProxyAmount, IAmount, ITyped
    {
        public readonly IAmount Regular;
        public readonly IAmount Critical;

        // PORTED_RVA: 0x47cd794
        public IEnumerable<IAmount> Amounts => GetAmounts();

        // PORTED_RVA: 0x47cd818
        public IRequirement Requirement { get; }

        // PORTED_RVA: 0x47cd820
        public CriticalAmount(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            Requirement = BuildTyped<IRequirement>(descrNode.TryGetNode("requirement"));
            Regular = BuildTyped<IAmount>(descrNode.GetNode("regular"));
            Critical = BuildTyped<IAmount>(descrNode.GetNode("critical"));
        }

        // PORTED_RVA: 0x47cd964
        protected override double OnGenerate(IEntity entity, IArguments arguments = default)
        {
            if (Requirement.Check(entity, arguments))
            {
                return Critical.Generate(entity, arguments);
            }
            return Regular.Generate(entity, arguments);
        }

        // PORTED_RVA: 0x47cd798
        private IEnumerable<IAmount> GetAmounts()
        {
            yield return Regular;
            yield return Critical;
        }
    }
}
