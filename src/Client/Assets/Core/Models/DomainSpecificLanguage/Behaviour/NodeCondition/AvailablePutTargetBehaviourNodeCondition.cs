// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition.AvailablePutTargetBehaviourNodeCondition
using System.Collections.Generic;
using Assets.Core.Models.Characters;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.LootObjects;
using Assets.Core.Models.Users;
using UnityEngine;
using UnityEngine.AI;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition
{
    public class AvailablePutTargetBehaviourNodeCondition : BehaviourNodeCondition<PutToBuildingBehaviourNodeConditionDescription>
    {
        // PORTED_RVA: 0x46b96d0
        public override bool Check(Player player, LocationModel location, CharacterModel behaviourOwner)
        {
            IList<LootObjectModel> lootObjects = GetLootObjects(location.LootObjects.Values);
            List<Vector3> directions = new List<Vector3>
            {
                new Vector3(0f, 0f, 1f),
                new Vector3(1f, 0f, 0f),
                new Vector3(0f, 0f, -1f),
                new Vector3(-1f, 0f, 0f),
            };

            foreach (LootObjectModel lootObject in lootObjects)
            {
                if (CheckIsFull(lootObject.Inventories))
                {
                    continue;
                }

                foreach (Vector3 direction in directions)
                {
                    NavMeshPath path = new NavMeshPath();
                    NavMesh.CalculatePath(behaviourOwner.Position, lootObject.Position + direction, behaviourOwner.AvatarDescription.AreaMask, path);
                    if (path.status == NavMeshPathStatus.PathComplete)
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        // PORTED_RVA: 0x46b9de0
        private IList<LootObjectModel> GetLootObjects(IEnumerable<LootObjectModel> lootObjects)
        {
            List<LootObjectModel> result = new List<LootObjectModel>();
            if (_description.Amount < 1)
            {
                return new List<LootObjectModel>(lootObjects);
            }

            foreach (LootObjectModel lootObject in lootObjects)
            {
                if (_description.Contains(lootObject.Id))
                {
                    result.Add(lootObject);
                }
            }

            return result;
        }

        // PORTED_RVA: 0x46ba1c4
        private bool CheckIsFull(IInventories inventories)
        {
            return inventories.OccupiedCellsCount() == inventories.CellsCount();
        }

        // PORTED_RVA: 0x46ba370
        public override void Update(double dt, Player player, LocationModel location, CharacterModel behaviourOwner)
        {
        }

        // PORTED_RVA: 0x46ba374
        public AvailablePutTargetBehaviourNodeCondition()
        {
        }
    }
}
