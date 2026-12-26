// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Labels.AmountLabel
using System.Collections.Generic;
using System.Globalization;
using Assets.Core.Factory;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.Entity;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Labels
{
    public class AmountLabel : ILabel
    {
        private readonly IAmount _amount;
        private readonly bool _isInt;

        // PORTED_RVA: 0x466fc50
        public AmountLabel(IDictionary<string, object> descrNode)
        {
            _amount = FactoryManager.Factory.Build<IAmount>(descrNode.GetValue("amount", 0));
            _isInt = descrNode.GetBool("is_int", false);
        }

        // PORTED_RVA: 0x466fde8
        public string GetLabel(IEntity entity, IArguments arguments = default)
        {
            double num = _amount.Generate(entity, arguments);
            if (_isInt)
            {
                return ((int)num).ToString();
            }

            return num.ToString(CultureInfo.InvariantCulture);
        }
    }
}
