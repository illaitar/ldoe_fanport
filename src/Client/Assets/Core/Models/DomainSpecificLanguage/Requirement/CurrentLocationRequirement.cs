// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.CurrentLocationRequirement
using System.Collections.Generic;
using Assets.Core.Game.GlobalMap.Models;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Assets.Core.Models.GlobalMapMovementModel;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class CurrentLocationRequirement : Requirement
    {
        private readonly string _location;

        // PORTED_RVA: 0x4757ddc
        public CurrentLocationRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
            _location = descrNode.GetString("location", "");
        }

        // PORTED_RVA: 0x4757e90
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            GlobalMapLocationDescription current = entity.Context.Player.Get<GlobalMapMovement>("global_map").GlobalMapLocationDescription;
            if (current == null)
            {
                return false;
            }
            return _location == current.Id;
        }
    }
}
