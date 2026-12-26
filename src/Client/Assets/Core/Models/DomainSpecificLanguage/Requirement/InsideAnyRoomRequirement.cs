// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.InsideAnyRoomRequirement
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class InsideAnyRoomRequirement : RoomRequirement
    {
        // PORTED_RVA: 0x4763df8
        public InsideAnyRoomRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
        }

        // PORTED_RVA: 0x4763e00
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            return FindRoom(entity, arguments).IsRight;
        }
    }
}
