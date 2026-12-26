// PORTED_CLASS: Assets.Core.Models.Builder.RaidGraph.Raid
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Linq;

namespace Assets.Core.Models.Builder.RaidGraph
{
    public class Raid
    {
        private readonly global::Assets.Core.Models.Users.Player _player;
        private readonly global::Client.Models.References.References _references;
        private readonly global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Builder.RaidGraph.RaidBreakPriceDescription> _breakPrices;
        private readonly global::Assets.Core.Models.Users.LocationModel _location;
        private readonly global::Assets.Core.Models.Builder.RaidGraph.RaidDescription _description;
        private readonly global::Assets.Core.Models.InventoryModels.IInventories _inventories;
        private readonly global::System.Collections.Generic.IDictionary<string, int> _lootedStacks;
        private readonly global::Assets.Core.Models.Randoms.IRandomModel _random;
        private readonly global::System.Collections.Generic.List<global::Assets.Core.Models.Builder.Building.TurretBuilding> _turretBuildings;
        private global::Assets.Core.Models.Builder.RaidGraph.RaidStat _stat;
        private global::Assets.Core.Models.Builder.RaidGraph.RaidPower _power;
        private global::Assets.Core.Models.Builder.RaidGraph.RaidGraph _graph;

        public global::Assets.Core.Models.Builder.RaidGraph.RaidPower Power
        {
            // PORTED_RVA: 0x5ed3190
            get => _power;
        }

        public global::Assets.Core.Models.Builder.RaidGraph.RaidStat Stat
        {
            // PORTED_RVA: 0x5ed3198
            get => _stat;
        }

        public global::Assets.Core.Models.Builder.RaidGraph.RaidGraph Graph
        {
            // PORTED_RVA: 0x5ed31a0
            get => _graph;
        }

        // PORTED_RVA: 0x5ec913c
        public Raid(global::Assets.Core.Models.Users.Player player, global::Assets.Core.Models.Users.LocationModel location, string descriptionId)
        {
            _player = player;
            _location = location;
            _description = _player.References.Raids[descriptionId];
            _breakPrices = _player.References.RaidBreakPrices;
            var inventoryDesc = _player.References.Inventories[_description.InventoryId];
            var initNode = new global::System.Collections.Generic.Dictionary<string, object>();
            _inventories = new global::Assets.Core.Models.InventoryModels.Inventories(null, false, initNode);
            _inventories.AddInventory(new global::Assets.Core.Models.InventoryModels.Inventory.Inventory(null, "inventory", 0, inventoryDesc, _inventories.Owned, initNode));
            _references = _player.References;
            _turretBuildings = FindTurretBuildings();
            _lootedStacks = new global::System.Collections.Generic.Dictionary<string, int>();
            _random = _player.RandomModels["self_raid"];
            _stat = new global::Assets.Core.Models.Builder.RaidGraph.RaidStat();
        }

        // PORTED_RVA: 0x5eca07c
        public global::System.Collections.Generic.HashSet<string> GetFullTollsSet()
        {
            return new global::System.Collections.Generic.HashSet<string>
            {
                "hatchet",
                "hatchet_iron",
                "c4_explosive"
            };
        }

        // PORTED_RVA: 0x5eca174
        public void BuildGraph(bool drawDebug)
        {
            _graph = new global::Assets.Core.Models.Builder.RaidGraph.RaidGraph(_player.References, _location, _random);
            _graph.Build(drawDebug);
        }

        // PORTED_RVA: 0x5eca424
        public void PlayOfflineRaids(global::Assets.Core.Models.InventoryModels.IInventories revengeInventory, int raidsAmount, global::System.Collections.Generic.HashSet<string> toolsSet)
        {
            _stat.Clear();
            _stat.AddOverAllWalls(_location);
            for (int i = 0; i < raidsAmount; i++)
            {
                PlayOfflineRaid(revengeInventory, toolsSet);
            }
            SpawnAvatars(revengeInventory);
        }

        // PORTED_RVA: 0x5ecaf80
        public void CalculateOnlineRaid(global::System.Collections.Generic.HashSet<string> toolsSet)
        {
            _stat.Clear();
            _stat.AddOverAllWalls(_location);
            _graph.SetFirstNodeAsCurrent();
            _power = new global::Assets.Core.Models.Builder.RaidGraph.RaidPower(_description.Power);
            while (_graph.MoveNext(this, toolsSet) != null)
            {
            }
        }

        // PORTED_RVA: 0x5ec6a38
        public void UseAttackPower(float power, global::System.Collections.Generic.IEnumerable<string> usedTools = null)
        {
            _power.UseAttackPower(power);
            _stat.UsedPower(power, usedTools);
        }

