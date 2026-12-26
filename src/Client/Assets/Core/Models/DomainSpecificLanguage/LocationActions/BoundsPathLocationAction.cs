// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.BoundsPathLocationAction
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Property;
using Assets.Core.Models.Users.LocationObject;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class BoundsPathLocationAction : SetPathLocationAction<SimplePathLocationActionDescription>
    {
        private readonly CharacterModel _character;

        // PORTED_RVA: 0x4526d14
        public BoundsPathLocationAction(
            SimplePathLocationActionDescription description,
            BattleContext context,
            ILocationObject owner,
            ILocationObject target)
            : base(description, context, owner, target)
        {
            _character = (CharacterModel)owner;
        }

        // PORTED_RVA: 0x4526ddc
        private Vector3 GetSourcePosition(ILocationObject currentTarget, int countPointsOnBorderForCheck = 10)
        {
            Bounds bounds = currentTarget.GetProperty<IPrimitiveProperty<Bounds>>("bounds").Value;
            Vector3 targetCenter = new Vector3(bounds.center.x, 0f, bounds.center.z);
            Vector3 dir = (new Vector3(_character.Position.x, 0f, _character.Position.z) - targetCenter).normalized;
            float angleStep = 360f / countPointsOnBorderForCheck;

            for (int i = 0; i < countPointsOnBorderForCheck; i++)
            {
                float sign = (i & 1) == 0 ? 1f : -1f;
                float angle = angleStep * ((i + 1) / 2) * sign;
                Vector3 rotatedDir = Quaternion.Euler(0f, angle, 0f) * dir;
                Ray ray = new Ray(targetCenter, rotatedDir.normalized);
                bounds.IntersectRay(ray, out float distance);
                if (float.IsInfinity(distance))
                {
                    distance = 0f;
                }

                Vector3 point = targetCenter - rotatedDir * (distance - 0.5f);
                if (_context.LocationModel.CheckPointOnNavMesh(point))
                {
                    return point;
                }
            }

            return targetCenter;
        }

        // PORTED_RVA: 0x45271e8
        protected override Vector3[] GetPath()
        {
            Vector3 ownerPos = new Vector3(_character.Position.x, 0f, _character.Position.z);
            Vector3 sourcePos = GetSourcePosition(_target);
            return _context.LocationModel.FindPath(ownerPos, sourcePos, Description.Indent)
                ?? _context.LocationModel.FindPathToNearestObstacle(ownerPos, sourcePos, Description.Indent);
        }
    }
}
