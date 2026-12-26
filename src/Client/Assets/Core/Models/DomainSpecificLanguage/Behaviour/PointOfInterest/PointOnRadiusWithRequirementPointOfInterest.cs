// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.PointOfInterest.PointOnRadiusWithRequirementPointOfInterest
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Assets.Core.Models.Users;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.PointOfInterest
{
    public class PointOnRadiusWithRequirementPointOfInterest : WrappedPointOfInterest
    {
        private readonly float _radius;
        private readonly int _pointsCount;
        private readonly IRequirement _requirement;
        private readonly string _pointArgument;

        // PORTED_RVA: 0x46b176c
        public PointOnRadiusWithRequirementPointOfInterest(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _radius = descrNode.GetFloat("radius", 0f);
            _pointsCount = descrNode.GetInt("points_count", 0);
            _requirement = BuildTypedDescription<IRequirement>(descrNode.GetNode("requirement"));
            _pointArgument = descrNode.GetString("point_argument", "target_point");
        }

        // PORTED_RVA: 0x46b18b0
        protected override Vector3 OnGenerate(Player player, LocationModel location, CharacterModel owner, IArguments arguments = null)
        {
            if (_pointsCount < 1)
            {
                return Vector3.positiveInfinity;
            }

            Vector3 origin = _point.Generate(player, location, owner, arguments);
            float startAngle = Random.Range(0f, 360f);
            global::Assets.Core.Models.Arguments.Arguments args = global::Assets.Core.Models.Arguments.Arguments.GetFromPoolAndPrepare(arguments);
            for (int i = 0; i < _pointsCount; i++)
            {
                Vector3 dir = (Quaternion.Euler(0f, startAngle + 360f / _pointsCount * i, 0f) * Vector3.right).normalized;
                Vector3 candidate = origin + dir * _radius;
                args.Set(_pointArgument, new List<float> { candidate.x, candidate.y, candidate.z });
                if (_requirement.Check(owner, args))
                {
                    args.Release();
                    return candidate;
                }
            }

            args.Release();
            return Vector3.positiveInfinity;
        }
    }
}
