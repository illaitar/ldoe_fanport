// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.PointOfInterest.RandomPointOnRadiusPointOfInterest
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.PointOfInterest
{
    public class RandomPointOnRadiusPointOfInterest : WrappedPointOfInterest
    {
        private readonly float _radius;

        // PORTED_RVA: 0x46b5dac
        public RandomPointOnRadiusPointOfInterest(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _radius = descrNode.GetFloat("radius", 0f);
        }

        // PORTED_RVA: 0x46b5e1c
        protected override Vector3 OnGenerate(Player player, LocationModel location, CharacterModel owner, IArguments arguments = null)
        {
            Vector3 origin = _point.Generate(player, location, owner, arguments);
            Vector3 dir = (Quaternion.Euler(0f, Random.Range(0f, 360f), 0f) * Vector3.right).normalized;
            return origin + dir * _radius;
        }
    }
}
