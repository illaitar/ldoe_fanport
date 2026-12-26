// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.PointOfInterest.RandomEscapePointOfInterest
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Location;
using Assets.Core.Models.Users;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.PointOfInterest
{
    public class RandomEscapePointOfInterest : PointOfInterest
    {
        // PORTED_RVA: 0x46a8b38
        public RandomEscapePointOfInterest(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
        }

        // PORTED_RVA: 0x46b500c
        protected override Vector3 OnGenerate(Player player, LocationModel location, CharacterModel owner, IArguments arguments = null)
        {
            Vector3 dir = (Quaternion.Euler(Vector3.up * Random.Range(0, 360)) * Vector3.right).normalized;
            LocationDescription description = location.Description;
            Bounds bounds = new Bounds(Vector3.zero, new Vector3(description.ChunkScale * description.ChunksCountX, 0f, description.ChunkScale * description.ChunksCountZ));
            Vector3 ownerPos = new Vector3(owner.Position.x, 0f, owner.Position.z);
            bounds.IntersectRay(new Ray(ownerPos, dir.normalized), out float distance);
            return ownerPos + dir * distance;
        }
    }
}
