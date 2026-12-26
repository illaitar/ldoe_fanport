// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.PointOfInterest.TargetPointOfInterest
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.PointOfInterest
{
    public class TargetPointOfInterest : PointOfInterest
    {
        // PORTED_RVA: 0x46b70ac
        public TargetPointOfInterest(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
        }

        // PORTED_RVA: 0x46b7110
        protected override Vector3 OnGenerate(Player player, LocationModel location, CharacterModel owner, IArguments arguments = null)
        {
            CharacterModel target;
            if (owner.TargetPlayer)
            {
                target = player.Character;
            }
            else if (!string.IsNullOrEmpty(owner.TargetIndex))
            {
                target = location.Characters.GetItem(owner.TargetIndex);
            }
            else
            {
                target = owner;
            }

            return target.Position;
        }
    }
}
