// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.RadiusDetectAvatarIdRequirement
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Users;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class RadiusDetectAvatarIdRequirement : Requirement
    {
        private readonly string _avatar;
        private readonly float _distance;

        // PORTED_RVA: 0x4773a1c
        public RadiusDetectAvatarIdRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
            _avatar = descrNode.GetString("avatar", "");
            float distance = descrNode.GetFloat("distance", 0f);
            _distance = distance * distance;
        }

        // PORTED_RVA: 0x4773b00
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            CharacterModel playerCharacter = ((Player)entity).Character;
            IEntity location = arguments.GetEntity("location");
            foreach (CharacterModel character in location.Get<Characters.Characters>("characters"))
            {
                if (character.AvatarDescription.Id == _avatar && (character.Position - playerCharacter.Position).sqrMagnitude <= _distance)
                {
                    return true;
                }
            }
            return false;
        }
    }
}
