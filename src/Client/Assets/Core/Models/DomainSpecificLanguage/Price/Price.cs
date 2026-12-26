// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Price.Price
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Core.Models.Typed;
using Extensions;
using Framework.Legacy.Core.Awaiter;

namespace Assets.Core.Models.DomainSpecificLanguage.Price
{
    public abstract class Price : IPrice, ITyped
    {
        // PORTED_RVA: 0x450c60c
        public string Type { get; }

        // PORTED_RVA: 0x450c614
        public virtual bool IsAsync => false;

        // PORTED_RVA: 0x450520c
        protected Price(IDictionary<string, object> descrNode)
        {
            Type = descrNode.GetString("type");
        }

        // PORTED_RVA: 0x679dfc0
        protected T BuildTyped<T>(IDictionary<string, object> rawData)
        {
            return FactoryManager.Factory.Build<T>(rawData.GetString("type"), rawData);
        }

        // PORTED_RVA: 0x450c61c
        protected virtual void Validate(IDictionary<string, object> descrNode)
        {
        }

        public abstract bool Check(IEntity entity, IArguments arguments = default, int count = 1);

        public abstract PaymentResult Pay(IEntity entity, IArguments arguments = default, int count = 1);

        // PORTED_RVA: 0x450c620
#pragma warning disable CS1998
        public virtual async IAwaiter<PaymentResult> PayAsync(IEntity entity, IArguments arguments = default)
        {
            return Pay(entity, arguments);
        }
#pragma warning restore CS1998
    }
}
