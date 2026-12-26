// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.FirstEnterElapsedTimeAmount
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Users;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount
{
    public class FirstEnterElapsedTimeAmount : Amount
    {
        // PORTED_RVA: 0x47d1e84
        public FirstEnterElapsedTimeAmount(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
        }

        // PORTED_RVA: 0x47d1e88
        protected override double OnGenerate(IEntity entity, IArguments arguments = null)
        {
            return ((Player)entity).FirstLaunchTs;
        }
    }
}
