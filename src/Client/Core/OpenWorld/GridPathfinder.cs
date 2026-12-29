using System;
using System.Collections.Generic;

namespace Client.Core.OpenWorld
{
    public static class GridPathfinder
    {
        public const double EnergyPerCell = 3.5;
        public const double RunSecondsPerCell = 180.0;
        public const double WalkSimSecondsPerCell = 480.0;
        public const double WalkRealSecondsPerCell = 12.0;
        public const double ChopperFuelPerCell = 1.2;
        public const double ChopperRoadDiscount = 0.7;
        public const double ChopperSecondsPerCell = 72.0;

        public static bool IsCellEligibleForFastTravel(WorldMetaSave meta, GridCoord target, bool allowDeepFog = false)
        {
            if (!target.IsValid || meta == null) return false;
            if (allowDeepFog) return true;
            if ((FogState)meta.Fog[target.ToIndex()] >= FogState.Scouted) return true;

            // Any cell within Chebyshev radius 1 (all 8 neighbors, including diagonals!) of any Visited cell
            for (int dy = -1; dy <= 1; dy++)
            {
                for (int dx = -1; dx <= 1; dx++)
                {
                    if (dx == 0 && dy == 0) continue;
                    GridCoord nb = new GridCoord(target.X + dx, target.Y + dy);
                    if (nb.IsValid && (FogState)meta.Fog[nb.ToIndex()] == FogState.Visited)
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        public static bool CanEnterCell(
            WorldDefinition world, WorldMetaSave meta, GridCoord coord, TravelCapabilities caps, out string blockedReasonRu)
        {
            blockedReasonRu = null;
            if (!coord.IsValid)
            {
                blockedReasonRu = "Край карты";
                return false;
            }

            CellBlueprint c = world.GetCell(coord);

            if (c.Barrier == BarrierType.WorldEdge)
            {
                blockedReasonRu = "Край карты";
                return false;
            }
            if (c.Barrier == BarrierType.ConcreteWall)
            {
                blockedReasonRu = "Разрушенное шоссе — проход только через Восточную вышку [46, 33]";
                return false;
            }
            if (c.Barrier == BarrierType.MountainRidge)
            {
                blockedReasonRu = "Горный хребет — проход только через Северную вышку [30, 48]";
                return false;
            }
            if (c.Barrier == BarrierType.SwampRiver)
            {
                blockedReasonRu = "Глубокая топь — переправа через Болотную вышку [15, 34]";
                return false;
            }
            if (c.Barrier == BarrierType.OceanWater)
            {
                if (caps == null || !caps.HasBoat)
                {
                    blockedReasonRu = "Открытое море — нужна Лодка из Порта";
                    return false;
                }
                return true;
            }

            // Watchtower pass gate check (can always step ONTO the pass cell to repair/clear it,
            // but crossing into the target region requires the pass to be unlocked!)
            if (c.Region == RegionId.EastCity && !c.IsWatchtowerPass && !meta.UnlockedPasses.Contains(WorldGenerator64.PassEastId))
            {
                blockedReasonRu = "Проход закрыт — восстановите Восточную вышку [46, 33]";
                return false;
            }
            if (c.Region == RegionId.NorthOakWinter && !c.IsWatchtowerPass && !meta.UnlockedPasses.Contains(WorldGenerator64.PassNorthId))
            {
                blockedReasonRu = "Проход закрыт — нужен генератор на Северной вышке [30, 48]";
                return false;
            }
            if (c.Region == RegionId.WestSwamp && !c.IsWatchtowerPass)
            {
                if (!meta.UnlockedPasses.Contains(WorldGenerator64.PassSwampId) || caps == null || !caps.HasAtv)
                {
                    blockedReasonRu = "Болота закрыты — восстановите Болотную вышку [15, 34] и нужен Вездеход";
                    return false;
                }
            }
            if (c.Region == RegionId.SouthIslands && c.Barrier == BarrierType.None && (caps == null || !caps.HasBoat))
            {
                blockedReasonRu = "Острова недоступны — нужна Лодка из Порта";
                return false;
            }

            return true;
        }

        public static FastTravelPlan FindPath(
            WorldDefinition world, WorldMetaSave meta, GridCoord from, GridCoord to, TravelCapabilities caps)
        {
            FastTravelPlan plan = new FastTravelPlan();
            if (!from.IsValid || !to.IsValid)
            {
                plan.BlockedReasonRu = "Некорректные координаты";
                return plan;
            }

            plan.EligibleByFog = IsCellEligibleForFastTravel(meta, to, caps != null && caps.AllowDeepFog);
            if (!plan.EligibleByFog)
            {
                plan.BlockedReasonRu = "Ячейка глубоко в тумане — сначала разведайте подступы";
                return plan;
            }

            if (!CanEnterCell(world, meta, to, caps, out string targetBlocked))
            {
                plan.BlockedReasonRu = targetBlocked;
                return plan;
            }

            if (from == to)
            {
                plan.Reachable = true;
                plan.Path.Add(from);
                return plan;
            }

            int n = GridCoord.CellCount;
            double[] gScore = new double[n];
            int[] cameFrom = new int[n];
            bool[] closed = new bool[n];
            for (int i = 0; i < n; i++) { gScore[i] = 1e18; cameFrom[i] = -1; }

            List<(int idx, double f)> open = new List<(int, double)>();
            int sIdx = from.ToIndex();
            int gIdx = to.ToIndex();
            gScore[sIdx] = 0.0;
            open.Add((sIdx, from.EuclideanDistance(to)));

            int[] dx8 = { 0, 1, 0, -1, 1, 1, -1, -1 };
            int[] dy8 = { 1, 0, -1, 0, 1, -1, 1, -1 };
            double[] stepLen = { 1.0, 1.0, 1.0, 1.0, 1.41421356, 1.41421356, 1.41421356, 1.41421356 };

            while (open.Count > 0)
            {
                int bestPos = 0;
                for (int i = 1; i < open.Count; i++)
                    if (open[i].f < open[bestPos].f) bestPos = i;
                int curIdx = open[bestPos].idx;
                open.RemoveAt(bestPos);

                if (curIdx == gIdx) break;
                if (closed[curIdx]) continue;
                closed[curIdx] = true;

                GridCoord cur = GridCoord.FromIndex(curIdx);
                for (int k = 0; k < 8; k++)
                {
                    GridCoord nb = new GridCoord(cur.X + dx8[k], cur.Y + dy8[k]);
                    if (!nb.IsValid) continue;
                    int nbIdx = nb.ToIndex();
                    if (closed[nbIdx]) continue;

                    if (!CanEnterCell(world, meta, nb, caps, out _)) continue;

                    // Prevent diagonal corner-cutting across barriers
                    if (k >= 4)
                    {
                        GridCoord c1 = new GridCoord(cur.X + dx8[k], cur.Y);
                        GridCoord c2 = new GridCoord(cur.X, cur.Y + dy8[k]);
                        if (!CanEnterCell(world, meta, c1, caps, out _) || !CanEnterCell(world, meta, c2, caps, out _))
                            continue;
                    }

                    CellBlueprint nbCell = world.GetCell(nb);
                    double weight = nbCell.HasRoad ? 0.92 : 1.0;
                    double tentative = gScore[curIdx] + stepLen[k] * weight;
                    if (tentative < gScore[nbIdx])
                    {
                        cameFrom[nbIdx] = curIdx;
                        gScore[nbIdx] = tentative;
                        open.Add((nbIdx, tentative + nb.EuclideanDistance(to) * 0.92));
                    }
                }
            }

            if (cameFrom[gIdx] < 0)
            {
                plan.BlockedReasonRu = "Путь перекрыт барьером — откройте соответствующую вышку";
                return plan;
            }

            List<GridCoord> rev = new List<GridCoord>();
            int trace = gIdx;
            while (trace >= 0)
            {
                rev.Add(GridCoord.FromIndex(trace));
                trace = cameFrom[trace];
            }
            rev.Reverse();

            plan.Reachable = true;
            plan.Path = rev;

            double totalDist = 0.0;
            double roadDist = 0.0;
            for (int i = 1; i < rev.Count; i++)
            {
                double seg = rev[i - 1].EuclideanDistance(rev[i]);
                totalDist += seg;
                CellBlueprint dest = world.GetCell(rev[i]);
                if (dest.HasRoad) roadDist += seg;
                if (dest.Barrier == BarrierType.OceanWater || dest.Region == RegionId.SouthIslands) plan.RequiresBoat = true;
                if (dest.Region == RegionId.WestSwamp && !dest.IsWatchtowerPass) plan.RequiresAtv = true;
            }

            plan.WeightedDistance = totalDist;
            plan.RoadDistance = roadDist;
            plan.OffroadDistance = Math.Max(0.0, totalDist - roadDist);
            plan.RunEnergyCost = (int)Math.Ceiling(totalDist * EnergyPerCell);
            plan.RunSimTimeSec = totalDist * RunSecondsPerCell;
            plan.WalkSimTimeSec = totalDist * WalkSimSecondsPerCell;
            plan.WalkRealTimeSec = Math.Max(3.0, totalDist * WalkRealSecondsPerCell);
            plan.ChopperFuelCost = (int)Math.Ceiling(ChopperFuelPerCell * (ChopperRoadDiscount * plan.RoadDistance + plan.OffroadDistance));
            plan.ChopperSimTimeSec = totalDist * ChopperSecondsPerCell;
            return plan;
        }
    }
}
