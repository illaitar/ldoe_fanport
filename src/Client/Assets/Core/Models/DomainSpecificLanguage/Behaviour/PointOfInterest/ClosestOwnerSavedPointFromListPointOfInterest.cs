// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.PointOfInterest.ClosestOwnerSavedPointFromListPointOfInterest
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.PointOfInterest
{
    public class ClosestOwnerSavedPointFromListPointOfInterest : SelectionOwnerSavedPointsPointOfInterest
    {
        // PORTED_RVA: 0x46a9b3c
        public ClosestOwnerSavedPointFromListPointOfInterest(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
        }

        // PORTED_RVA: 0x46a9c08
        protected override Vector3 OnGenerate(Player player, LocationModel location, CharacterModel owner, IArguments arguments = null)
        {
            Vector3 ownerPos = owner.Position;
            Vector3 result = ownerPos;
            float minSqrDist = float.MaxValue;
            foreach (Vector3 point in GetFilteredPoints(owner))
            {
                float sqrDist = (point - ownerPos).sqrMagnitude;
                if (sqrDist < minSqrDist)
                {
                    result = point;
                    minSqrDist = sqrDist;
                }
            }
            return result;
        }
    }
}
