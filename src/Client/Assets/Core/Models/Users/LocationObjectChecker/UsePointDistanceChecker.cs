// PORTED_CLASS: Assets.Core.Models.Users.LocationObjectChecker.UsePointDistanceChecker
using System.Collections.Generic;
using Assets.Core.Models.Property;
using Assets.Core.Models.Users.LocationObject;
using UnityEngine;

namespace Assets.Core.Models.Users.LocationObjectChecker
{
    public class UsePointDistanceChecker : DistanceCheckerBase
    {
        // PORTED_RVA: 0x606c81c
        public UsePointDistanceChecker(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x606c820
        protected override Vector3 GetSourcePosition(BattleContext context, Vector3 ownerPosition, ILocationObject currentTarget)
        {
            return currentTarget.GetProperty<IPrimitiveProperty<Vector3>>("use_point").Value;
        }
    }
}
