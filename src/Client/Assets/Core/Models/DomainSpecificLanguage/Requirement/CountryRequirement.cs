// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.CountryRequirement
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class CountryRequirement : Requirement
    {
        private readonly HashSet<string> _countries;
        private readonly bool _include;

        // PORTED_RVA: 0x4757a68
        public CountryRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
            _countries = descrNode.GetHashSetString("countries");
            _include = descrNode.GetBool("include", true);
        }

        // PORTED_RVA: 0x4757b38
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            string currencyCode = entity.Context.TransactionManager.GetStoreCurrencyCode().ToUpper();
            return _include ? _countries.Contains(currencyCode) : !_countries.Contains(currencyCode);
        }
    }
}
