// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Price.PriceBuilder.PriceBuilder
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Calculators;
using Assets.Core.Models.Entity;
using Core.Models.Typed;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Price.PriceBuilder
{
    public abstract class PriceBuilder : IPriceBuilder, ITyped
    {
        protected ICalculator Calculator;

        // PORTED_RVA: 0x451682c
        public string Type { get; private set; }

        // PORTED_RVA: 0x451683c
        protected PriceBuilder(IDictionary<string, object> descrNode)
        {
            Type = descrNode.GetString("type");
            Calculator = BuildTypedDescription<ICalculator>(descrNode.GetNode("calculator"));
        }

        public abstract double Generate(IEntity entity, IArguments arguments = default);

        public abstract void Pay(IEntity entity, IArguments arguments = default);

        // PORTED_RVA: 0x679e2ec
        protected T BuildTypedDescription<T>(IDictionary<string, object> node)
        {
            return FactoryManager.Factory.Build<T>(node.GetString("type"), node);
        }
    }
}
