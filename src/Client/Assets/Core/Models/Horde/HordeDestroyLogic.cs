// PORTED_CLASS: Assets.Core.Models.Horde.HordeDestroyLogic
using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Manager;
using Assets.Core.Models.Builder;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.Builder.Grid;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Tuple;
using Assets.Core.Models.Users;
using UnityEngine;

namespace Assets.Core.Models.Horde
{
    public static class HordeDestroyLogic
    {
        // PORTED_RVA: 0x5dbee14
        public static void HordeDestroyBase(LocationModel locationModel, IHordeDescription hordeDescription, float powerMultiplier, IEntity player)
        {
            IBuilderModel builderModel = locationModel.BuilderModel;
            List<IFurnitureBuilding> targetFurnitures = builderModel.Furnitures.GetByType(hordeDescription.FurnitureTargetType).ToList();
            HashSet<IFurnitureBuilding> targetFurnituresSet = new HashSet<IFurnitureBuilding>(targetFurnitures);

            Vector2 startGridPos = EnvasionStartPosition(builderModel.WallGrid);
            Vector3 startPos = locationModel.GetWallWorldPosition((int)startGridPos.x, (int)startGridPos.y);

            Vector2 dirGridPos = GetPvpRaidWallDirectionPosition(builderModel, targetFurnitures);
            Vector3 dirPos = locationModel.GetWallWorldPosition((int)dirGridPos.x, (int)dirGridPos.y);

            if (Math.Abs(dirPos.z - startPos.z) == 0f)
            {
                dirPos.z += 0.1f;
            }

            IList<(IGradableBuilding, float)> sortedWalls = GetSortedWalls(locationModel, builderModel.Walls.Values, startPos);
            IList<(IFurnitureBuilding, float)> sortedFurnitures = GetSortedFurnitures(locationModel, builderModel.Furnitures.Values, startPos);

            int totalCount = sortedWalls.Count + sortedFurnitures.Count;
            sortedWalls.Add((null, float.PositiveInfinity));
            sortedFurnitures.Add((null, float.PositiveInfinity));

            Arguments.Arguments powerArgs = new Arguments.Arguments();
            powerArgs.AddDouble("modifier", powerMultiplier);
            double power = hordeDescription.Power.Generate(locationModel, powerArgs);
            double weightPower = hordeDescription.WeightPower.Generate(locationModel);
            float width = hordeDescription.Width;
            IReward trapReward = hordeDescription.TrapReward;
            IAmount furnitureTargetWeight = hordeDescription.FurnitureTargetWeight;
            IReward furnitureTargetReward = hordeDescription.FurnitureTargetReward;
            IDictionary<string, int> wallPowerPrices = hordeDescription.WallPowerPrices;
            IDictionary<string, int> furnitureTrapPowerPrices = hordeDescription.FurnitureTrapPowerPrices;

            List<IGradableBuilding> wallsToDamage = new List<IGradableBuilding>();
            List<IFurnitureBuilding> furnituresToDamage = new List<IFurnitureBuilding>();

            float lineA = dirPos.z - startPos.z;
            float lineB = startPos.x - dirPos.x;
            float lineDenom = Mathf.Sqrt(lineB * lineB + lineA * lineA);
            float lineC = startPos.z * (dirPos.x - startPos.x) + startPos.x * (startPos.z - dirPos.z);

            int wallIdx = 0;
            int furnitureIdx = 0;
            for (int i = 0; i < totalCount; i++)
            {
                (IGradableBuilding wall, float wallDist) = sortedWalls[wallIdx];
                (IFurnitureBuilding furniture, float furnitureDist) = sortedFurnitures[furnitureIdx];

                Vector3 pos = wallDist < furnitureDist
                    ? locationModel.GetWallWorldPosition(wall.X, wall.Y)
                    : locationModel.GridPointToReal(furniture.X, furniture.Y);

                if (Math.Abs((lineA * pos.x + lineB * pos.z + lineC) / lineDenom) <= width)
                {
                    if (wallDist < furnitureDist)
                    {
                        if (!wall.IsBroken)
                        {
                            int price = wallPowerPrices[wall.CurrentGradeDescription.Id];
                            power -= price;
                            if (power >= 0.0)
                            {
                                wallsToDamage.Add(wall);
                            }
                        }
                    }
                    else
                    {
                        string furnitureId = furniture.Id;
                        if (furnitureTrapPowerPrices.ContainsKey(furnitureId))
                        {
                            furnituresToDamage.Add(furniture);
                            int price = furnitureTrapPowerPrices[furnitureId];
                            Arguments.Arguments trapArgs = new Arguments.Arguments();
                            trapArgs.AddEntity("player", player);
                            trapArgs.AddDouble("x", pos.x);
                            trapArgs.AddDouble("y", pos.y);
                            trapArgs.AddDouble("z", pos.z);
                            power -= price;
                            trapReward.Award(locationModel, trapArgs);
                        }
                        else if (targetFurnituresSet.Contains(furniture))
                        {
                            double beforeWeight = furnitureTargetWeight.Generate(furniture);
                            Arguments.Arguments rewardArgs = new Arguments.Arguments();
                            rewardArgs.AddDouble("weight_power", weightPower);
                            furnitureTargetReward.Award(furniture, rewardArgs);
                            double afterWeight = furnitureTargetWeight.Generate(furniture);
                            weightPower -= beforeWeight - afterWeight;
                        }
                    }

                    if (power < 0.0 || weightPower < 0.0)
                    {
                        break;
                    }
                }

                if (wallDist < furnitureDist)
                {
                    wallIdx++;
                }
                else
                {
                    furnitureIdx++;
                }
            }

            foreach (IGradableBuilding wall in wallsToDamage)
            {
                int health = wall.GetHealth(locationModel);
                wall.DamageBuilding((Player)player, locationModel, health, false, "horde", "");
            }

            foreach (IFurnitureBuilding furniture in furnituresToDamage)
            {
                int health = furniture.GetHealth(locationModel);
                furniture.DamageBuilding((Player)player, locationModel, health, false, "horde", "");
            }

            MarkChanged();
        }

