// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.PointOfInterest.UseTargetUsePointOfInterest
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Property;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;
using UnityEngine;
using UnityEngine.AI;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.PointOfInterest
{
    public class UseTargetUsePointOfInterest : PointOfInterest
    {
        private const float NavMeshSampleRadius = 5f;

        // PORTED_RVA: 0x46b7f10
        public UseTargetUsePointOfInterest(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
        }

        // PORTED_RVA: 0x46b7f74
        protected override Vector3 OnGenerate(Player player, LocationModel location, CharacterModel owner, IArguments arguments = null)
        {
            ILocationObject target = owner.UseTarget.Item;
            if (target == null)
            {
                return Vector3.zero;
            }

            if (!target.TryGetProperty("use_point", out IPrimitiveProperty<Vector3> prop) &&
                !target.TryGetProperty("position", out prop))
            {
                return Vector3.zero;
            }

            Vector3 point = prop.Value;
            if (NavMesh.SamplePosition(point, out NavMeshHit hit, NavMeshSampleRadius, NavMesh.AllAreas))
            {
                return hit.position;
            }

            return point;
        }
    }
}
