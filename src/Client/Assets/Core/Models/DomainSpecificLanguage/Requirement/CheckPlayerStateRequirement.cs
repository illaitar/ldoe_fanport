// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.CheckPlayerStateRequirement
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class CheckPlayerStateRequirement : Requirement
    {
        private readonly string _state;

        // PORTED_RVA: 0x4755f8c
        public CheckPlayerStateRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
            _state = descrNode.GetString("state", "");
        }

        // PORTED_RVA: 0x4756040
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            return entity.Context.Player.CheckStateTrigger(_state);
        }
    }
}
