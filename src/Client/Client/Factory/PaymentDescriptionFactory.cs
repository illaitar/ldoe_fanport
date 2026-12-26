// PORTED_CLASS: Client.Factory.PaymentDescriptionFactory
using System.Collections.Generic;
using Assets.Core.Game.Shop.Views.Payment;
using Extensions;

namespace Client.Factory
{
    public class PaymentDescriptionFactory : Assets.Core.Factory.Factory
    {
        // PORTED_RVA: 0x5350b44
        public override object Build(params object[] arguments)
        {
            object first = arguments[0];
            if (first is string || first is StringValueCustom)
            {
                return new ExternalPaymentDescription(first.ToString());
            }

            IDictionary<string, object> node = (IDictionary<string, object>)first;
            string type = node.GetString("type", string.Empty);
            return Build(type, arguments);
        }

        // PORTED_RVA: 0x5350cc0
        public PaymentDescriptionFactory()
        {
        }
    }
}
