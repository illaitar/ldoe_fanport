// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.PointOfInterest.AroundPlayerPointOfInterest
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.PointOfInterest
{
    public class AroundPlayerPointOfInterest : PointOfInterest
    {
        private float _horizontalAngle;
        private float _distance;

        // PORTED_RVA: 0x46a67c4
        public AroundPlayerPointOfInterest(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _horizontalAngle = descrNode.GetFloat("horizontal_angle", 0f);
            _distance = descrNode.GetFloat("distance", 0f);
        }

        // PORTED_RVA: 0x46a6884
        protected override Vector3 OnGenerate(Player player, LocationModel location, CharacterModel owner, IArguments arguments = null)
        {
            Vector3 direction = Quaternion.Euler(player.Character.Rotation) * Quaternion.Euler(0f, _horizontalAngle, 0f) * Vector3.forward;
            return player.Character.Position + direction * _distance;
        }
    }
}
