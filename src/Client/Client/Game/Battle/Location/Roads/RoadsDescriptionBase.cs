// PORTED_CLASS: Client.Game.Battle.Location.Roads.RoadsDescriptionBase
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Manager;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Assets.Core.Models.Location;
using Extensions;
using UnityEngine;

namespace Client.Game.Battle.Location.Roads
{
    public abstract class RoadsDescriptionBase : TypedDescription, IRoadsDescription
    {
        // PORTED_RVA: 0x5255a90
        public IRequirement CanCharacterLeaveTrails { get; }

        // PORTED_RVA: 0x52552f0
        protected RoadsDescriptionBase(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            IDictionary<string, object> node = descrNode.TryGetNode("can_character_leave_trails", Consts.TrueRequirementNode);
            CanCharacterLeaveTrails = BuildTypedDescription<IRequirement>(node);
        }

        public abstract IRoadsController CreateRoadsController(GameManager manager, LocationDescription description, Camera camera, Transform locationTransform);
    }
}
