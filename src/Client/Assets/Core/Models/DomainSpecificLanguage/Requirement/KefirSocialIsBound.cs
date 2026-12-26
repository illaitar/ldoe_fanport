// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.KefirSocialIsBound
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class KefirSocialIsBound : Requirement
    {
        // PORTED_RVA: 0x476791c
        public KefirSocialIsBound(IDictionary<string, object> descrNode) : base(descrNode)
        {
        }

        // PORTED_RVA: 0x4767980
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            if (entity.Context.GameSessionManager == null)
            {
                return false;
            }
            return entity.Context.GameSessionManager.CurrentSession.Identity.KefirIdLinked;
        }
    }
}