        // PORTED_RVA: 0x5dc09f4
        private static Vector2 EnvasionStartPosition(IBuilderGridModel grid)
        {
            int maxX = grid.SizeX - 1;
            int maxY = grid.SizeY - 1;
            Vector2 point = RandomEdgeGridPoint(maxX, maxY);
            int x = (int)point.x;
            int y = (int)point.y;
            if (x % 2 == y % 2)
            {
                point.x = x + 1 <= maxX ? x + 1 : x - 1;
            }
            return point;
        }

        // PORTED_RVA: 0x5dc1674
        private static Vector2 RandomEdgeGridPoint(int gridSizeX, int gridSizeY)
        {
            int side = UnityEngine.Random.Range(0, 2);
            int axis = UnityEngine.Random.Range(0, 2);
            if (side == 0)
            {
                if (axis != 0)
                {
                    return new Vector2(0f, UnityEngine.Random.Range(0, gridSizeY + 1));
                }
                return new Vector2(UnityEngine.Random.Range(0, gridSizeX + 1), 0f);
            }
            if (axis != 0)
            {
                return new Vector2(gridSizeX, UnityEngine.Random.Range(0, gridSizeY + 1));
            }
            return new Vector2(UnityEngine.Random.Range(0, gridSizeX + 1), gridSizeY);
        }

        // PORTED_RVA: 0x5dc0b58
        private static Vector2 GetPvpRaidWallDirectionPosition(IBuilderModel builderModel, IList<IFurnitureBuilding> targetFurnitures)
        {
            CustomTuple<bool, Vector2> tuple = GetFurnitureWallDirectionPosition(builderModel, targetFurnitures);
            if (tuple.Item1)
            {
                return tuple.Item2;
            }
            return GetDirectionCellInWallGrid(builderModel);
        }

        // PORTED_RVA: 0x5dc171c
        private static CustomTuple<bool, Vector2> GetFurnitureWallDirectionPosition(IBuilderModel builderModel, IList<IFurnitureBuilding> targetFurnitures)
        {
            if (targetFurnitures.Count < 1)
            {
                return new CustomTuple<bool, Vector2>(false, Vector2.zero);
            }
            IFurnitureBuilding furniture = targetFurnitures[UnityEngine.Random.Range(0, targetFurnitures.Count)];
            (int x, int y) = builderModel.FoundationToWallCoords(furniture.X, furniture.Y, 0);
            return new CustomTuple<bool, Vector2>(true, new Vector2(x, y));
        }

        // PORTED_RVA: 0x5dc1a5c
        private static Vector2 GetDirectionCellInWallGrid(IBuilderModel builderModel)
        {
            if (builderModel.Walls.Count == 0)
            {
                IBuilderGridModel wallGrid = builderModel.WallGrid;
                int maxX = wallGrid.SizeX - 1;
                int maxY = wallGrid.SizeY - 1;
                int x = UnityEngine.Random.Range(1, maxX);
                int y = UnityEngine.Random.Range(1, maxY);
                if (x % 2 == y % 2)
                {
                    x += x + 1 < maxX ? 1 : -1;
                }
                return new Vector2(x, y);
            }
            List<IGradableBuilding> walls = new List<IGradableBuilding>(builderModel.Walls.Values);
            IGradableBuilding wall = walls[UnityEngine.Random.Range(0, walls.Count)];
            return new Vector2(wall.X, wall.Y);
        }

        // PORTED_RVA: 0x5dc0bcc
        private static IList<(IGradableBuilding, float)> GetSortedWalls(LocationModel locationModel, IEnumerable<IGradableBuilding> walls, Vector3 startPosition)
        {
            List<(IGradableBuilding, float)> list = new List<(IGradableBuilding, float)>();
            foreach (IGradableBuilding wall in walls)
            {
                Vector3 pos = locationModel.GetWallWorldPosition(wall.X, wall.Y);
                list.Add((wall, (pos - startPosition).sqrMagnitude));
            }
            return SortBuildings(list);
        }

        // PORTED_RVA: 0x5dc10bc
        private static IList<(IFurnitureBuilding, float)> GetSortedFurnitures(LocationModel locationModel, IEnumerable<IFurnitureBuilding> furnitures, Vector3 startPosition)
        {
            List<(IFurnitureBuilding, float)> list = new List<(IFurnitureBuilding, float)>();
            foreach (IFurnitureBuilding furniture in furnitures)
            {
                Vector3 pos = locationModel.GridPointToReal(furniture.X, furniture.Y);
                list.Add((furniture, (pos - startPosition).sqrMagnitude));
            }
            return SortBuildings(list);
        }

        // PORTED_RVA: 0x66dbbf8
        private static IList<(T, float)> SortBuildings<T>(IEnumerable<(T, float)> buildings) where T : IBuilding
        {
            List<(T, float)> list = new List<(T, float)>(buildings);
            list.Sort(BuildingsComparator);
            return list;
        }

        // PORTED_RVA: 0x66dba70
        private static int BuildingsComparator<T>((T, float) a, (T, float) b)
        {
            if (a.Item2 < b.Item2)
            {
                return -1;
            }
            return b.Item2 < a.Item2 ? 1 : 0;
        }

        // PORTED_RVA: 0x5dc15ac
        private static void MarkChanged()
        {
            CryptoManager.SetDirty();
        }
    }
}
