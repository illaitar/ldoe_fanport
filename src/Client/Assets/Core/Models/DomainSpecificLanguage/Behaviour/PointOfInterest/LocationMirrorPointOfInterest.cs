// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.PointOfInterest.LocationMirrorPointOfInterest
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Location;
using Assets.Core.Models.Users;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.PointOfInterest
{
    public class LocationMirrorPointOfInterest : WrappedPointOfInterest
    {
        // PORTED_RVA: 0x46ae30c
        public LocationMirrorPointOfInterest(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
        }

        // PORTED_RVA: 0x46ae310
        protected override Vector3 OnGenerate(Player player, LocationModel location, CharacterModel owner, IArguments arguments = null)
        {
            Vector3 point = _point.Generate(player, location, owner, arguments);
            LocationDescription description = location.Description;
            return new Vector3(
                description.MinBorderX + description.MinBorderX + description.XRange - point.x,
                point.y,
                description.MinBorderZ + description.MinBorderZ + description.ZRange - point.z);
        }
    }
}
