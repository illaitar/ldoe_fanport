// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.CharacterAvatarContainRequirement
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Users;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class CharacterAvatarContainRequirement : Requirement
    {
        protected readonly string _avatar;

        // PORTED_RVA: 0x4753e88
        public CharacterAvatarContainRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
            _avatar = descrNode.GetString("avatar", "");
        }

        // PORTED_RVA: 0x4753f3c
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            return ((LocationModel)entity).Characters.Any(character => character.AvatarDescription.Id == _avatar);
        }
    }
}
