// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.BoundsFollowLocationAction
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Users.LocationObject;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class BoundsFollowLocationAction : FollowAbstractLocationAction
    {
        private readonly BoundsFollowLocationActionDescription _description;

        // PORTED_RVA: 0x45269b0
        public BoundsFollowLocationAction(
            BoundsFollowLocationActionDescription description,
            BattleContext context,
            ILocationObject owner,
            ILocationObject target)
            : base(description, context, owner, target)
        {
            _description = description;
        }

        // PORTED_RVA: 0x45269e0
        protected override Vector3[] FindPath(Vector3 source, Vector3 target)
        {
            Vector3 closestPoint = FindClosestPoint(source, target);
            return base.FindPath(source, closestPoint);
        }

        // PORTED_RVA: 0x4526a34
        private Vector3 FindClosestPoint(Vector3 source, Vector3 target, int countPointsOnBorderForCheck = 10)
        {
            Vector3 targetPos = new Vector3(target.x, 0f, target.z);
            Bounds bounds = new Bounds(targetPos, _description.Size);
            Vector3 dir = (new Vector3(source.x, 0f, source.z) - targetPos).normalized;
            float angleStep = 360f / countPointsOnBorderForCheck;

            for (int i = 0; i < countPointsOnBorderForCheck; i++)
            {
                float sign = (i & 1) == 0 ? 1f : -1f;
                float angle = angleStep * ((i + 1) / 2) * sign;
                Vector3 rotatedDir = Quaternion.Euler(0f, angle, 0f) * dir;
                Ray ray = new Ray(targetPos, rotatedDir.normalized);
                bounds.IntersectRay(ray, out float distance);
                if (float.IsInfinity(distance))
                {
                    distance = 0f;
                }

                Vector3 point = targetPos - rotatedDir * (distance - 0.5f);
                if (_context.LocationModel.CheckPointOnNavMesh(point))
                {
                    return point;
                }
            }

            return bounds.center;
        }
    }
}
