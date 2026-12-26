// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.DriveTransportRequirement
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class DriveTransportRequirement : Requirement
    {
        // PORTED_RVA: 0x4759754
        public DriveTransportRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
        }

        // PORTED_RVA: 0x47597bc
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            return !string.IsNullOrEmpty(entity.Context.Player.Transport.Current);
        }
    }
}
