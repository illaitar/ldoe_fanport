// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.PointOfInterest.PutToBuildingPointOfInterest
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Builder.RaidGraph.Wrappers.LootTarget;
using Assets.Core.Models.Characters;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.LootObjects;
using Assets.Core.Models.Tuple;
using Assets.Core.Models.Users;
using Extensions;
using UnityEngine;
using UnityEngine.AI;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.PointOfInterest
{
    public class PutToBuildingPointOfInterest : PointOfInterest
    {
        private readonly HashSet<string> _lootObjects;

        // PORTED_RVA: 0x46b30cc
        public PutToBuildingPointOfInterest(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _lootObjects = new HashSet<string>(descrNode.GetStringList("loot_objects"));
        }

        // PORTED_RVA: 0x46b31ac
        protected override Vector3 OnGenerate(Player player, LocationModel location, CharacterModel owner, IArguments arguments = null)
        {
            IList<LootObjectModel> lootObjects = GetLootObjects(location.LootObjects.Values);
            List<Vector3> offsets = new List<Vector3>
            {
                new Vector3(0f, 0f, 1f),
                new Vector3(1f, 0f, 0f),
                new Vector3(0f, 0f, -1f),
                new Vector3(-1f, 0f, 0f)
            };
            Vector3 result = Vector3.zero;
            List<CustomTuple<Vector3, LootObjectModel, float>> candidates = new List<CustomTuple<Vector3, LootObjectModel, float>>();

            foreach (LootObjectModel lootObject in lootObjects)
            {
                Vector3 pos = lootObject.Position;
                if (!CheckIsFull(lootObject.Inventories))
                {
                    foreach (Vector3 offset in offsets)
                    {
                        NavMeshPath path = new NavMeshPath();
                        Vector3 candidate = pos + offset;
                        if (NavMesh.CalculatePath(owner.Position, candidate, owner.AvatarDescription.AreaMask, path) && path.status == NavMeshPathStatus.PathComplete)
                        {
                            candidates.Add(new CustomTuple<Vector3, LootObjectModel, float>(candidate, lootObject, GetPathLength(path)));
                        }
                    }
                }
            }

            LootObjectModel bestTarget = null;
            float minLength = float.PositiveInfinity;
            foreach (CustomTuple<Vector3, LootObjectModel, float> entry in candidates)
            {
                if (entry.Item3 < minLength)
                {
                    result = entry.Item1;
                    bestTarget = entry.Item2;
                    minLength = entry.Item3;
                }
            }

            owner.AddTarget(TargetType.Put, new LootObjectRaidTarget(player.References, bestTarget));
            return result;
        }

        // PORTED_RVA: 0x46b3fc8
        private bool CheckIsFull(IInventories inventories)
        {
            return inventories.OccupiedCellsCount() == inventories.CellsCount();
        }

        // PORTED_RVA: 0x46b3bc0
        private IList<LootObjectModel> GetLootObjects(IEnumerable<LootObjectModel> lootObjects)
        {
            List<LootObjectModel> result = new List<LootObjectModel>();
            if (_lootObjects.Count < 1)
            {
                return new List<LootObjectModel>(lootObjects);
            }

            foreach (LootObjectModel lootObject in lootObjects)
            {
                if (_lootObjects.Contains(lootObject.Id))
                {
                    result.Add(lootObject);
                }
            }
            return result;
        }

        // PORTED_RVA: 0x46b40d4
        public static float GetPathLength(NavMeshPath path)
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
