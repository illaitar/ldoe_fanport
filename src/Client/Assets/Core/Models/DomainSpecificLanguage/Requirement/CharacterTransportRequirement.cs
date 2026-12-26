// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.CharacterTransportRequirement
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Entity;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class CharacterTransportRequirement : Requirement
    {
        private readonly IRequirement _requirement;

        // PORTED_RVA: 0x4755cd8
        public CharacterTransportRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
            IDictionary<string, object> reqNode = descrNode.GetNode("requirement");
            _requirement = FactoryManager.Factory.Build<IRequirement>(reqNode.GetString("type", ""), reqNode);
        }

        // PORTED_RVA: 0x4755e90
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            if (entity is CharacterModel characterModel && characterModel.Transport != null)
            {
                return _requirement.Check(characterModel.Transport, arguments);
            }
            return false;
        }
    }
}
