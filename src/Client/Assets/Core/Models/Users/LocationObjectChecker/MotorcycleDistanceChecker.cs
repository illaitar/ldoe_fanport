// PORTED_CLASS: Assets.Core.Models.Users.LocationObjectChecker.MotorcycleDistanceChecker
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Models.PaintPatterns.View;
using Assets.Core.Models.Property;
using Assets.Core.Models.Transport;
using Assets.Core.Models.Users.LocationObject;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.Users.LocationObjectChecker
{
    public class MotorcycleDistanceChecker : DistanceCheckerBase
    {
        // PORTED_RVA: 0x605da90
        public HashSet<Vector3> GetOnBikeDirections { get; } = new HashSet<Vector3> { Vector3.left, Vector3.right };

        // PORTED_RVA: 0x605da98
        public MotorcycleDistanceChecker(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            if (descrNode.ContainsKey("get_on_bike_directions"))
            {
                GetOnBikeDirections.Clear();
                foreach (string direction in descrNode.GetStringList("get_on_bike_directions"))
                {
                    GetOnBikeDirections.Add(GetDirection(direction));
                }
            }
        }

        // PORTED_RVA: 0x605ddb4
        private Vector3 GetDirection(string direction)
        {
            return direction.Equals("right") ? Vector3.right : Vector3.left;
        }

        // PORTED_RVA: 0x605de98
        protected override Vector3 GetSourcePosition(BattleContext context, Vector3 ownerPosition, ILocationObject currentTarget)
        {
            Vector3 result = Vector3.negativeInfinity;
            Vector3 rawPos = currentTarget.GetProperty<IPrimitiveProperty<Vector3>>("position").Value;
            Vector3 targetPos = new Vector3(rawPos.x, 0f, rawPos.z);
            Vector3 targetRot = currentTarget.GetProperty<IPrimitiveProperty<Vector3>>("rotation").Value;
            TransportModel transport = (TransportModel)currentTarget;
            PaintPatternView paintPattern = context.References.TransportViews[transport.TransportDescription.Id].PaintPatternViews[transport.PaintPattern];
            float minSqrDistance = float.PositiveInfinity;
            foreach (Vector3 direction in GetDirections(paintPattern))
            {
                Vector3 candidate = targetPos + (direction * paintPattern.GetOnBikeDistance).RotateVector(targetRot);
                float sqrDistance = (ownerPosition - candidate).sqrMagnitude;
                if (sqrDistance < minSqrDistance)
                {
                    result = candidate;
                    minSqrDistance = sqrDistance;
                }
            }
            return result;
        }

        // PORTED_RVA: 0x605e3c4
        private HashSet<Vector3> GetDirections(PaintPatternView paintPattern)
        {
            if (GetOnBikeDirections.Count == 0)
            {
                return paintPattern.GetOnBikeDirections;
            }
            HashSet<Vector3> result = new HashSet<Vector3>(GetOnBikeDirections.Where(direction => paintPattern.GetOnBikeDirections.Contains(direction)));
            if (result.Count == 0)
            {
                result = new HashSet<Vector3> { Vector3.left };
            }
            return result;
        }
    }
}
