// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.DistanceToPlayerRequirement
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Entity;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class DistanceToPlayerRequirement : Requirement
    {
        private readonly double _distance;

        // PORTED_RVA: 0x475900c
        public DistanceToPlayerRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
            _distance = descrNode.GetDouble("distance", 0d);
        }

        // PORTED_RVA: 0x47590a4
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            CharacterModel character = (CharacterModel)entity;
            return (character.Context.Player.Character.Position - character.Position).sqrMagnitude <= _distance * _distance;
        }
    }
}