        // PORTED_RVA: 0x5ec69c8
        public void UseOverallPower(float power, global::System.Collections.Generic.IEnumerable<string> usedTools = null)
        {
            _power.UseOverAllPower(power);
            _stat.UsedPower(power, usedTools);
        }

        // PORTED_RVA: 0x5ecb264
        public global::System.Collections.Generic.List<global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell> GetNotEmptyInventoryCells(global::Assets.Core.Models.InventoryModels.IInventories inventories)
        {
            var result = new global::System.Collections.Generic.List<global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell>();
            foreach (var part in inventories.InventoryParts)
            {
                foreach (var cell in part.Cells)
                {
                    if (!cell.IsEmpty())
                    {
                        result.Add(cell);
                    }
                }
            }
            return result;
        }

        // PORTED_RVA: 0x5ecb6e8
        public void SaveOnlineCalculationToLocation()
        {
            var siege = new global::System.Collections.Generic.List<global::Assets.Core.Models.Builder.RaidGraph.Wrappers.LootTarget.IRaidTarget>();
            var siegeLootable = new global::System.Collections.Generic.List<global::Assets.Core.Models.Builder.RaidGraph.Wrappers.LootTarget.IRaidTarget>();
            var loot = new global::System.Collections.Generic.List<global::Assets.Core.Models.Builder.RaidGraph.Wrappers.LootTarget.IRaidTarget>();
            FillTargets(siege, loot, siegeLootable);
            _location.RaidObjects[global::Assets.Core.Models.Characters.TargetType.Siege] = siege;
        }

        // PORTED_RVA: 0x5ecb7b0
        public void FillTargets(global::System.Collections.Generic.List<global::Assets.Core.Models.Builder.RaidGraph.Wrappers.LootTarget.IRaidTarget> siege, global::System.Collections.Generic.List<global::Assets.Core.Models.Builder.RaidGraph.Wrappers.LootTarget.IRaidTarget> loot, global::System.Collections.Generic.List<global::Assets.Core.Models.Builder.RaidGraph.Wrappers.LootTarget.IRaidTarget> siegeLootable)
        {
            var builderModel = _location.BuilderModel;
            var colors = new global::System.Collections.Generic.HashSet<int> { 0 };
            foreach (var transition in _graph.History)
            {
                if (transition.HasWall)
                {
                    var wall = transition.GetWall(builderModel);
                    siege.Add(new global::Assets.Core.Models.Builder.RaidGraph.Wrappers.LootTarget.BuildingRaidTarget(_player.References, wall));
                }
                if (transition.Node1.HasFuniture && transition.GetPriceToMoveThoughFurniture(transition.Node1.FurnitureBuilding, transition.Node1, transition.Node2) > 0f)
                {
                    siege.Add(new global::Assets.Core.Models.Builder.RaidGraph.Wrappers.LootTarget.BuildingRaidTarget(_player.References, transition.Node1.FurnitureBuilding));
                }
                foreach (int color in transition.GetColors())
                {
                    colors.Add(color);
                }
            }
            var nodes = _graph.Grid.GetGridNodesByColors(colors);
            var lootableNodes = GetLootableNodes(nodes);
            foreach (var node in lootableNodes)
            {
                if (node.FurnitureBuilding.IsBroken)
                {
                    loot.Add(new global::Assets.Core.Models.Builder.RaidGraph.Wrappers.LootTarget.BuildingRaidTarget(_player.References, node.FurnitureBuilding));
                }
                else
                {
                    siegeLootable.Add(new global::Assets.Core.Models.Builder.RaidGraph.Wrappers.LootTarget.BuildingRaidTarget(_player.References, node.FurnitureBuilding));
                }
            }
            var pickup = GetPickupLootObject();
            if (pickup != null)
            {
                loot.Add(new global::Assets.Core.Models.Builder.RaidGraph.Wrappers.LootTarget.LootObjectRaidTarget(_player.References, pickup));
            }
        }

        // PORTED_RVA: 0x5ec9534
        private global::System.Collections.Generic.List<global::Assets.Core.Models.Builder.Building.TurretBuilding> FindTurretBuildings()
        {
            var result = new global::System.Collections.Generic.List<global::Assets.Core.Models.Builder.Building.TurretBuilding>();
            foreach (var furniture in _location.BuilderModel.Furnitures)
            {
                if (((global::Core.Models.Typed.ITyped)furniture.Description).Type == "turret")
                {
                    var turret = (global::Assets.Core.Models.Builder.Building.TurretBuilding)furniture;
                    var avatar = _location.Characters.GetItem(turret.AvatarIndex);
                    if (avatar != null && avatar.Stats["health"].GetAmount() > 0.0 && avatar.Stats["fuel_ts"].GetAmount() > _player.GetNowTs())
                    {
                        result.Add(turret);
                    }
                }
            }
            return result;
        }

