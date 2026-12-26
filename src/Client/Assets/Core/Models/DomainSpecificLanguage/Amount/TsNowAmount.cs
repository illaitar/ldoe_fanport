// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.TsNowAmount
using System.Collections.Generic;
using Assets.Core.Manager;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount
{
    public class TsNowAmount : Amount
    {
        // PORTED_RVA: 0x47ec0f4
        public TsNowAmount(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
        }

        // PORTED_RVA: 0x47ec0fc
        protected override double OnGenerate(IEntity entity, IArguments arguments = null)
        {
            return GameManager.Instance.TsNow.Now;
        }
    }
}
