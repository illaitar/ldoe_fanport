// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.PointOfInterest.LocationNearestAliveAvatarPointOfInterest
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.PointOfInterest
{
    public class LocationNearestAliveAvatarPointOfInterest : PointOfInterest
    {
        private readonly HashSet<string> _avatars;
        private readonly bool _contains;
        private readonly bool _onlyForCanUse;

        // PORTED_RVA: 0x46ae414
        public LocationNearestAliveAvatarPointOfInterest(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _avatars = descrNode.GetHashSetString("avatars");
            _contains = descrNode.GetBool("contains", false);
            _onlyForCanUse = descrNode.GetBool("only_for_can_use", false);
        }

        // PORTED_RVA: 0x46ae510
        protected override Vector3 OnGenerate(Player player, LocationModel location, CharacterModel owner, IArguments arguments = null)
        {
            (float sqrDist, Vector3 position) closest = (float.MaxValue, Vector3.zero);
            foreach (CharacterModel character in location.Characters)
            {
                if (character.IsDead)
                {
                    continue;
                }

                if (_avatars.Contains(character.AvatarDescription.Id) != _contains || (_onlyForCanUse && !character.CanUse))
                {
                    continue;
                }

                float sqrDist = (player.Character.Position - character.Position).sqrMagnitude;
                if (sqrDist < closest.sqrDist)
                {
                    closest = (sqrDist, character.Position);
                }
            }
            return closest.position;
        }
    }
}