        // PORTED_RVA: 0x5ecab80
        private void PlayOfflineRaid(global::Assets.Core.Models.InventoryModels.IInventories revengeInventory, global::System.Collections.Generic.HashSet<string> toolsSet)
        {
            _graph.SetFirstNodeAsCurrent();
            _power = new global::Assets.Core.Models.Builder.RaidGraph.RaidPower(_description.Power);
            _lootedStacks.Clear();
            _inventories.ClearCells();
            ClearInventory(revengeInventory);
            int turretRoomColor;
            global::Assets.Core.Models.Builder.RaidGraph.KillTurretResult turretResult;
            while (true)
            {
                turretRoomColor = _graph.GetCurrentColor();
                turretResult = KillAvailableTurrets(turretRoomColor);
                if (turretResult != global::Assets.Core.Models.Builder.RaidGraph.KillTurretResult.Success)
                {
                    DeleteUnderTurretTransitions();
                    _graph.SetFirstNodeAsCurrent();
                    if (turretResult == global::Assets.Core.Models.Builder.RaidGraph.KillTurretResult.TurretKilledUs)
                    {
                        break;
                    }
                }
                Loot(revengeInventory, true);
                if (_inventories.CheckIsInventoryFull() || !RaidMove(toolsSet))
                {
                    break;
                }
            }
            Loot(revengeInventory, false);
            KillAllAvailableAvatars();
            FillStolenResult(revengeInventory);
            _stat.AddToOverallLooted(_lootedStacks);
            if (turretResult == global::Assets.Core.Models.Builder.RaidGraph.KillTurretResult.TurretKilledUs)
            {
                SpawnRaiderAvatarKilledByTurret(revengeInventory, turretRoomColor);
            }
        }

        // PORTED_RVA: 0x5ecdabc
        private bool RaidMove(global::System.Collections.Generic.HashSet<string> toolsSet)
        {
            global::Assets.Core.Models.Builder.RaidGraph.GridTransition transition;
            if (CheckForFakeMovement())
            {
                transition = _graph.MoveNextFake(this, toolsSet);
                if (transition != null)
                {
                    transition.Play(this, _player, _location);
                }
                return true;
            }
            transition = _graph.MoveNext(this, toolsSet);
            if (transition != null)
            {
                transition.Play(this, _player, _location);
                return true;
            }
            transition = _graph.MoveNextFake(this, toolsSet);
            if (transition != null)
            {
                transition.Play(this, _player, _location);
            }
            return false;
        }

        // PORTED_RVA: 0x5ece854
        private bool CheckForFakeMovement()
        {
            return _random.FromRange(0.0, 1.0) <= _description.BreakFakeRandom;
        }

        // PORTED_RVA: 0x5ece65c
        private void SpawnRaiderAvatarKilledByTurret(global::Assets.Core.Models.InventoryModels.IInventories revengeInventory, int turretRoomColor)
        {
            if (revengeInventory == null)
            {
                revengeInventory = _inventories;
            }
            var args = new global::Assets.Core.Models.Arguments.Arguments();
            args.AddLong("color", turretRoomColor);
            args.AddObject("inventories", revengeInventory);
            args.AddEntity("location", _location);
            args.AddEntity("turret", _turretBuildings[0]);
            args.AddObject("raid", this);
            _description.SpawnKilledByTurretAction.Make(_player, _location, args);
        }

        // PORTED_RVA: 0x5ecd170
        private void DeleteUnderTurretTransitions()
        {
            var blockedNodes = new global::System.Collections.Generic.List<global::Assets.Core.Models.Builder.RaidGraph.GraphNode>();
            var transitionsToDelete = new global::System.Collections.Generic.List<global::Assets.Core.Models.Builder.RaidGraph.GridTransition>();
            foreach (var transition in _graph.History)
            {
                if (IsUnderTurrets(transition.GetWorldPosition(_location)))
                {
                    transitionsToDelete.Add(transition);
                }
            }
            foreach (var transition in transitionsToDelete)
            {
                _graph.RemoveTransition(transition);
                var node1 = _graph.GetNode(transition.Node1.Color);
                if (node1.IsBlockedNode)
                {
                    blockedNodes.Add(node1);
                }
                var node2 = _graph.GetNode(transition.Node2.Color);
                if (node2.IsBlockedNode)
                {
                    blockedNodes.Add(node2);
                }
            }
            foreach (var node in blockedNodes)
            {
                _graph.Nodes.Remove(node.Id);
            }
        }

