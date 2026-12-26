// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.PointOfInterest.LineContinuationPointOfInterest
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.PointOfInterest
{
    public class LineContinuationPointOfInterest : PointOfInterest
    {
        private readonly IPointOfInterest _startPoint;
        private readonly IPointOfInterest _endPoint;
        private readonly float _continuationLength;

        // PORTED_RVA: 0x46ad0cc
        public LineContinuationPointOfInterest(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _startPoint = BuildTypedDescription<IPointOfInterest>(descrNode.GetNode("start_point"));
            _endPoint = BuildTypedDescription<IPointOfInterest>(descrNode.GetNode("end_point"));
            _continuationLength = descrNode.GetFloat("continuation_length", 0f);
        }

        // PORTED_RVA: 0x46ad1f4
        protected override Vector3 OnGenerate(Player player, LocationModel location, CharacterModel owner, IArguments arguments = null)
        {
            Vector3 start = _startPoint.Generate(player, location, owner);
            Vector3 end = _endPoint.Generate(player, location, owner);
            Vector3 direction = (end - start).normalized;
            return end + direction * _continuationLength;
        }
    }
}
