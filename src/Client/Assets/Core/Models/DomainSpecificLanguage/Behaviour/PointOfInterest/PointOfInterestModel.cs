// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.PointOfInterest.PointOfInterestModel
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.PointOfInterest
{
    public sealed class PointOfInterestModel : WrappedPointOfInterest
    {
        // PORTED_RVA: 0x46b1148
        public string PointOfInterestId { get; }

        // PORTED_RVA: 0x46b1150
        public bool ConstraintY { get; }

        // PORTED_RVA: 0x46b1158
        public PointOfInterestModel(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            PointOfInterestId = descrNode.GetString("point_of_interest_id", string.Empty);
            ConstraintY = descrNode.GetBool("constraint_y", false);
        }

        // PORTED_RVA: 0x46b1220
        protected override Vector3 OnGenerate(Player player, LocationModel location, CharacterModel owner, IArguments arguments = null)
        {
            Vector3 pos = _point.Generate(player, location, owner, arguments);
            if (string.IsNullOrEmpty(PointOfInterestId))
            {
                return pos;
            }

            if (location.ActiveMajorMinorPointsOfInterests.TryGetValue(PointOfInterestId, out var majorMinor))
            {
                return majorMinor.AdjustPosition(ConstraintY ? new Vector3(pos.x, 0f, pos.z) : pos);
            }

            if (location.ActiveUltraMinorPointsOfInterests.TryGetValue(PointOfInterestId, out var ultraMinor))
            {
                return ultraMinor.AdjustPosition(ConstraintY ? new Vector3(pos.x, 0f, pos.z) : pos);
            }

            return pos;
        }
    }
}