        // PORTED_RVA: 0x5ecebc0
        private global::System.Collections.Generic.HashSet<global::Assets.Core.Models.Builder.RaidGraph.GridNode> DeleteUnderTurretFurniture(global::System.Collections.Generic.HashSet<global::Assets.Core.Models.Builder.RaidGraph.GridNode> nodesForLoot)
        {
            var toRemove = new global::System.Collections.Generic.List<global::Assets.Core.Models.Builder.RaidGraph.GridNode>();
            foreach (var node in nodesForLoot)
            {
                if (IsUnderTurrets(_location.GetWorldPosition(node.FurnitureBuilding)))
                {
                    toRemove.Add(node);
                }
            }
            foreach (var node in toRemove)
            {
                nodesForLoot.Remove(node);
            }
            return nodesForLoot;
        }

        // PORTED_RVA: 0x5ece9e4
        private bool IsUnderTurrets(global::UnityEngine.Vector3 position)
        {
            foreach (var turret in _turretBuildings)
            {
                if (IsTurretDangerous(turret) && IsUderTurret(position, turret, _location))
                {
                    return true;
                }
            }
            return false;
        }

        // PORTED_RVA: 0x5ecf1b8
        public bool IsUderTurret(global::UnityEngine.Vector3 position, global::Assets.Core.Models.Builder.Building.TurretBuilding turretBuilding, global::Assets.Core.Models.Users.LocationModel location)
        {
            var avatar = location.Characters.GetItem(turretBuilding.AvatarIndex);
            var node = GetGridNodeContainsAvatar(avatar);
            if (node == null)
            {
                return false;
            }
            int roomColor = node.Color;
            var description = turretBuilding.GetTypedDescription<global::Assets.Core.Models.Builder.Building.TurretBuildingDescription>();
            var turretPos = avatar.Position;
            if (global::UnityEngine.Vector3.Distance(turretPos, position) > description.AttackRadius)
            {
                return false;
            }
            if (CheckAngle(turretPos, avatar.Rotation.magnitude, position, description.AttackConeAngle * 0.5f))
            {
                return !HasWallsIntersection(turretPos, position, roomColor);
            }
            return false;
        }

