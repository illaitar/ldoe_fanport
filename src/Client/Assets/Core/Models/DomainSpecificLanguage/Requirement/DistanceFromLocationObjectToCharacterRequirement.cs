// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.DistanceFromLocationObjectToCharacterRequirement
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Users.LocationObject;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class DistanceFromLocationObjectToCharacterRequirement : Requirement
    {
        private readonly double _distance;

        // PORTED_RVA: 0x4758d90
        public DistanceFromLocationObjectToCharacterRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
            _distance = descrNode.GetDouble("distance", 0d);
        }

        // PORTED_RVA: 0x4758e28
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            CharacterModel character = (CharacterModel)entity;
            if (arguments?.GetObject("location_object") is LocationObjectModel locationObject)
            {
                return (character.Context.Player.Character.Position - locationObject.Position).sqrMagnitude <= _distance * _distance;
            }
            return false;
        }
    }
}
