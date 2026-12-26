// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.GridBreachMoveToPointOfInterestTreeNode
using System;
using Assets.Core.Extensions;
using Assets.Core.Factory;
using Assets.Core.Game.Battle.Builder;
using Assets.Core.Manager;
using Assets.Core.Models.Builder;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.Builder.Grid;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Location;
using Assets.Core.Models.Property;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;
using Core.Models.Builder.Grid.Cell;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class GridBreachMoveToPointOfInterestTreeNode : MoveToPointOfInterestTreeNodeBase<GridBreachMoveToPointOfInterestTreeNodeDescription>
    {
        private const float GridSampleStep = 0.25f;
        private IFurnitureBuilding _avoidingFurniture;
        private IFurnitureBuilding _siegeTarget;
        private ILocationAction _siegeAction;
        private Vector3? _lastCheckedPosition;

        // PORTED_RVA: 0x468eee8
        protected override void OnInit()
        {
            base.OnInit();
            _avoidingFurniture = null;
            _siegeTarget = null;
            _siegeAction = null;
            _lastCheckedPosition = null;
        }

        // PORTED_RVA: 0x468ef68
        public override EBehaviourTreeNodeResult Run(Player player, LocationModel location, CharacterModel behaviourOwner, BattleContext context)
        {
            if (!behaviourOwner.CheckPointOfInterest(_description.Key))
            {
                AnalyticsManager.TrackClientError("error_id_53_reason_owner_" + behaviourOwner.Id + "_point_" + _description.Key, string.Empty);
            }

            Vector3 ownerPos = behaviourOwner.Position;
            Vector3 currentPos = new Vector3(ownerPos.x, 0f, ownerPos.z);
            Vector3 poiPos = behaviourOwner.GetPointOfInterest(_description.Key);
            Vector3 targetPos = new Vector3(poiPos.x, 0f, poiPos.z);

            double sqrDist = (currentPos.x - targetPos.x) * (currentPos.x - targetPos.x) + (currentPos.z - targetPos.z) * (currentPos.z - targetPos.z);
            if (CheckComplete(sqrDist))
            {
                return EBehaviourTreeNodeResult.SUCCESS;
            }

            if (behaviourOwner.CurrentTargetBuilding != null)
            {
                return EBehaviourTreeNodeResult.RUNNING;
            }

            if (_siegeTarget != null)
            {
                return ContinueSiege(player, location, behaviourOwner, context);
            }

            bool detected = TryDetectFurnitureSinceLastCheck(location, currentPos, out IFurnitureBuilding detectedFurniture);
            _lastCheckedPosition = currentPos;

            if (detected && detectedFurniture != null && CanDamageFurniture(location, detectedFurniture))
            {
                Vector3 furniturePos = GetFurnitureWorldPosition(location, detectedFurniture);
                float approach = _description.AttackApproachDistance;
                if ((furniturePos.x - currentPos.x) * (furniturePos.x - currentPos.x) + (furniturePos.z - currentPos.z) * (furniturePos.z - currentPos.z) > approach * approach)
                {
                    if (_avoidingFurniture == detectedFurniture && _moveAction != null && _moveAction.CurrentStatus != LocationActionStatus.Complete)
                    {
                        return EBehaviourTreeNodeResult.RUNNING;
                    }

                    CancelMoveActionIfRunning(behaviourOwner);
                    _avoidingFurniture = detectedFurniture;
                    Vector3[] approachPath = new Vector3[] { currentPos, new Vector3(furniturePos.x, 0f, furniturePos.z) };
                    StartMoveAction(player, location, behaviourOwner, context, approachPath);
                    return EBehaviourTreeNodeResult.RUNNING;
                }

                CancelMoveActionIfRunning(behaviourOwner);
                _avoidingFurniture = null;
                _siegeTarget = detectedFurniture;
                _siegeAction = null;
                return ContinueSiege(player, location, behaviourOwner, context);
            }

            bool needRepath = detected && _avoidingFurniture != detectedFurniture;
            if (_moveAction == null)
            {
                if (!behaviourOwner.States["default"].Activated)
                {
                    return EBehaviourTreeNodeResult.FAIL;
                }
            }
            else
            {
                if (_moveAction.CurrentStatus == LocationActionStatus.Complete)
                {
                    needRepath = true;
                }

                if (!needRepath)
                {
                    return EBehaviourTreeNodeResult.RUNNING;
                }
            }

            CancelMoveActionIfRunning(behaviourOwner);

            Vector3[] path;
            if (detected)
            {
                path = ComputeDetourAround(location, behaviourOwner, currentPos, targetPos, detectedFurniture);
                _avoidingFurniture = detectedFurniture;
            }
            else if (TryPreCheckStraightPath(location, currentPos, targetPos, out IFurnitureBuilding straightFurniture, out Vector3 stopPoint))
            {
                if (straightFurniture != null && CanDamageFurniture(location, straightFurniture))
                {
                    float approach = _description.AttackApproachDistance;
                    if ((stopPoint - currentPos).sqrMagnitude <= approach * approach)
                    {
                        _siegeTarget = straightFurniture;
                        _siegeAction = null;
                        return ContinueSiege(player, location, behaviourOwner, context);
                    }

                    path = GridBreachOutsideGridStep.AvoidObstaclesAlongPath(
                        location.BuilderModel.FoundationGrid,
                        location.BuilderModel,
                        location.Description,
                        new Vector3[] { currentPos, stopPoint },
                        behaviourOwner.AvatarDescription.AreaMask,
                        _description.MaxCrossingDistance,
                        _description.MaxDetourLength,
                        true,
                        out _);
                }
                else
                {
                    path = ComputeDetourAround(location, behaviourOwner, currentPos, targetPos, straightFurniture);
                }

                _avoidingFurniture = straightFurniture;
            }
            else
            {
                path = GridBreachOutsideGridStep.AvoidObstaclesAlongPath(
                    location.BuilderModel.FoundationGrid,
                    location.BuilderModel,
                    location.Description,
                    new Vector3[] { currentPos, targetPos },
                    behaviourOwner.AvatarDescription.AreaMask,
                    _description.MaxCrossingDistance,
                    _description.MaxDetourLength,
                    true,
                    out _);
                _avoidingFurniture = null;
            }

            if (path == null || path.Length == 0)
            {
                return EBehaviourTreeNodeResult.FAIL;
            }

            StartMoveAction(player, location, behaviourOwner, context, path);
            return EBehaviourTreeNodeResult.RUNNING;
        }

        // PORTED_RVA: 0x468ff58
        private static Vector3 GetFurnitureWorldPosition(LocationModel location, IFurnitureBuilding furniture)
        {
            return location.Description.GridPointToReal(furniture.X, furniture.Y);
        }

        // PORTED_RVA: 0x469017c
        private void StartMoveAction(Player player, LocationModel location, CharacterModel behaviourOwner, BattleContext context, Vector3[] path)
        {
            behaviourOwner.GetProperty<IPrimitiveProperty<Vector3[]>>("path").Value = path;
            MovePathLocationActionDescription descr = player.References.LocationActions.Get<MovePathLocationActionDescription>("move_path");
            _moveAction = new GridBreachMovePathLocationAction(descr, context, behaviourOwner, null, _description.SpeedModifier, _description.AdjustSpeed, _description.StrictMoveConfirm);
            location.Actions.AddAction(_moveAction);
        }

        // PORTED_RVA: 0x468faa4
        private bool TryDetectFurnitureSinceLastCheck(LocationModel location, Vector3 currentPosition, out IFurnitureBuilding furniture)
        {
            Vector3 from = _lastCheckedPosition ?? currentPosition;
            IBuilderModel builderModel = location.BuilderModel;
            LocationDescription locationDescription = location.Description;
            float dx = currentPosition.x - from.x;
            float dz = currentPosition.z - from.z;
            float dist = Mathf.Sqrt(dx * dx + dz * dz);
            if (dist < GridSampleStep)
            {
                BuilderCellCoords cell = locationDescription.RealPointToGrid(currentPosition);
                return TryGetObstacle(builderModel, cell.X, cell.Z, out furniture);
            }

            int steps = Mathf.FloorToInt(dist / GridSampleStep);
            BuilderCellCoords lastCell = new BuilderCellCoords(int.MinValue, int.MinValue);
            for (int i = 1; i <= steps; i++)
            {
                Vector3 sample;
                if (i == steps)
                {
                    sample = currentPosition;
                }
                else
                {
                    float t = i * GridSampleStep;
                    sample = new Vector3(from.x + dx / dist * t, from.y, from.z + dz / dist * t);
                }

                BuilderCellCoords cell = locationDescription.RealPointToGrid(sample);
                if (cell.X != lastCell.X || cell.Z != lastCell.Z)
                {
                    lastCell = cell;
                    if (TryGetObstacle(builderModel, cell.X, cell.Z, out furniture))
                    {
                        return true;
                    }
                }
            }

            furniture = null;
            return false;
        }

        // PORTED_RVA: 0x4690994
        private bool TryPreCheckStraightPath(LocationModel location, Vector3 source, Vector3 target, out IFurnitureBuilding furniture, out Vector3 stopPoint)
        {
            furniture = null;
            stopPoint = source;

            IBuilderModel builderModel = location.BuilderModel;
            LocationDescription locationDescription = location.Description;
            float dx = target.x - source.x;
            float dz = target.z - source.z;
            float dist = Mathf.Sqrt(dx * dx + dz * dz);
            if (dist < 0.0001f)
            {
                return false;
            }

            float checkDist = Mathf.Min(dist, _description.MaxCrossingDistance);
            int steps = Mathf.FloorToInt(checkDist / GridSampleStep);
            BuilderCellCoords prevCell = locationDescription.RealPointToGrid(source);
            if (steps < 1)
            {
                return false;
            }

            Vector3 prevSample = source;
            for (int i = 1; i <= steps; i++)
            {
                float t = i * GridSampleStep;
                Vector3 sample = new Vector3(source.x + dx / dist * t, source.y, source.z + dz / dist * t);
                BuilderCellCoords cell = locationDescription.RealPointToGrid(sample);
                if (cell.X != prevCell.X || cell.Z != prevCell.Z)
                {
                    if (IsIntactWallBetweenCells(builderModel, prevCell.X, prevCell.Z, cell.X, cell.Z))
                    {
                        return false;
                    }

                    if (TryGetObstacle(builderModel, cell.X, cell.Z, out furniture))
                    {
                        stopPoint = prevSample;
                        return true;
                    }
                }

                prevCell = cell;
                prevSample = sample;
            }

            return false;
        }

        // PORTED_RVA: 0x4691534
        public static bool IsIntactWallBetweenCells(IBuilderModel builderModel, int fromX, int fromZ, int toX, int toZ)
        {
            if (toX == fromX)
            {
                if (toZ == fromZ)
                {
                    return false;
                }
            }
            else if (toZ != fromZ)
            {
                bool blockA = IsIntactWallOnEdge(builderModel, fromX, fromZ, toX, fromZ) || IsIntactWallOnEdge(builderModel, toX, fromZ, toX, toZ);
                bool blockB = IsIntactWallOnEdge(builderModel, fromX, fromZ, fromX, toZ) || IsIntactWallOnEdge(builderModel, fromX, toZ, toX, toZ);
                return blockA && blockB;
            }

            return IsIntactWallOnEdge(builderModel, fromX, fromZ, toX, toZ);
        }

        // PORTED_RVA: 0x4691638
        private static bool IsIntactWallOnEdge(IBuilderModel builderModel, int ax, int az, int bx, int bz)
        {
            int wallX = az == bz ? Math.Max(ax, bx) << 1 : (ax << 1) | 1;
            int wallZ = az == bz ? (az << 1) | 1 : Math.Max(az, bz) << 1;
            if (!builderModel.TryGetWallModel(wallX, wallZ, out IGradableBuilding wall))
            {
                return false;
            }

            return !wall.IsBroken;
        }

        // PORTED_RVA: 0x46912f4
        private static bool TryGetObstacle(IBuilderModel builderModel, int x, int z, out IFurnitureBuilding furniture)
        {
            if (builderModel.TryGetFurnitureModel(x, z, out furniture) && !furniture.IsBroken)
            {
                return !furniture.FurnitureDescription.IsWalkable;
            }

            return false;
        }

        // PORTED_RVA: 0x4690084
        private void CancelMoveActionIfRunning(CharacterModel behaviourOwner)
        {
            if (_moveAction != null && _moveAction.CurrentStatus != LocationActionStatus.Complete)
            {
                behaviourOwner.States.Activate("cancel_action");
            }

            _moveAction = null;
        }

        // PORTED_RVA: 0x4690384
        private Vector3[] ComputeDetourAround(LocationModel location, CharacterModel behaviourOwner, Vector3 sourcePosition, Vector3 targetPosition, IFurnitureBuilding furniture)
        {
            IBuilderGridModel foundationGrid = location.BuilderModel.FoundationGrid;
            BuilderCellCoords startCell = location.Description.RealPointToGrid(sourcePosition);
            if (!foundationGrid.PointInsideGrid(startCell.X, startCell.Z))
            {
                Vector3[] outsidePath;
                if (GridBreachOutsideGridStep.TryFindEntryPointTowardsTarget(foundationGrid, location, location.Description, sourcePosition, targetPosition, GridSampleStep, _description.MaxCrossingDistance, out Vector3 entryPoint))
                {
                    outsidePath = new Vector3[] { sourcePosition, entryPoint };
                }
                else if (GridBreachOutsideGridStep.TryFindNearestEntryPoint(foundationGrid, location, location.Description, sourcePosition, out Vector3 outsidePoint, out Vector3 nearestEntry))
                {
                    outsidePath = new Vector3[] { sourcePosition, outsidePoint, nearestEntry };
                }
                else
                {
                    outsidePath = new Vector3[] { sourcePosition, CapDistance(sourcePosition, targetPosition, _description.MaxCrossingDistance) };
                }

                return GridBreachOutsideGridStep.AvoidObstaclesAlongPath(foundationGrid, location.BuilderModel, location.Description, outsidePath, behaviourOwner.AvatarDescription.AreaMask, _description.MaxCrossingDistance, _description.MaxDetourLength, false, out _);
            }

            Vector3[] detourPath;
            if (TryFindPointBeyondObstacle(location, sourcePosition, targetPosition, out Vector3 exitPoint) &&
                GridBreachAStar.TryFindGridDetour(location.Description, location.BuilderModel.FoundationGrid, location, sourcePosition, exitPoint, out Vector3[] gridPath, out float gridLength) &&
                gridLength < _description.MaxDetourLength)
            {
                detourPath = SmoothPath(location, gridPath);
            }
            else
            {
                detourPath = new Vector3[] { sourcePosition, CapDistance(sourcePosition, targetPosition, _description.MaxCrossingDistance) };
            }

            return GridBreachOutsideGridStep.AvoidObstaclesAlongPath(foundationGrid, location.BuilderModel, location.Description, detourPath, behaviourOwner.AvatarDescription.AreaMask, _description.MaxCrossingDistance, _description.MaxDetourLength, true, out _);
        }

        // PORTED_RVA: 0x46920cc
        private Vector3[] SmoothPath(LocationModel location, Vector3[] path)
        {
            if (path.Length < 3)
            {
                return path;
            }

            using (PooledList<Vector3> smoothed = PooledList<Vector3>.Get())
            {
                smoothed.List.Add(path[0]);
                int current = 0;
                int last = path.Length - 1;
                while (current < last)
                {
                    int next = current + 1;
                    if (next < last)
                    {
                        for (int probe = last; probe > next; probe--)
                        {
                            if (HasLineOfSight(location, path[current], path[probe]))
                            {
                                next = probe;
                                break;
                            }
                        }
                    }

                    current = next;
                    smoothed.List.Add(path[current]);
                }

                return smoothed.List.ToArray();
            }
        }

        // PORTED_RVA: 0x46923d4
        private bool HasLineOfSight(LocationModel location, Vector3 from, Vector3 to)
        {
            IBuilderGridModel foundationGrid = location.BuilderModel.FoundationGrid;
            LocationDescription locationDescription = location.Description;
            float dx = to.x - from.x;
            float dz = to.z - from.z;
            float dist = Mathf.Sqrt(dx * dx + dz * dz);
            if (dist < 0.0001f)
            {
                return true;
            }

            BuilderCellCoords startCell = locationDescription.RealPointToGrid(from);
            if (!foundationGrid.PointInsideGrid(startCell.X, startCell.Z))
            {
                return false;
            }

            int steps = Mathf.FloorToInt(dist / GridSampleStep);
            for (int i = 1; i <= steps; i++)
            {
                Vector3 sample;
                if (i == steps)
                {
                    sample = to;
                }
                else
                {
                    float t = i * GridSampleStep;
                    sample = new Vector3(from.x + dx / dist * t, from.y, from.z + dz / dist * t);
                }

                BuilderCellCoords cell = locationDescription.RealPointToGrid(sample);
                if (!foundationGrid.PointInsideGrid(cell.X, cell.Z) || IsFurnitureBlocking(location, cell.X, cell.Z))
                {
                    return false;
                }
            }

            return true;
        }

        // PORTED_RVA: 0x4691cd4
        private static Vector3 CapDistance(Vector3 from, Vector3 to, float maxDistance)
        {
            float dx = to.x - from.x;
            float dz = to.z - from.z;
            float dist = Mathf.Sqrt(dx * dx + dz * dz);
            if (dist <= maxDistance)
            {
                return to;
            }

            return new Vector3(from.x + dx / dist * maxDistance, from.y, from.z + dz / dist * maxDistance);
        }

        // PORTED_RVA: 0x468f6a0
        private EBehaviourTreeNodeResult ContinueSiege(Player player, LocationModel location, CharacterModel behaviourOwner, BattleContext context)
        {
            if (_siegeTarget.IsBroken)
            {
                _siegeTarget = null;
                _siegeAction = null;
                return EBehaviourTreeNodeResult.RUNNING;
            }

            if (_siegeAction != null)
            {
                if (_siegeAction.CurrentStatus == LocationActionStatus.Complete)
                {
                    if (!_siegeTarget.IsBroken)
                    {
                        _siegeTarget = null;
                    }

                    _siegeAction = null;
                }

                return EBehaviourTreeNodeResult.RUNNING;
            }

            string actionId = IsExplosiveSiegeWeapon(player, behaviourOwner) ? "demolition_siege" : "grid_breach_siege";
            LocationActionDescriptionBase descr = player.References.LocationActions[actionId];
            _siegeAction = FactoryManager.Factory.Build<ILocationAction>(descr.Type, new object[] { descr, context, behaviourOwner, _siegeTarget });
            location.Actions.AddAction(_siegeAction);
            return EBehaviourTreeNodeResult.RUNNING;
        }

        // PORTED_RVA: 0x4691db4
        private bool TryFindPointBeyondObstacle(LocationModel location, Vector3 source, Vector3 target, out Vector3 exitPoint)
        {
            exitPoint = default;
            IBuilderGridModel foundationGrid = location.BuilderModel.FoundationGrid;
            LocationDescription locationDescription = location.Description;
            float dx = target.x - source.x;
            float dz = target.z - source.z;
            float sqrDist = dx * dx + dz * dz;
            if (sqrDist < 0.0001f)
            {
                return false;
            }

            float dist = Mathf.Sqrt(sqrDist);
            Vector3 dir = dist > 1e-05f ? new Vector3(dx / dist, 0f, dz / dist) : Vector3.zero;
            int steps = Mathf.FloorToInt(_description.MaxCrossingDistance / GridSampleStep);
            bool sawObstacle = false;
            for (int i = 1; i <= steps; i++)
            {
                float t = i * GridSampleStep;
                Vector3 sample = new Vector3(source.x + dir.x * t, source.y + dir.y * t, source.z + dir.z * t);
                BuilderCellCoords cell = locationDescription.RealPointToGrid(sample);
                if (!foundationGrid.PointInsideGrid(cell.X, cell.Z))
                {
                    return false;
                }

                bool blocked = IsFurnitureBlocking(location, cell.X, cell.Z);
                if (!blocked && sawObstacle)
                {
                    exitPoint = sample;
                    return true;
                }

                sawObstacle |= blocked;
            }

            return false;
        }

        // PORTED_RVA: 0x468e984
        public static bool IsFurnitureBlocking(LocationModel location, int x, int y)
        {
            IBuilderModel builderModel = location.BuilderModel;
            IBuilderGridModel furnitureGrid = builderModel.FurnitureGrid;
            if (!furnitureGrid.PointInsideGrid(x, y))
            {
                return false;
            }

            BuilderGridCellModel cell = furnitureGrid[x, y];
            if (cell.Item == null)
            {
                return false;
            }

            IFurnitureBuilding furniture = builderModel.Furnitures[cell.Item.Index];
            if (furniture.IsBroken || furniture.FurnitureDescription.IsWalkable)
            {
                return false;
            }

            return !CanDamageFurniture(location, furniture);
        }

        // PORTED_RVA: 0x468fd38
        private static bool CanDamageFurniture(LocationModel location, IFurnitureBuilding furniture)
        {
            if (furniture.GetHealth(location) <= 0)
            {
                return false;
            }

            return furniture.FurnitureDescription.DamageRequirement.Check(furniture);
        }

        // PORTED_RVA: 0x4692734
        private static bool IsExplosiveSiegeWeapon(Player player, CharacterModel behaviourOwner)
        {
            if (player.References.LocationActions.TryGetValue(behaviourOwner.Weapon.AttackAction, out LocationActionDescriptionBase descr) &&
                descr is RadiusWeaponAttackLocationActionDescription radiusDescr)
            {
                return radiusDescr.DamageBuildings;
            }

            return false;
        }

        // PORTED_RVA: 0x4692824
        protected override void OnDispose()
        {
            if (_moveAction is GridBreachMovePathLocationAction action && action.CurrentStatus != LocationActionStatus.Complete)
            {
                action.Stop();
            }

            _moveAction = null;
            base.OnDispose();
        }

        // PORTED_RVA: 0x46928e8
        public GridBreachMoveToPointOfInterestTreeNode()
        {
        }
    }
}
