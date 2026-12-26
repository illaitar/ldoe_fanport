// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.AmountFactory
using System;
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount
{
    public class AmountFactory : global::Assets.Core.Factory.Factory
    {
        // PORTED_RVA: 0x47c7db0
        public override object Build(params object[] arguments)
        {
            object obj = arguments[0];
            if (obj.GetType().IsValueType || obj is ISimpleCustomValue)
            {
                return new SimpleAmount(Convert.ToDouble(obj));
            }
            IDictionary<string, object> dictionary = (IDictionary<string, object>)obj;
            return Build(dictionary.GetString("type", string.Empty), arguments);
        }

        // PORTED_RVA: 0x47c7f40
        public AmountFactory()
        {
        }
    }
}
