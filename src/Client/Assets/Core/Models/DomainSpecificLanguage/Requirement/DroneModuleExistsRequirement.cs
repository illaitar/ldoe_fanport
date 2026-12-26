// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.DroneModuleExistsRequirement
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class DroneModuleExistsRequirement : Requirement
    {
        private readonly string _moduleId;

        // PORTED_RVA: 0x4759ad4
        public DroneModuleExistsRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
            _moduleId = descrNode.GetString("module_id", "");
        }

        // PORTED_RVA: 0x4759b88
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            return entity.Context.Player.Drone.HasModule(_moduleId);
        }
    }
}
