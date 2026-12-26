// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.DampingAmount
using System;
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Amount.AmountObserver;
using Assets.Core.Models.Entity;
using Core.Models.Typed;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount
{
    public sealed class DampingAmount : Amount, IMultipleProxyAmount, IAmount, ITyped
    {
        // PORTED_RVA: 0x47ce03c
        public IAmount Base { get; }

        // PORTED_RVA: 0x47ce044
        public IAmount Damping { get; }

        // PORTED_RVA: 0x47ce04c
        public IAmount Sharpness { get; }

        // PORTED_RVA: 0x47ce054
        public IAmount Flatness { get; }

        // PORTED_RVA: 0x47ce05c
        public IEnumerable<IAmount> Amounts
        {
            get
            {
                yield return Base;
                yield return Damping;
                yield return Sharpness;
                yield return Flatness;
            }
        }

        // PORTED_RVA: 0x47ce110
        public DampingAmount(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            Base = BuildTyped<IAmount>(descrNode.GetValue("base", (object)0));
            Damping = BuildTyped<IAmount>(descrNode.GetValue("damping", (object)0));
            Sharpness = BuildTyped<IAmount>(descrNode.GetValue("sharpness", (object)0));
            Flatness = BuildTyped<IAmount>(descrNode.GetValue("flatness", (object)1));
        }

        // PORTED_RVA: 0x47ce434
        protected override double OnGenerate(IEntity entity, IArguments arguments = default)
        {
            double baseValue = Base.Generate(entity, arguments);
            double damping = Damping.Generate(entity, arguments);
            double sharpness = Sharpness.Generate(entity, arguments);
            double flatness = Flatness.Generate(entity, arguments);
            return baseValue * (1.0 / (Math.Pow(Math.Max(damping, 0.0) / flatness, sharpness) + 1.0));
        }
    }
}
