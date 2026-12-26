// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.ContainStateRequirement
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Assets.Core.Models.States;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class ContainStateRequirement : Requirement
    {
        private readonly string _state;

        // PORTED_RVA: 0x475736c
        public ContainStateRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
            _state = descrNode.GetString("state", "");
        }

        // PORTED_RVA: 0x4757420
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            return entity.Get<IStates>("states").ContainsKey(_state);
        }
    }
}
