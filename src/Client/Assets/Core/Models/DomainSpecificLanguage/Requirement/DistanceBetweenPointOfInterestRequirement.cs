// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.DistanceBetweenPointOfInterestRequirement
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.Behaviour.PointOfInterest;
using Assets.Core.Models.Entity;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class DistanceBetweenPointOfInterestRequirement : Requirement
    {
        private readonly double _distance;
        private readonly IPointOfInterest _first;
        private readonly IPointOfInterest _second;

        // PORTED_RVA: 0x475868c
        public DistanceBetweenPointOfInterestRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
            _distance = descrNode.GetDouble("distance", 0d);
            IDictionary<string, object> firstNode = descrNode.GetNode("first");
            _first = FactoryManager.Factory.Build<IPointOfInterest>(firstNode.GetString("type", ""), firstNode);
            IDictionary<string, object> secondNode = descrNode.GetNode("second");
            _second = FactoryManager.Factory.Build<IPointOfInterest>(secondNode.GetString("type", ""), secondNode);
        }

        // PORTED_RVA: 0x4758960
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            CharacterModel character = GetCharacter(entity);
            Vector3 firstPoint = _first.Generate(entity.Context.Player, entity.Context.Location, character, arguments);
            Vector3 secondPoint = _second.Generate(entity.Context.Player, entity.Context.Location, character, arguments);
            return (secondPoint - firstPoint).sqrMagnitude <= _distance * _distance;
        }

        // PORTED_RVA: 0x4758cb8
        private CharacterModel GetCharacter(IEntity entity)
        {
            if (entity is CharacterModel characterModel)
            {
                return characterModel;
            }
            return entity.Context.Player.Character;
        }
    }
}
