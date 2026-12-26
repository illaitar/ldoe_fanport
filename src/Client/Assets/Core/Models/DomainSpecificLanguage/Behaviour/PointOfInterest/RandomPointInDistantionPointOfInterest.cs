// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.PointOfInterest.RandomPointInDistantionPointOfInterest
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.PointOfInterest
{
    public class RandomPointInDistantionPointOfInterest : PointOfInterest
    {
        // PORTED_RVA: 0x46b548c
        public RandomPointInDistantionPointOfInterest(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
        }

        // PORTED_RVA: 0x46b54f0
        protected override Vector3 OnGenerate(Player player, LocationModel location, CharacterModel owner, IArguments arguments = null)
        {
            float x = Random.Range(location.Description.MinBorderX, location.Description.MaxBorderX);
            float z = Random.Range(location.Description.MinBorderZ, location.Description.MaxBorderZ);
            return new Vector3(x, 0f, z);
        }
    }
}
