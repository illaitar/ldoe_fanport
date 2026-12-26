// PORTED_CLASS: Client.Factory.PaymentFactory
using System;
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Game.Shop.Views.Payment;
using Assets.Core.Manager;

namespace Client.Factory
{
    public class PaymentFactory : IFactory
    {
        private readonly Dictionary<string, Func<object[], object>> _variants = new Dictionary<string, Func<object[], object>>();

        // PORTED_RVA: 0x5350cc8
        public void Register(string key, Func<object[], object> type)
        {
            _variants[key] = type;
        }

        // PORTED_RVA: 0x6799aa0
        public T Build<T>(string key, params object[] arguments)
        {
            return (T)InnerBuild(key, arguments);
        }

        // PORTED_RVA: 0x5350d30
        public object Build(params object[] arguments)
        {
            throw new NotSupportedException();
        }

        // PORTED_RVA: 0x5350d68
        private object InnerBuild(string key, params object[] arguments)
        {
            if (key == "external")
            {
                GameManager manager = (GameManager)arguments[0];
                PaymentDescription paymentDescription = (PaymentDescription)arguments[1];
                PaymentDescription actual = paymentDescription.GetActualPaymentDescription(manager.Player);
                arguments[1] = actual;
                key = actual.Type;
            }

            return _variants[key](arguments);
        }

        // PORTED_RVA: 0x5350f4c
        public PaymentFactory()
        {
        }
    }
}
