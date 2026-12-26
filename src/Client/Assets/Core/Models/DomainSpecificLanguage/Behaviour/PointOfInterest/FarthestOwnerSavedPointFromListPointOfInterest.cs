// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.PointOfInterest.FarthestOwnerSavedPointFromListPointOfInterest
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.PointOfInterest
{
    public class FarthestOwnerSavedPointFromListPointOfInterest : SelectionOwnerSavedPointsPointOfInterest
    {
        // PORTED_RVA: 0x46ac014
        public FarthestOwnerSavedPointFromListPointOfInterest(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
        }

        // PORTED_RVA: 0x46ac018
        protected override Vector3 OnGenerate(Player player, LocationModel location, CharacterModel owner, IArguments arguments = null)
        {
            Vector3 ownerPos = owner.Position;
            Vector3 result = ownerPos;
            float maxSqrDist = float.MinValue;
            foreach (Vector3 point in GetFilteredPoints(owner))
            {
                float sqrDist = (point - ownerPos).sqrMagnitude;
                if (sqrDist > maxSqrDist)
                {
                    result = point;
                    maxSqrDist = sqrDist;
                }
            }
            return result;
        }
    }
}
