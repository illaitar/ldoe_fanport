// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.DroneActiveSlotBusyRequirement
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Models.Model.Drone.Description;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class DroneActiveSlotBusyRequirement : Requirement
    {
        // PORTED_RVA: 0x4759878
        public DroneActiveSlotBusyRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
        }

        // PORTED_RVA: 0x47598e0
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            return entity.Context.Player.Drone.TryGetInstalledModule(out _, DroneModuleType.Active);
        }
    }
}
