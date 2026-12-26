// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.DragBoxRequirement
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Users;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class DragBoxRequirement : Requirement
    {
        private readonly string _dragBox;

        // PORTED_RVA: 0x4759618
        public DragBoxRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
            _dragBox = descrNode.GetString("drag_box", "");
        }

        // PORTED_RVA: 0x47596cc
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            return ((LocationModel)entity).DragBoxObjects.ContainsKey(_dragBox);
        }
    }
}
