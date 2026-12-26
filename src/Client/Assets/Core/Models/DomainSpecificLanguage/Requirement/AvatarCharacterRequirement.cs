// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.AvatarCharacterRequirement
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Entity;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class AvatarCharacterRequirement : Requirement
    {
        private readonly string _avatar;

        // PORTED_RVA: 0x474f518
        public AvatarCharacterRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
            _avatar = descrNode.GetString("avatar", "");
        }

        // PORTED_RVA: 0x474f5cc
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            if (entity is CharacterModel characterModel)
            {
                return characterModel.AvatarDescription.Id == _avatar;
            }
            return false;
        }
    }
}
