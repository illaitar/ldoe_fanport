// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.DroneModuleIsInstalledRequirement
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class DroneModuleIsInstalledRequirement : Requirement
    {
        private readonly string _moduleId;

        // PORTED_RVA: 0x4759c4c
        public DroneModuleIsInstalledRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
            _moduleId = descrNode.GetString("module_id", "");
        }

        // PORTED_RVA: 0x4759d00
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            return entity.Context.Player.Drone.CheckModuleIsInstalled(_moduleId);
        }
    }
}
