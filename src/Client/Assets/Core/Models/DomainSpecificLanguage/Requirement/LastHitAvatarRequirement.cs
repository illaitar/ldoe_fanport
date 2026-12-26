// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.LastHitAvatarRequirement
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Entity;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class LastHitAvatarRequirement : Requirement
    {
        private readonly string _avatar;

        // PORTED_RVA: 0x4767c38
        public LastHitAvatarRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
            _avatar = descrNode.GetString("avatar", "");
        }

        // PORTED_RVA: 0x4767ce8
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            return GetLastHitAvatarId((CharacterModel)entity) == _avatar;
        }

        // PORTED_RVA: 0x4767d58
        private static string GetLastHitAvatarId(CharacterModel character)
        {
            CharacterModel lastHitCharacter = character.LastHitCharacter;
            return lastHitCharacter == null ? string.Empty : lastHitCharacter.AvatarDescription.Id;
        }
    }
}
