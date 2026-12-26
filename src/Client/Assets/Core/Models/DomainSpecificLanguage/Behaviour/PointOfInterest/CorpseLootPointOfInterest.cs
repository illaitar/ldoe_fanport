// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.PointOfInterest.CorpseLootPointOfInterest
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Builder.RaidGraph.Wrappers.LootTarget;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Tuple;
using Assets.Core.Models.Users;
using Extensions;
using UnityEngine;
using UnityEngine.AI;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.PointOfInterest
{
    public class CorpseLootPointOfInterest : PointOfInterest
    {
        private readonly HashSet<string> _avatars;
        private readonly bool _include;
        private readonly bool _emptyInventory;

        // PORTED_RVA: 0x46aa5a4
        public CorpseLootPointOfInterest(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _avatars = descrNode.GetHashSetString("avatars");
            _include = descrNode.GetBool("include", false);
            _emptyInventory = descrNode.GetBool("empty_inventory", false);
        }

        // PORTED_RVA: 0x46aa6a0
        protected override Vector3 OnGenerate(Player player, LocationModel location, CharacterModel owner, IArguments arguments = null)
        {
            IEnumerable<CharacterModel> characters = location.Characters.Values;
            List<Vector3> offsets = new List<Vector3>
            {
                new Vector3(0f, 0f, 1f),
                new Vector3(1f, 0f, 0f),
                new Vector3(0f, 0f, -1f),
                new Vector3(-1f, 0f, 0f)
            };
            Vector3 result = Vector3.zero;
            List<CustomTuple<Vector3, IRaidTarget, float>> targets = new List<CustomTuple<Vector3, IRaidTarget, float>>();

            foreach (CharacterModel character in characters)
            {
                if (character.IsDead && CheckInventory(character) && CheckAvatar(character.AvatarDescription.Id))
                {
                    Vector3 corpsePos = character.Position;
                    foreach (Vector3 offset in offsets)
                    {
                        NavMeshPath path = new NavMeshPath();
                        Vector3 candidate = corpsePos + offset * 0.8f;
                        if (NavMesh.CalculatePath(owner.Position, candidate, owner.AvatarDescription.AreaMask, path) && path.status == NavMeshPathStatus.PathComplete)
                        {
                            CorpseLootRaidTarget raidTarget = new CorpseLootRaidTarget(player.References, character);
                            targets.Add(new CustomTuple<Vector3, IRaidTarget, float>(candidate, raidTarget, GetPathLength(path)));
                        }
                    }
                }
            }

            IRaidTarget bestTarget = null;
            float minLength = float.PositiveInfinity;
            foreach (CustomTuple<Vector3, IRaidTarget, float> entry in targets)
            {
                if (entry.Item3 < minLength)
                {
                    result = entry.Item1;
                    bestTarget = entry.Item2;
                    minLength = entry.Item3;
                }
            }

            if (bestTarget != null)
            {
                owner.AddTarget(TargetType.Loot, bestTarget);
            }
            return result;
        }

        // PORTED_RVA: 0x46ab15c
        private bool CheckInventory(CharacterModel character)
        {
            int count = character.Inventories.OccupiedCellsCount();
            return _emptyInventory ? count == 0 : count > 0;
        }

        // PORTED_RVA: 0x46ab224
        private bool CheckAvatar(string avatarId)
        {
            if (_include)
            {
                return _avatars.Contains(avatarId);
            }
            return !_avatars.Contains(avatarId);
        }

        // PORTED_RVA: 0x46ab2c0
        private float GetPathLength(NavMeshPath path)
        {
            if (path.corners.Length < 2)
            {
                return 0f;
            }

            float length = 0f;
            for (int i = 1; i < path.corners.Length; i++)
            {
                length += Vector3.Distance(path.corners[i - 1], path.corners[i]);
            }
            return length;
        }
    }
}
