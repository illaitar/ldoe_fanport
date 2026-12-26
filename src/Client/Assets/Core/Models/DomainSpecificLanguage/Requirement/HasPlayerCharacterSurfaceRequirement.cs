// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.HasPlayerCharacterSurfaceRequirement
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Entity;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public sealed class HasPlayerCharacterSurfaceRequirement : Requirement
    {
        // PORTED_RVA: 0x4762ac4
        public HashSet<string> SurfaceIds { get; }

        // PORTED_RVA: 0x4762acc
        public HasPlayerCharacterSurfaceRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
            SurfaceIds = descrNode.GetHashSetString("surface_ids");
        }

        // PORTED_RVA: 0x4762b68
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            if (entity is CharacterModel character && character.SurfaceModifiersApplicator?.SurfaceDescription != null)
            {
                return SurfaceIds.Contains(character.SurfaceModifiersApplicator.SurfaceDescription.Id);
            }
            return false;
        }
    }
}
