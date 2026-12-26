// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.CharacterAvatarHasTagRequirement
using System.Collections.Generic;
using Assets.Core.Extensions;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Entity;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class CharacterAvatarHasTagRequirement : Requirement
    {
        private readonly string _tag;

        // PORTED_RVA: 0x4754038
        public CharacterAvatarHasTagRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
            _tag = descrNode.GetString("tag", "");
        }

        // PORTED_RVA: 0x47540ec
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            return ((CharacterModel)entity).AvatarDescription.Tags.Contains(tag => tag.Equals(_tag));
        }
    }
}
