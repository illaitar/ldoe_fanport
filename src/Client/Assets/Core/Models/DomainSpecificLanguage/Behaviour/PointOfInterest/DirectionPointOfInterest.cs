// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.PointOfInterest.DirectionPointOfInterest
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.PointOfInterest
{
    public class DirectionPointOfInterest : PointOfInterest
    {
        private readonly float _length;

        // PORTED_RVA: 0x46ab5ac
        public DirectionPointOfInterest(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _length = descrNode.GetFloat("length", 0f);
        }

        // PORTED_RVA: 0x46ab640
        protected override Vector3 OnGenerate(Player player, LocationModel location, CharacterModel owner, IArguments arguments = null)
        {
            Vector3 dir = Quaternion.Euler(owner.Rotation) * Vector3.forward;
            return owner.Position + dir * _length;
        }
    }
}
