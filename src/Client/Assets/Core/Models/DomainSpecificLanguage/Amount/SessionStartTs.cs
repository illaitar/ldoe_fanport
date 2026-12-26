// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.SessionStartTs
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount
{
    public class SessionStartTs : Amount
    {
        private static double _sessionStartTime;

        // PORTED_RVA: 0x47e6880
        public SessionStartTs(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
        }

        // PORTED_RVA: 0x47e6888
        protected override double OnGenerate(IEntity entity, IArguments arguments = null)
        {
            return entity.Context.SessionStartTs;
        }
    }
}
