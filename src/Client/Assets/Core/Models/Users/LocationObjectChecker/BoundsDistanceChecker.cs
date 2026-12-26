// PORTED_CLASS: Assets.Core.Models.Users.LocationObjectChecker.BoundsDistanceChecker
using System.Collections.Generic;
using Assets.Core.Models.Property;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.Reasoner;
using UnityEngine;

namespace Assets.Core.Models.Users.LocationObjectChecker
{
    public class BoundsDistanceChecker : DistanceCheckerBase
    {
        // PORTED_RVA: 0x6050560
        public BoundsDistanceChecker(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x60505e0
        protected override bool OnCheck(BattleContext context, ILocationObject owner, ILocationObject target, IReasoner reasoner)
        {
            return CheckDistance(context, owner, target) || CheckInsideBounds(context, owner, target);
        }

        // PORTED_RVA: 0x605063c
        private bool CheckInsideBounds(BattleContext context, ILocationObject owner, ILocationObject target)
        {
            Bounds bounds = target.GetProperty<IPrimitiveProperty<Bounds>>("bounds").Value;
            Vector3 ownerPos = owner.GetProperty<IPrimitiveProperty<Vector3>>("position").Value;
            Vector3 sourcePos = GetSourcePosition(context, ownerPos, target);
            if ((ownerPos - bounds.center).sqrMagnitude <= (sourcePos - bounds.center).sqrMagnitude)
            {
                return true;
            }
            return target.GetProperty<IPrimitiveProperty<Bounds>>("bounds").Value.Contains(ownerPos);
        }

        // PORTED_RVA: 0x6050a70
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
