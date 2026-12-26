// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.PointOfInterest.RandomPointInSector
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.PointOfInterest
{
    public class RandomPointInSector : WrappedPointOfInterest
    {
        private float _minRadius;
        private float _maxRadius;
        private float _minAngle;
        private float _maxAngle;

        // PORTED_RVA: 0x46b5550
        public RandomPointInSector(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _minRadius = descrNode.GetFloat("min_radius", 0f);
            _maxRadius = descrNode.GetFloat("max_radius", 0f);
            _minAngle = descrNode.GetFloat("min_angle", 0f);
            _maxAngle = descrNode.GetFloat("max_angle", 0f);
        }

        // PORTED_RVA: 0x46b564c
        protected override Vector3 OnGenerate(Player player, LocationModel location, CharacterModel owner, IArguments arguments = null)
        {
            Vector3 origin = _point.Generate(player, location, owner, arguments);
            float radius = Random.Range(_minRadius, _maxRadius);
            float angle = Random.Range(_minAngle, _maxAngle);
            Quaternion rotation = owner != null
                ? Quaternion.Euler(owner.Rotation.x, angle + owner.Rotation.y, owner.Rotation.z)
                : Quaternion.Euler(0f, angle, 0f);
            return origin + radius * (rotation * Vector3.forward);
        }
    }
}
