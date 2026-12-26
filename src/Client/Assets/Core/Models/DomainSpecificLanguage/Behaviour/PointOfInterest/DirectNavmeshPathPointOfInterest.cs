// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.PointOfInterest.DirectNavmeshPathPointOfInterest
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.PointOfInterest
{
    public class DirectNavmeshPathPointOfInterest : WrappedPointOfInterest
    {
        // PORTED_RVA: 0x46ab41c
        public DirectNavmeshPathPointOfInterest(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
        }

        // PORTED_RVA: 0x46ab420
        protected override Vector3 OnGenerate(Player player, LocationModel location, CharacterModel owner, IArguments arguments = null)
        {
            Vector3 targetPoint = _point.Generate(player, location, owner, arguments);
            Vector3[] path = location.FindPath(owner.Position, targetPoint, 0.5f, owner.AvatarDescription.AreaMask);
            if (path == null || path.Length < 2)
            {
                return IncorrectVector3;
            }
            return path[path.Length - 2];
        }
    }
}
