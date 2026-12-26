// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.PointOfInterest.LocationFarEdgeCornerPointOfInterest
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Location;
using Assets.Core.Models.Users;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.PointOfInterest
{
    public class LocationFarEdgeCornerPointOfInterest : WrappedPointOfInterest
    {
        // PORTED_RVA: 0x46adbb8
        public LocationFarEdgeCornerPointOfInterest(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
        }

        // PORTED_RVA: 0x46adbbc
        protected override Vector3 OnGenerate(Player player, LocationModel location, CharacterModel owner, IArguments arguments = null)
        {
            Vector3 point = _point.Generate(player, location, owner, arguments);
            LocationDescription description = location.Description;
            Vector3 result = Vector3.zero;
            if (point.x != description.MinBorderX)
            {
                result.x = point.x;
                result.z = GetFarPoint(description.MinBorderZ, description.MaxBorderZ, point.z);
            }
            if (point.z != description.MinBorderZ)
            {
                result.x = GetFarPoint(description.MinBorderX, description.MaxBorderX, point.x);
                result.z = point.z;
            }
            return result;
        }

        // PORTED_RVA: 0x46add00
        private float GetFarPoint(float minBorder, float maxBorder, float current)
        {
            return current - maxBorder > current - minBorder ? maxBorder : minBorder;
        }
    }
}
