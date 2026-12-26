// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.PointOfInterest.LocationPointOfInterest
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.PointOfInterest
{
    public class LocationPointOfInterest : PointOfInterest
    {
        private readonly string _name;

        // PORTED_RVA: 0x46af3f8
        public LocationPointOfInterest(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _name = descrNode.GetString("name", string.Empty);
        }

        // PORTED_RVA: 0x46af4a8
        protected override Vector3 OnGenerate(Player player, LocationModel location, CharacterModel owner, IArguments arguments = null)
        {
            return location.GetPointOfInterest(_name).Item2;
        }
    }
}
