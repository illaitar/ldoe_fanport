// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.PointOfInterest.OwnerSavedPointOfInterest
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.PointOfInterest
{
    public class OwnerSavedPointOfInterest : PointOfInterest
    {
        private readonly string _key;

        // PORTED_RVA: 0x46b0288
        public OwnerSavedPointOfInterest(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _key = descrNode.GetString("key", string.Empty);
        }

        // PORTED_RVA: 0x46b0338
        protected override Vector3 OnGenerate(Player player, LocationModel location, CharacterModel owner, IArguments arguments = null)
        {
            return owner.CheckPointOfInterest(_key) ? owner.GetPointOfInterest(_key) : Vector3.zero;
        }
    }
}
