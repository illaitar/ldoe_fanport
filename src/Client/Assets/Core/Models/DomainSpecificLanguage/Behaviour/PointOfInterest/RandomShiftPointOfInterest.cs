// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.PointOfInterest.RandomShiftPointOfInterest
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.Users;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.PointOfInterest
{
    public class RandomShiftPointOfInterest : WrappedPointOfInterest
    {
        private readonly IAmount _radius;

        // PORTED_RVA: 0x46b6084
        public RandomShiftPointOfInterest(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _radius = BuildTypedDescription<IAmount>(new object[] { descrNode.GetValue("radius", 0f) });
        }

        // PORTED_RVA: 0x46b61b0
        protected override Vector3 OnGenerate(Player player, LocationModel location, CharacterModel owner, IArguments arguments = null)
        {
            Vector3 origin = _point.Generate(player, location, owner, arguments);
            Vector3 dir = (Quaternion.Euler(0f, Random.Range(0f, 360f), 0f) * Vector3.forward).normalized;
            float radius = (float)_radius.Generate(owner, arguments);
            return origin + dir * Random.Range(0f, radius);
        }
    }
}
