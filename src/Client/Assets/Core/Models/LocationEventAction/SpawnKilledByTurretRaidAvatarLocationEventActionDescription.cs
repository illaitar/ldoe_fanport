// PORTED_CLASS: Assets.Core.Models.LocationEventAction.SpawnKilledByTurretRaidAvatarLocationEventActionDescription
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.Builder.RaidGraph;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Randoms;
using Assets.Core.Models.Users;
using UnityEngine;

namespace Assets.Core.Models.LocationEventAction
{
    public class SpawnKilledByTurretRaidAvatarLocationEventActionDescription : SpawnRaidAvatarLocationEventActionDescription
    {
        // PORTED_RVA: 0x5ce5980
        public SpawnKilledByTurretRaidAvatarLocationEventActionDescription(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
        }

        // PORTED_RVA: 0x5ce5cec
        protected override void OnMake(IEntity player, IEntity location, IArguments arguments)
        {
            Raid raid = (Raid)arguments.GetObject("raid");
            int color = (int)arguments.GetLong("color");
            TurretBuilding turret = (TurretBuilding)arguments.GetEntity("turret");
            global::Assets.Core.Models.Characters.Characters characters = location.Get<global::Assets.Core.Models.Characters.Characters>("characters");
            LocationModel locationModel = (LocationModel)location;
            IRandomModel random = player.Get<RandomModels>("randoms")["self_raid"];
            for (int i = 0; i < _amount; i++)
            {
                GridNode freeUnderTurretNode = GetFreeUnderTurretNode(raid, color, turret, (LocationModel)location, random);
                if (freeUnderTurretNode == null)
                {
                    break;
                }
                Vector3 worldCenterPosition = freeUnderTurretNode.GetWorldCenterPosition(locationModel);
                Spawn(locationModel, characters, worldCenterPosition, player, Random.value * 360f, random, arguments);
            }
        }

        // PORTED_RVA: 0x5ce61dc
        private GridNode GetFreeUnderTurretNode(Raid raid, int color, TurretBuilding turret, LocationModel location, IRandomModel random)
        {
            List<GridNode> gridNodesByColor = raid.Graph.Grid.GetGridNodesByColor(color);
            List<GridNode> list = new List<GridNode>();
            foreach (GridNode node in gridNodesByColor)
            {
                if (raid.IsUderTurret(node.GetWorldCenterPosition(location), turret, location))
                {
                    list.Add(node);
                }
            }
            List<GridNode> list2 = new List<GridNode>();
            foreach (GridNode node in list)
            {
                if (node.HasFuniture && list2.Count < list.Count)
                {
                    list2.Add(node);
                }
            }
            foreach (GridNode node in list2)
            {
                list.Remove(node);
            }
            if (list.Count <= 0)
            {
                return null;
            }
            return list[random.FromRange(0, list.Count)];
        }
    }
}
