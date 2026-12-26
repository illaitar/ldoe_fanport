// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.PointOfInterest.RandomDistanceResourcePointOfInterest
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Characters;
using Assets.Core.Models.ResourceObjects;
using Assets.Core.Models.Users;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.PointOfInterest
{
    public class RandomDistanceResourcePointOfInterest : PointOfInterest
    {
        private readonly List<string> _resources;
        private readonly double _minDistance;

        // PORTED_RVA: 0x46b492c
        public RandomDistanceResourcePointOfInterest(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _resources = descrNode.GetStringList("resources");
            _minDistance = descrNode.GetDouble("min_distance", 0.0);
        }

        // PORTED_RVA: 0x46b49f4
        protected override Vector3 OnGenerate(Player player, LocationModel location, CharacterModel owner, IArguments arguments = null)
        {
            List<Vector3> candidates = new List<Vector3>();
            foreach (ResourceObjectModel resource in location.ResourceObjects)
            {
                if (resource.Amount > 0 && _resources.Contains(resource.Id))
                {
                    if (Vector3.Distance(owner.Position, resource.Position) >= _minDistance)
                    {
                        Vector3 delta = resource.Position - owner.Position;
                        float dist = delta.magnitude;
                        Vector3 dir = delta.normalized;
                        candidates.Add(owner.Position + dir * (dist - resource.Description.Radius));
                    }
                }
            }

            if (candidates.Count <= 0)
            {
                return owner.Position;
            }
            return candidates[Random.Range(0, candidates.Count)];
        }
    }
}
