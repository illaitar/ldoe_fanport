// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.BlackboardRoutePointsSource
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public sealed class BlackboardRoutePointsSource : IMovementPointsSource
    {
        private readonly string _key;

        // PORTED_RVA: 0x46989b4
        public BlackboardRoutePointsSource(string key)
        {
            _key = key;
        }

        // PORTED_RVA: 0x46989e4
        public int Count(CharacterModel owner)
        {
            if (TryGetRoute(owner, out IReadOnlyList<Vector3> route))
            {
                return route.Count;
            }
            return 0;
        }

        // PORTED_RVA: 0x4698b3c
        public Vector3 Generate(int index, Player player, LocationModel location, CharacterModel owner, IArguments arguments)
        {
            if (TryGetRoute(owner, out IReadOnlyList<Vector3> route) && route.Count != 0)
            {
                int clamped = Mathf.Clamp(index, 0, route.Count - 1);
                return route[clamped];
            }
            return owner.Position;
        }

        // PORTED_RVA: 0x4698ab4
        private bool TryGetRoute(CharacterModel owner, out IReadOnlyList<Vector3> route)
        {
            return owner.Blackboard.TryGetValue(_key, out route) && route != null;
        }
    }
}
