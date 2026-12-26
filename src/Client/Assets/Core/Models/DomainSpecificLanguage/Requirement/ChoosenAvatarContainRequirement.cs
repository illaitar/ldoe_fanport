// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.ChoosenAvatarContainRequirement
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Users;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class ChoosenAvatarContainRequirement : CharacterAvatarContainRequirement
    {
        private readonly IRequirement _requirement;

        // PORTED_RVA: 0x47563c8
        public ChoosenAvatarContainRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
            _requirement = BuildTyped<IRequirement>(descrNode.GetNode("requirement"));
        }

        // PORTED_RVA: 0x4756460
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            foreach (CharacterModel character in ((LocationModel)entity).Characters)
            {
                if (character.AvatarDescription.Id == _avatar && _requirement.Check(character))
                {
                    return true;
                }
            }
            return false;
        }
    }
}
