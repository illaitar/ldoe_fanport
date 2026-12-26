// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.PointOfInterest.LocationAliveAvatarPointOfInterest
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.PointOfInterest
{
    public class LocationAliveAvatarPointOfInterest : PointOfInterest
    {
        private readonly string _avatarId;

        // PORTED_RVA: 0x46ad434
        public LocationAliveAvatarPointOfInterest(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _avatarId = descrNode.GetString("avatar_id", string.Empty);
        }

        // PORTED_RVA: 0x46ad4e4
        protected override Vector3 OnGenerate(Player player, LocationModel location, CharacterModel owner, IArguments arguments = null)
        {
            foreach (CharacterModel character in location.Characters)
            {
                if (!character.IsDead && character.AvatarDescription.Id == _avatarId)
                {
                    return character.Position;
                }
            }
            return Vector3.zero;
        }
    }
}
