// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.PointOfInterest.RandomOwnerSavedPointFromListPointOfInterest
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.PointOfInterest
{
    public class RandomOwnerSavedPointFromListPointOfInterest : SelectionOwnerSavedPointsPointOfInterest
    {
        private readonly List<Vector3> _cache;

        // PORTED_RVA: 0x46b5330
        public RandomOwnerSavedPointFromListPointOfInterest(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _cache = new List<Vector3>();
        }

        // PORTED_RVA: 0x46b53bc
        protected override Vector3 OnGenerate(Player player, LocationModel location, CharacterModel owner, IArguments arguments = null)
        {
            _cache.Clear();
            _cache.AddRange(GetFilteredPoints(owner));
            return _cache[Random.Range(0, _cache.Count)];
        }
    }
}
