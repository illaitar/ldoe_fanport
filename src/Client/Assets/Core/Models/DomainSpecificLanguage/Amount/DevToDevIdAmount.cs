// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.DevToDevIdAmount
using System.Collections.Generic;
using Assets.Core.Manager;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount
{
    public class DevToDevIdAmount : Amount
    {
        private readonly int _amount;

        // PORTED_RVA: 0x47cf12c
        public DevToDevIdAmount(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _amount = descrNode.GetInt("amount", 4);
        }

        // PORTED_RVA: 0x47cf19c
        protected override double OnGenerate(IEntity entity, IArguments arguments = default)
        {
            return AnalyticsManager.GetABVersion(_amount);
        }
    }
}
