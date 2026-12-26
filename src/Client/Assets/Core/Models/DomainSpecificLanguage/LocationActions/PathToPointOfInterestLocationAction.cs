// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.PathToPointOfInterestLocationAction
using System;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Users.LocationObject;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class PathToPointOfInterestLocationAction : SetPathLocationAction<PathToPointOfInterestLocationActionDescription>
    {
        // PORTED_RVA: 0x4583fbc
        public PathToPointOfInterestLocationAction(PathToPointOfInterestLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target)
            : base(description, context, owner, target)
        {
        }

        // PORTED_RVA: 0x45844e8
        protected override Vector3[] GetPath()
        {
            CharacterModel character = (CharacterModel)_owner;
            if (!character.CheckPointOfInterest(Description.Point))
            {
                return Array.Empty<Vector3>();
            }

            Vector3 targetPosition = character.GetPointOfInterest(Description.Point);
            return _context.LocationModel.FindPath(character.Position, targetPosition);
        }
    }
}
