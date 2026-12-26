// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.ExternalAmount
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Client.Models.References;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount
{
    public class ExternalAmount : Amount
    {
        private readonly string _amount;
        private IAmount _cachedAmount;

        public IAmount Amount
        {
            // PORTED_RVA: 0x47d1b14
            get => References.Instance.Amounts[_amount].Amount;
        }

        // PORTED_RVA: 0x47d1c14
        public ExternalAmount(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _amount = descrNode.GetString("id", string.Empty);
            if (string.IsNullOrEmpty(_amount))
            {
                _amount = descrNode.GetString("amount", string.Empty);
            }
        }

        // PORTED_RVA: 0x47d1cdc
        protected override double OnGenerate(IEntity entity, IArguments arguments = null)
        {
            _cachedAmount ??= References.Instance.Amounts[_amount].Amount;
            return _cachedAmount.Generate(entity, arguments);
        }
    }
}
