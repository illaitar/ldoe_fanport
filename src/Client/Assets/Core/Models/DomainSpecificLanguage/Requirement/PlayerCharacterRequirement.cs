// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.PlayerCharacterRequirement
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Core.Models.Typed;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class PlayerCharacterRequirement : Requirement, IWrappedRequirement, IRequirement, ITyped
    {
        private readonly IRequirement _requirement;

        // PORTED_RVA: 0x476d408
        public PlayerCharacterRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
            _requirement = BuildTyped<IRequirement>(descrNode.GetNode("requirement"));
        }

        // PORTED_RVA: 0x476d4c4
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            return _requirement.Check(GetEntity(entity, arguments), arguments);
        }

        // PORTED_RVA: 0x476d63c
        public IRequirement GetWrappedRequirement(IArguments arguments = null)
        {
            return _requirement;
        }

        // PORTED_RVA: 0x476d588
        public IEntity GetEntity(IEntity entity, IArguments arguments = null)
        {
            return entity.Context.Player.Character;
        }
    }
}
