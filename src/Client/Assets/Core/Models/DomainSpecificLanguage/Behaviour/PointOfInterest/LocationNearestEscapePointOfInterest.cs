// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.PointOfInterest.LocationNearestEscapePointOfInterest
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Location;
using Assets.Core.Models.Users;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.PointOfInterest
{
    public class LocationNearestEscapePointOfInterest : PointOfInterest
    {
        // PORTED_RVA: 0x46ae994
        public LocationNearestEscapePointOfInterest(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
        }

        // PORTED_RVA: 0x46ae9f8
        protected override Vector3 OnGenerate(Player player, LocationModel location, CharacterModel owner, IArguments arguments = null)
        {
            LocationDescription description = location.Description;
            Bounds bounds = new Bounds(Vector3.zero, new Vector3(description.ChunkScale * description.ChunksCountX, 0f, description.ChunkScale * description.ChunksCountZ));
            Vector3 ownerPos = new Vector3(owner.Position.x, 0f, owner.Position.z);
            (float dist, Vector3 dir) best = (float.MaxValue, Vector3.zero);
            for (int angle = 0; angle != 360; angle += 90)
            {
                Vector3 dir = (Quaternion.Euler(Vector3.up * angle) * Vector3.right).normalized;
                bounds.IntersectRay(new Ray(ownerPos, dir.normalized), out float distance);
                if (distance < best.dist)
                {
                    best = (distance, dir);
                }
            }
            return ownerPos - best.dir * best.dist;
        }
    }
}
