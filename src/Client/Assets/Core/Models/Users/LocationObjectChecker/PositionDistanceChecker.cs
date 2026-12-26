// PORTED_CLASS: Assets.Core.Models.Users.LocationObjectChecker.PositionDistanceChecker
using System.Collections.Generic;
using Assets.Core.Models.Property;
using Assets.Core.Models.Users.LocationObject;
using UnityEngine;

namespace Assets.Core.Models.Users.LocationObjectChecker
{
    public class PositionDistanceChecker : DistanceCheckerBase
    {
        // PORTED_RVA: 0x606398c
        public PositionDistanceChecker(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x6063990
        protected override Vector3 GetSourcePosition(BattleContext context, Vector3 ownerPosition, ILocationObject currentTarget)
        {
            return currentTarget.GetProperty<IPrimitiveProperty<Vector3>>("position").Value;
        }
    }
}