        // PORTED_RVA: 0x5ecf7b8
        private bool HasWallsIntersection(global::UnityEngine.Vector3 turretPosition, global::UnityEngine.Vector3 position, int roomColor)
        {
            foreach (var node in _graph.Grid.GetGridNodesByColor(roomColor))
            {
                foreach (var wall in node.GetWalls(_graph.Grid, _location.BuilderModel))
                {
                    var line = GetWallObstacleLine(wall);
                    if (!wall.IsBroken && CheckIntersection(turretPosition, position, line[0], line[1]))
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        // PORTED_RVA: 0x5ed0168
        private bool CheckIntersection(global::UnityEngine.Vector3 turretPosition, global::UnityEngine.Vector3 position, global::UnityEngine.Vector3 point1, global::UnityEngine.Vector3 point2)
        {
            if (global::Assets.Core.Any.Math.Math3D.LineLineIntersection(out var intersection, turretPosition, position, point1, point2))
            {
                if ((turretPosition - position).normalized != (turretPosition - intersection).normalized
                    || (point1 - point2).normalized != (point1 - intersection).normalized)
                {
                    return false;
                }
                return (point1 - intersection).magnitude <= (point1 - point2).magnitude
                    && (turretPosition - intersection).magnitude <= (turretPosition - position).magnitude;
            }
            return false;
        }

        // PORTED_RVA: 0x5ecfe50
        private global::System.Collections.Generic.List<global::UnityEngine.Vector3> GetWallObstacleLine(global::Assets.Core.Models.Builder.Building.IBuilding wall)
        {
            var result = new global::System.Collections.Generic.List<global::UnityEngine.Vector3>();
            var pos = _location.GetWorldPosition(wall);
            if (IsWallLengthwise(wall))
            {
                result.Add(pos + global::UnityEngine.Vector3.left);
                result.Add(pos + global::UnityEngine.Vector3.right);
            }
            else
            {
                result.Add(pos + global::UnityEngine.Vector3.back);
                result.Add(pos + global::UnityEngine.Vector3.forward);
            }
            return result;
        }

        // PORTED_RVA: 0x5ed062c
        private bool IsWallLengthwise(global::Assets.Core.Models.Builder.Building.IBuilding wall)
        {
            return wall.X % 2 == 1;
        }

        // PORTED_RVA: 0x5ecca90
        private global::Assets.Core.Models.Builder.RaidGraph.KillTurretResult KillAvailableTurrets(int filterColor = -1)
        {
            var result = global::Assets.Core.Models.Builder.RaidGraph.KillTurretResult.Success;
            var killedTurrets = new global::System.Collections.Generic.List<global::Assets.Core.Models.Builder.Building.TurretBuilding>();
            foreach (var turret in _turretBuildings)
            {
                var avatar = _location.Characters.GetItem(turret.AvatarIndex);
                if (GetGridNodeContainsAvatar(avatar, filterColor) != null)
                {
                    if (_random.FromRange(0f, 1f) <= _description.TurretVictoryChance)
                    {
                        result = global::Assets.Core.Models.Builder.RaidGraph.KillTurretResult.TurretKilledUs;
                        break;
                    }
                    float breakPrice = _player.References.RaidBreakPrices["turret"].Amount;
                    if (_power.OverAllPower < breakPrice)
                    {
                        result = global::Assets.Core.Models.Builder.RaidGraph.KillTurretResult.TurretStronger;
                    }
                    else
                    {
                        UseOverallPower(breakPrice);
                        double health = avatar.Stats["health"].GetAmount();
                        avatar.Hit(
                            health == double.PositiveInfinity ? int.MinValue : (int)health,
                            avatar.Position,
                            global::Assets.Core.Models.ElementalDamageRules.BaseElementalAttackDescription.Instance,
                            null,
                            0);
                        killedTurrets.Add(turret);
                    }
                }
            }
            foreach (var turret in killedTurrets)
            {
                _turretBuildings.Remove(turret);
            }
            return result;
        }

        // PORTED_RVA: 0x5ed06f4
        private bool IsAnyAvailableTurretDangerous(int filterColor = -1)
        {
            foreach (var turret in _turretBuildings)
            {
                if (IsTurretDangerous(turret, filterColor))
                {
                    return true;
                }
            }
            return false;
        }

        // PORTED_RVA: 0x5ecef04
        private bool IsTurretDangerous(global::Assets.Core.Models.Builder.Building.TurretBuilding turretBuilding, int filterColor = -1)
        {
            var avatar = _location.Characters.GetItem(turretBuilding.AvatarIndex);
            var node = GetGridNodeContainsAvatar(avatar, filterColor);
            if (avatar == null || node == null)
            {
                return false;
            }
            if (avatar.Stats["health"].GetAmount() <= 0.0)
            {
                return false;
            }
            return avatar.Stats["fuel_ts"].GetAmount() > _player.GetNowTs();
        }

        // PORTED_RVA: 0x5ecf5e8
        private bool CheckAngle(global::UnityEngine.Vector3 sourcePosition, float sourceRotation, global::UnityEngine.Vector3 targetPosition, float halfAngle)
        {
            var forward = global::UnityEngine.Quaternion.Euler(0f, sourceRotation, 0f) * global::UnityEngine.Vector3.forward;
            float angle = global::UnityEngine.Vector3.Angle(targetPosition - sourcePosition, forward);
            return global::UnityEngine.Mathf.Abs(angle) <= halfAngle;
        }

        // PORTED_RVA: 0x5ed0838
        private bool HasChest(global::Assets.Core.Models.Builder.RaidGraph.GridNode node)
        {
            return node.HasFuniture && node.LootableBuilding.CanLoot;
        }

        // PORTED_RVA: 0x5ecdb5c
        private void KillAllAvailableAvatars()
        {
            var avoids = _description.AvoidsToKill;
            foreach (var character in _location.Characters)
            {
                if (!character.IsDead && !avoids.Contains(character.AvatarDescription.Id) && IsAvailableAvatar(character))
                {
                    double health = character.Stats["health"].GetAmount();
                    character.StraightHit(health == double.PositiveInfinity ? int.MinValue : (int)health);
                }
            }
        }

        // PORTED_RVA: 0x5ed06dc
        private bool IsAvailableAvatar(global::Assets.Core.Models.Characters.CharacterModel characterModel, int filterColor = -1)
        {
            return GetGridNodeContainsAvatar(characterModel, filterColor) != null;
        }

        // PORTED_RVA: 0x5ecf3dc
        private global::Assets.Core.Models.Builder.RaidGraph.GridNode GetGridNodeContainsAvatar(global::Assets.Core.Models.Characters.CharacterModel characterModel, int filterColor = -1)
        {
            var pos = characterModel.Position;
            var nodes = filterColor == -1
                ? new global::System.Collections.Generic.List<global::Assets.Core.Models.Builder.RaidGraph.GridNode>(_graph.OpennedGridNodes)
                : _graph.Grid.GetGridNodesByColor(filterColor);
            foreach (var node in nodes)
            {
                if (node.ContainsPosition(_location, pos))
                {
                    return node;
                }
            }
            return null;
        }

        // PORTED_RVA: 0x5ecae34
        private void SpawnAvatars(global::Assets.Core.Models.InventoryModels.IInventories revengeInventory)
        {
            if (revengeInventory == null)
            {
                revengeInventory = _inventories;
            }
            var args = new global::Assets.Core.Models.Arguments.Arguments();
            args.AddObject("inventories", revengeInventory);
            args.AddObject("raid_graph", _graph);
            _description.SpawnAction.Make(_player, _location, args);
        }

        // PORTED_RVA: 0x5ecd798
        private void Loot(global::Assets.Core.Models.InventoryModels.IInventories revengeInventory, bool grabOnlyTaggedItems)
        {
            var colors = new global::System.Collections.Generic.HashSet<int> { 0 };
            foreach (var transition in _graph.History)
            {
                foreach (int color in transition.GetColors())
                {
                    colors.Add(color);
                }
            }
            var nodes = _graph.Grid.GetGridNodesByColors(colors);
            var lootable = GetLootableNodes(nodes);
            var unlocked = UnlockLootableNodesForLoot(lootable);
            LootNodes(unlocked, revengeInventory, grabOnlyTaggedItems);
        }

        // PORTED_RVA: 0x5ecc520
        private global::System.Collections.Generic.List<global::Assets.Core.Models.Builder.RaidGraph.GridNode> GetLootableNodes(global::System.Collections.Generic.List<global::Assets.Core.Models.Builder.RaidGraph.GridNode> nodes)
        {
            var result = new global::System.Collections.Generic.List<global::Assets.Core.Models.Builder.RaidGraph.GridNode>();
            foreach (var node in nodes)
            {
                if (HasChest(node))
                {
                    result.Add(node);
                }
            }
            return result;
        }

        // PORTED_RVA: 0x5ed08f8
        private global::System.Collections.Generic.List<global::Assets.Core.Models.Builder.RaidGraph.GridNode> UnlockLootableNodesForLoot(global::System.Collections.Generic.List<global::Assets.Core.Models.Builder.RaidGraph.GridNode> lootableNodes)
        {
            var result = new global::System.Collections.Generic.List<global::Assets.Core.Models.Builder.RaidGraph.GridNode>();
            while (lootableNodes.Count > 0)
            {
                int index = _random.FromRange(0, lootableNodes.Count);
                var node = lootableNodes[index];
                var chest = node.FurnitureBuilding;
                float price = GetBreakFurniturePrice(chest);
                lootableNodes.RemoveAt(index);
                if (price <= _power.OverAllPower && !IsUnderTurrets(_location.GetWorldPosition(node.FurnitureBuilding)))
                {
                    var toolsDict = chest.FurnitureDescription.DestructTools.Get(_location);
                    string tool = toolsDict.Count > 0 ? toolsDict.First().Key : "hatchet";
                    UseOverallPower(price, new global::System.Collections.Generic.HashSet<string> { tool });
                    chest.DamageBuilding(_player, _location, chest.GetHealth(_location), false, "raid", string.Empty);
                    result.Add(node);
                }
                if (_power.OverAllPower <= 0f)
                {
                    break;
                }
            }
            return result;
        }

        // PORTED_RVA: 0x5ed0f98
        private float GetBreakFurniturePrice(global::Assets.Core.Models.Builder.Building.IBuilding chest)
        {
            if (chest.IsBroken)
            {
                return 0f;
            }
            return _breakPrices.TryGetValue(chest.Description.Id, out var price) ? price.Amount : float.PositiveInfinity;
        }

        // PORTED_RVA: 0x5ed1170
        private global::System.Collections.Generic.HashSet<global::Assets.Core.Models.Builder.RaidGraph.GridNode> AddNodesForLoot(global::System.Collections.Generic.HashSet<global::Assets.Core.Models.Builder.RaidGraph.GridNode> nodesForLoot, global::System.Collections.Generic.List<global::Assets.Core.Models.Builder.RaidGraph.GridNode> nodes)
        {
            foreach (var node in nodes)
            {
                nodesForLoot.Add(node);
            }
            return nodesForLoot;
        }

        // PORTED_RVA: 0x5ed0ed0
        private void LootNodes(global::System.Collections.Generic.List<global::Assets.Core.Models.Builder.RaidGraph.GridNode> chestNodes, global::Assets.Core.Models.InventoryModels.IInventories revengeInventory, bool grabOnlyTaggedItems)
        {
            var nodesForLoot = new global::System.Collections.Generic.HashSet<global::Assets.Core.Models.Builder.RaidGraph.GridNode>();
            AddNodesForLoot(nodesForLoot, chestNodes);
            if (IsAnyAvailableTurretDangerous())
            {
                DeleteUnderTurretFurniture(nodesForLoot);
            }
            var chestCells = PrepareChestCells(nodesForLoot, grabOnlyTaggedItems);
            GrabChestCells(revengeInventory, chestCells);
        }

        // PORTED_RVA: 0x5ed12c8
        private global::System.Collections.Generic.Dictionary<global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell, global::Assets.Core.Models.InventoryModels.IInventories> PrepareChestCells(global::System.Collections.Generic.HashSet<global::Assets.Core.Models.Builder.RaidGraph.GridNode> nodesForLoot, bool grabOnlyTaggedItems)
        {
            var allCells = new global::System.Collections.Generic.Dictionary<global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell, global::Assets.Core.Models.InventoryModels.IInventories>();
            AddFurnituresInventories(nodesForLoot, allCells);
            AddPickupInventory(allCells);
            var cellList = new global::System.Collections.Generic.List<global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell>(allCells.Keys);
            if (grabOnlyTaggedItems)
            {
                cellList = FilterOnlyTaggedItems(cellList);
            }
            var result = new global::System.Collections.Generic.Dictionary<global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell, global::Assets.Core.Models.InventoryModels.IInventories>();
            foreach (var cell in cellList)
            {
                result[cell] = allCells[cell];
            }
            return result;
        }

        // PORTED_RVA: 0x5ed1ddc
        private global::System.Collections.Generic.List<global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell> FilterOnlyTaggedItems(global::System.Collections.Generic.List<global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell> chestCells)
        {
            if (_description.LootTags.Count > 0)
            {
                var filtered = new global::System.Collections.Generic.List<global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell>();
                foreach (var cell in chestCells)
                {
                    if (!cell.IsEmpty() && _description.CheckAllowToLoot(cell.Stack))
                    {
                        foreach (string tag in cell.Stack.GetDescription().Tags)
                        {
                            if (_description.LootTags.Contains(tag))
                            {
                                filtered.Add(cell);
                                break;
                            }
                        }
                    }
                }
                return filtered;
            }
            return chestCells;
        }

        // PORTED_RVA: 0x5ed154c
        private void GrabChestCells(global::Assets.Core.Models.InventoryModels.IInventories revengeInventory, global::System.Collections.Generic.Dictionary<global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell, global::Assets.Core.Models.InventoryModels.IInventories> chestCells)
        {
            var notEmptySortedCells = GetNotEmptyInventoryCells(_inventories);
            notEmptySortedCells.Sort(CostSort);
            var targetCells = new global::System.Collections.Generic.List<global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell>(chestCells.Keys);
            targetCells.Sort(CostSort);
            for (int i = 0; i < chestCells.Count; i++)
            {
                var targetCell = targetCells[i];
                if (!targetCell.IsEmpty())
                {
                    if (!_inventories.CheckIsInventoryFull())
                    {
                        var stack = targetCell.Stack;
                        if (_inventories.CheckAddStack(stack))
                        {
                            if (_inventories.Add(stack).Result)
                            {
                                targetCell.Clear();
                            }
                        }
                    }
                    else if (TryToSwapCell(notEmptySortedCells, targetCell, chestCells[targetCell], revengeInventory))
                    {
                        notEmptySortedCells.Sort(CostSort);
                    }
                }
            }
        }

        // PORTED_RVA: 0x5ecdfa4
        private void FillStolenResult(global::Assets.Core.Models.InventoryModels.IInventories revengeInventory)
        {
            foreach (var part in _inventories.InventoryParts)
            {
                foreach (var cell in part.Cells)
                {
                    if (!cell.IsEmpty())
                    {
                        var stack = cell.Stack;
                        float stackCost = GetStackCost(stack);
                        int amount = stack.GetAmount();
                        if (amount > 0)
                        {
                            AddStolenStackToStat(stack, stackCost, amount);
                        }
                        AddToRevengeInventory(stack, revengeInventory);
                    }
                }
            }
        }

        // PORTED_RVA: 0x5ed2460
        private bool TryToSwapCell(global::System.Collections.Generic.List<global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell> notEmptySortedCells, global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell targetCell, global::Assets.Core.Models.InventoryModels.IInventories targetCellInventories, global::Assets.Core.Models.InventoryModels.IInventories revengeInventory)
        {
            if (notEmptySortedCells.Count <= 0)
            {
                return false;
            }
            var worstCell = notEmptySortedCells[notEmptySortedCells.Count - 1];
            float worstCost = GetStackCost(worstCell.Stack);
            float targetCost = GetStackCost(targetCell.Stack);
            if (targetCost <= worstCost || !_inventories.CheckDragItemTo(worstCell, targetCell))
            {
                return false;
            }
            var worstStack = worstCell.Stack;
            var targetStack = targetCell.Stack;
            worstCell.Clear();
            worstCell.Add(targetStack);
            targetCell.Clear();
            targetCell.Add(worstStack);
            return true;
        }

        // PORTED_RVA: 0x5ed29f0
        private void AddStolenStackToStat(global::Assets.Core.Models.InventoryModels.InventoryStack.IInventoryStack stack, float stackCost, int stolenAmount)
        {
            _lootedStacks.TryGetValue(stack.Id, out int currentAmount);
            _lootedStacks[stack.Id] = currentAmount + stolenAmount;
            _stat.AddToOverallCost(stackCost);
        }

        // PORTED_RVA: 0x5ed1a6c
        private global::System.Collections.Generic.Dictionary<global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell, global::Assets.Core.Models.InventoryModels.IInventories> AddFurnituresInventories(global::System.Collections.Generic.HashSet<global::Assets.Core.Models.Builder.RaidGraph.GridNode> nodesForLoot, global::System.Collections.Generic.Dictionary<global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell, global::Assets.Core.Models.InventoryModels.IInventories> chestCells)
        {
            var buildings = new global::System.Collections.Generic.HashSet<global::Assets.Core.Models.Builder.RaidGraph.LootableBuildingWrappers.ILootableBuilding>();
            foreach (var node in nodesForLoot)
            {
                buildings.Add(node.LootableBuilding);
            }
            foreach (var building in buildings)
            {
                WriteInventoryCells(chestCells, building.LootableInventories);
            }
            return chestCells;
        }

        // PORTED_RVA: 0x5ed1da0
        private void AddPickupInventory(global::System.Collections.Generic.Dictionary<global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell, global::Assets.Core.Models.InventoryModels.IInventories> cells)
        {
            var pickup = GetPickupLootObject();
            if (pickup != null)
            {
                WriteInventoryCells(cells, pickup.Inventories);
            }
        }

        // PORTED_RVA: 0x5ecc710
        private global::Assets.Core.Models.LootObjects.LootObjectModel GetPickupLootObject()
        {
            foreach (var lootObject in _location.LootObjects)
            {
                if (lootObject.Id == "chest_home")
                {
                    return lootObject;
                }
            }
            return null;
        }

        // PORTED_RVA: 0x5ed2d58
        private void WriteInventoryCells(global::System.Collections.Generic.Dictionary<global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell, global::Assets.Core.Models.InventoryModels.IInventories> cells, global::Assets.Core.Models.InventoryModels.IInventories inventories)
        {
            foreach (var cell in GetNotEmptyInventoryCells(inventories))
            {
                if (GetStackCost(cell.Stack) > 0f)
                {
                    cells[cell] = inventories;
                }
            }
        }

        // PORTED_RVA: 0x5ecc9e8
        private void ClearInventory(global::Assets.Core.Models.InventoryModels.IInventories revengeInventory)
        {
            revengeInventory?.ClearCells();
        }

        // PORTED_RVA: 0x5ed2c28
        private void AddToRevengeInventory(global::Assets.Core.Models.InventoryModels.InventoryStack.IInventoryStack stack, global::Assets.Core.Models.InventoryModels.IInventories revengeInventory)
        {
            if (revengeInventory != null && revengeInventory.CheckAddStack(stack))
            {
                revengeInventory.Add(stack);
            }
        }

        // PORTED_RVA: 0x5ed2f74
        private int CostSort(global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell x, global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell y)
        {
            float costX = GetStackCost(x.Stack);
            float costY = GetStackCost(y.Stack);
            if (costX < costY)
            {
                return 1;
            }
            return costY < costX ? -1 : 0;
        }

        // PORTED_RVA: 0x5ed28b4
        private float GetStackCost(global::Assets.Core.Models.InventoryModels.InventoryStack.IInventoryStack stack)
        {
            if (stack == null)
            {
                return 0f;
            }
            return stack.GetCost() * _description.GetModifier(stack.GetDescription().Id);
        }

        // PORTED_RVA: 0x5ece9b4
        private bool PlayTransition(global::Assets.Core.Models.Builder.RaidGraph.GridTransition transition)
        {
            if (transition != null)
            {
                transition.Play(this, _player, _location);
                return true;
            }
            return false;
        }
    }
}
