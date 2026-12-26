// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.DroneExistRequirement
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class DroneExistRequirement : Requirement
    {
        // PORTED_RVA: 0x47599b0
        public DroneExistRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
        }

        // PORTED_RVA: 0x4759a18
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            return entity.Context.Player.Drone.IsDroneExist();
        }
    }
}
