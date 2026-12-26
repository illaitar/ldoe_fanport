// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.PointOfInterest.OffScreenNearPlayerPointOfInterest
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Characters;
using Assets.Core.Models.NPC.SupportModel;
using Assets.Core.Models.Users;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.PointOfInterest
{
    public class OffScreenNearPlayerPointOfInterest : PointOfInterest
    {
        private readonly float _distance;

        // PORTED_RVA: 0x46b0058
        public OffScreenNearPlayerPointOfInterest(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _distance = descrNode.GetFloat("distance", 30f);
        }

        // PORTED_RVA: 0x46b00ec
        protected override Vector3 OnGenerate(Player player, LocationModel location, CharacterModel owner, IArguments arguments = null)
        {
            return OffScreenNearPlayerPoint.GetPoint(location, player.Character.Position, owner.Position, _distance, owner.AvatarDescription.AreaMask);
        }
    }
}
