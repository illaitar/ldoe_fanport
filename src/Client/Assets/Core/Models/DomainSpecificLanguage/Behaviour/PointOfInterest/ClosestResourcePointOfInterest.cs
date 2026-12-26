// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.PointOfInterest.ClosestResourcePointOfInterest
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Characters;
using Assets.Core.Models.ResourceObjects;
using Assets.Core.Models.Users;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.PointOfInterest
{
    public class ClosestResourcePointOfInterest : PointOfInterest
    {
        private readonly List<string> _resources;

        // PORTED_RVA: 0x46a9fe0
        public ClosestResourcePointOfInterest(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _resources = descrNode.GetStringList("resources");
        }

        // PORTED_RVA: 0x46aa078
        protected override Vector3 OnGenerate(Player player, LocationModel location, CharacterModel owner, IArguments arguments = null)
        {
            Vector3 result = Vector3.zero;
            float minSqrDist = float.MaxValue;
            foreach (ResourceObjectModel resource in location.ResourceObjects)
            {
                if (resource.Amount > 0 && _resources.Contains(resource.Id))
                {
                    float sqrDist = (owner.Position - resource.Position).sqrMagnitude;
                    if (sqrDist < minSqrDist)
                    {
                        Vector3 delta = resource.Position - owner.Position;
                        float dist = delta.magnitude;
                        Vector3 dir = delta.normalized;
                        result = owner.Position + dir * (dist - resource.Description.Radius);
                        minSqrDist = sqrDist;
                    }
                }
            }
            return result;
        }
    }
}
