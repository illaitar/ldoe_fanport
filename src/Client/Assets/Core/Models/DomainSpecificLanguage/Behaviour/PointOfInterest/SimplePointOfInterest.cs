// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.PointOfInterest.SimplePointOfInterest
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.PointOfInterest
{
    public class SimplePointOfInterest : PointOfInterest
    {
        private readonly Vector3 _point;

        // PORTED_RVA: 0x46b0e60
        public SimplePointOfInterest(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            List<float> point = descrNode.GetFloatList("point");
            _point = new Vector3(point[0], point[1], point[2]);
        }

        // PORTED_RVA: 0x46b6fd4
        protected override Vector3 OnGenerate(Player player, LocationModel location, CharacterModel owner, IArguments arguments = null)
        {
            return _point;
        }
    }
}
