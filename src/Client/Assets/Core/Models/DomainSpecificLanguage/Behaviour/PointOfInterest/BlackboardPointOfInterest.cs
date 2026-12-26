// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.PointOfInterest.BlackboardPointOfInterest
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.PointOfInterest
{
    public class BlackboardPointOfInterest : PointOfInterest
    {
        private readonly string _key;

        // PORTED_RVA: 0x46a6a3c
        public BlackboardPointOfInterest(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _key = descrNode.GetString("key", string.Empty);
        }

        // PORTED_RVA: 0x46a6aec
        protected override Vector3 OnGenerate(Player player, LocationModel location, CharacterModel owner, IArguments arguments = null)
        {
            return owner.Blackboard.GetValue<Vector3>(_key);
        }
    }
}
