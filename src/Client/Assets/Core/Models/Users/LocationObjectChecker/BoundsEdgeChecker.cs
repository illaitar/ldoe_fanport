// PORTED_CLASS: Assets.Core.Models.Users.LocationObjectChecker.BoundsEdgeChecker
using System.Collections.Generic;
using Assets.Core.Models.Property;
using Assets.Core.Models.Users.LocationObject;
using UnityEngine;

namespace Assets.Core.Models.Users.LocationObjectChecker
{
    public class BoundsEdgeChecker : DistanceCheckerBase
    {
        // PORTED_RVA: 0x6050d60
        public BoundsEdgeChecker(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x6050d64
        protected override Vector3 GetSourcePosition(BattleContext context, Vector3 ownerPosition, ILocationObject currentTarget)
        {
            Bounds bounds = currentTarget.GetProperty<IPrimitiveProperty<Bounds>>("bounds").Value;
            Vector3 center = new Vector3(bounds.center.x, 0f, bounds.center.z);
            Vector3 direction = (ownerPosition - center).normalized;
            bounds.IntersectRay(new Ray(center, direction), out float distance);
            if (float.IsInfinity(distance))
            {
                distance = 0f;
            }
            return center - direction * (distance - 0.1f);
        }
    }
}
