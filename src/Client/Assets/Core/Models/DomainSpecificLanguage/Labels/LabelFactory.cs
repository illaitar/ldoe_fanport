// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Labels.LabelFactory
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Labels
{
    public class LabelFactory : global::Assets.Core.Factory.Factory
    {
        // PORTED_RVA: 0x4671480
        public LabelFactory()
        {
        }

        // PORTED_RVA: 0x4671188
        public override object Build(params object[] arguments)
        {
            object obj = arguments[0];
            if (obj == null)
            {
                return EmptyLabel.Instance;
            }

            if (obj is string || obj is float || obj is int || obj is long || obj is StringValueCustom || obj is ISimpleCustomValue)
            {
                if (string.IsNullOrEmpty(obj.ToString()))
                {
                    return EmptyLabel.Instance;
                }

                Dictionary<string, object> dictionary = new Dictionary<string, object>();
                dictionary.Add("label", obj.ToString());
                return new StringLabel(dictionary);
            }

            IDictionary<string, object> dictionary2 = (IDictionary<string, object>)obj;
            return Build(dictionary2.GetString("type"), arguments);
        }
    }
}
