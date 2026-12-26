// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.AuthoredPointsSource
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.Behaviour.PointOfInterest;
using Assets.Core.Models.Users;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public sealed class AuthoredPointsSource : IMovementPointsSource
    {
        private readonly List<IPointOfInterest> _points;

        // PORTED_RVA: 0x4698840
        public AuthoredPointsSource(List<IPointOfInterest> points)
        {
            _points = points;
        }

        // PORTED_RVA: 0x4698870
        public int Count(CharacterModel owner)
        {
            return _points.Count;
        }

        // PORTED_RVA: 0x46988b8
        public Vector3 Generate(int index, Player player, LocationModel location, CharacterModel owner, IArguments arguments)
        {
            return _points[index].Generate(player, location, owner, arguments);
        }
    }
}
