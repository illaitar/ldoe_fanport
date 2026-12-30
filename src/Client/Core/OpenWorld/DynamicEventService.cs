using System;
using System.Collections.Generic;

namespace Client.Core.OpenWorld
{
    public static class DynamicEventService
    {
        public const int MaxActiveEvents = 5;
        public const double EventSpawnIntervalSec = 4.0 * 3600.0;
        public const double DefaultEventLifetimeSec = 8.0 * 3600.0;

        public static void TickEvents(
            WorldDefinition world, WorldMetaSave meta, bool hasChopper, Action<string> onNotify)
        {
            TickEvents(world, meta, playerLevel: 15, hasChopper: hasChopper, hasBoat: false, hasAtv: false, onNotify: onNotify);
        }

        public static void TickEvents(
            WorldDefinition world,
            WorldMetaSave meta,
            int playerLevel,
            bool hasChopper,
            bool hasBoat,
            bool hasAtv,
            Action<string> onNotify)
        {
            if (world == null || meta == null) return;

            meta.ActiveEvents.RemoveAll(e => e.Cleared || meta.WorldTimeSec >= e.ExpireWorldTimeSec);

            if (meta.WorldTimeSec - meta.LastEventSimTimeSec < EventSpawnIntervalSec && meta.ActiveEvents.Count > 0)
            {
                return;
            }
            meta.LastEventSimTimeSec = meta.WorldTimeSec;

            if (meta.ActiveEvents.Count >= MaxActiveEvents) return;

            int day = (int)Math.Floor(meta.WorldTimeSec / 86400.0);
            int seedHash = Math.Abs(WorldGenerator64.HashCellSeed(meta.Seed ^ 0xE7E47UL, meta.TotalEventsSpawned + 1, day));
            (DynamicEventType type, RegionId region) = PickNextEventTypeAndRegion(meta, playerLevel, hasChopper, hasBoat, hasAtv, day, seedHash);

            GridCoord? cell = FindFreeEventCell(world, meta, type, region, seedHash);
            if (!cell.HasValue && region != RegionId.CentralValley)
            {
                region = RegionId.CentralValley;
                cell = FindFreeEventCell(world, meta, type, region, seedHash);
            }
            if (!cell.HasValue) return;

            meta.TotalEventsSpawned++;
            string evId = $"ev_{meta.TotalEventsSpawned:D4}_{type.ToString().ToLowerInvariant()}";
            GetEventMetadata(type, region, meta.TotalEventsSpawned, out string nameRu, out string gmId, out string tplId, out bool reqChopper, out bool reqBoat, out double lifetimeSec);

            DynamicEventRecord rec = new DynamicEventRecord
            {
                EventId = evId,
                Type = type,
                NameRu = nameRu,
                Region = region,
                Cell = cell.Value,
                GlobalMapLocationId = gmId,
                LocationTemplateId = tplId,
                SpawnWorldTimeSec = meta.WorldTimeSec,
                ExpireWorldTimeSec = meta.WorldTimeSec + lifetimeSec,
                Cleared = false,
                RequiresChopper = reqChopper,
                RequiresBoat = reqBoat
            };

            meta.ActiveEvents.Add(rec);
            onNotify?.Invoke($"Событие на карте: {nameRu} {cell.Value}");
        }

        public static DynamicEventRecord FindActiveEventAt(WorldMetaSave meta, GridCoord cell)
        {
            if (meta == null) return null;
            for (int i = 0; i < meta.ActiveEvents.Count; i++)
            {
                DynamicEventRecord ev = meta.ActiveEvents[i];
                if (!ev.Cleared && ev.Cell == cell && meta.WorldTimeSec < ev.ExpireWorldTimeSec)
                {
                    return ev;
                }
            }
            return null;
        }

        public static void GetEventMetadata(
            DynamicEventType type,
            RegionId region,
            int variantSeed,
            out string nameRu,
            out string gmId,
            out string tplId,
            out bool requiresChopper,
            out bool requiresBoat,
            out double lifetimeSec)
        {
            requiresChopper = false;
            requiresBoat = false;
            lifetimeSec = DefaultEventLifetimeSec;
            int v = Math.Abs(variantSeed);

            switch (type)
            {
                case DynamicEventType.PlaneCrash:
                    nameRu = "Разбитый самолёт";
                    gmId = "Aircraft_61";
                    tplId = "aircraft";
                    lifetimeSec = 10.0 * 3600.0;
                    break;
                case DynamicEventType.Dealer:
                    nameRu = "Торговец Джо";
                    gmId = "Trader_21";
                    tplId = "trader";
                    lifetimeSec = 6.0 * 3600.0;
                    break;
                case DynamicEventType.RestStop:
                {
                    nameRu = "Привал на дороге";
                    int idx = (v % 4) + 1;
                    gmId = $"BikeEvent_{62 + idx}";
                    tplId = $"bike_event_{idx}";
                    requiresChopper = true;
                    break;
                }
                case DynamicEventType.Convoy:
                {
                    nameRu = "Уничтоженный конвой";
                    bool second = (v & 1) == 1 || region == RegionId.EastCity;
                    gmId = second ? "ConvoyEvent_2" : "ConvoyEvent";
                    tplId = second ? "convoy_event_2" : "convoy_event";
                    break;
                }
                case DynamicEventType.Junkyard:
                    nameRu = "Свалка байкеров";
                    gmId = "New_Bike_Event_Junkyard";
                    tplId = "new_bike_event_junkyard";
                    requiresChopper = true;
                    break;
                case DynamicEventType.OakClearing:
                {
                    nameRu = "Дубовая поляна";
                    int idx = (v % 3) + 1;
                    gmId = idx == 1 ? "OakEvent" : $"OakEvent_{idx}";
                    tplId = $"oak_event_{idx}";
                    lifetimeSec = 10.0 * 3600.0;
                    break;
                }
                case DynamicEventType.FishingPond:
                    if (region == RegionId.NorthOakWinter)
                    {
                        nameRu = "Зимняя рыбалка";
                        gmId = "FishingPondWinter";
                        tplId = "fishing_pond_winter_location";
                    }
                    else if (region == RegionId.SouthIslands)
                    {
                        nameRu = "Островная рыбалка";
                        gmId = "FishingPondIsland";
                        tplId = "fishing_pond_island";
                        requiresBoat = true;
                    }
                    else
                    {
                        nameRu = "Рыбный пруд";
                        gmId = "FishingPondSummer";
                        tplId = "fishing_pond_summer_location";
                    }
                    lifetimeSec = 12.0 * 3600.0;
                    break;
                case DynamicEventType.Shipwreck:
                    nameRu = "Кораблекрушение";
                    gmId = "CalendarShipLocation";
                    tplId = "calendar_ship_location";
                    requiresBoat = region == RegionId.SouthIslands;
                    lifetimeSec = 10.0 * 3600.0;
                    break;
                case DynamicEventType.WinterBikeEvent:
                    nameRu = "Зимний привал";
                    gmId = "Winter_Region_Bike_Event";
                    tplId = "winter_region_bike_event";
                    requiresChopper = true;
                    break;
                case DynamicEventType.HuntersCamp:
                    nameRu = "Лагерь охотников";
                    gmId = "HuntersCamp";
                    tplId = "hunters_camp";
                    lifetimeSec = 10.0 * 3600.0;
                    break;
                default:
                    nameRu = "Гуманитарный груз";
                    gmId = "Airdrop_39";
                    tplId = "airdrop";
                    break;
            }
        }

        private static (DynamicEventType type, RegionId region) PickNextEventTypeAndRegion(
            WorldMetaSave meta,
            int playerLevel,
            bool hasChopper,
            bool hasBoat,
            bool hasAtv,
            int day,
            int seedHash)
        {
            if (day <= 2 && meta.TotalEventsSpawned == 0)
            {
                return (DynamicEventType.PlaneCrash, RegionId.CentralValley);
            }

            bool eastOpen = meta.UnlockedPasses.Contains(WorldGenerator64.PassEastId);
            bool northOpen = meta.UnlockedPasses.Contains(WorldGenerator64.PassNorthId);
            bool swampOpen = meta.UnlockedPasses.Contains(WorldGenerator64.PassSwampId) && hasAtv;

            HashSet<DynamicEventType> activeTypes = new HashSet<DynamicEventType>();
            for (int i = 0; i < meta.ActiveEvents.Count; i++)
            {
                activeTypes.Add(meta.ActiveEvents[i].Type);
            }

            List<(DynamicEventType type, RegionId region, int weight)> pool = new List<(DynamicEventType, RegionId, int)>
            {
                (DynamicEventType.Airdrop, RegionId.CentralValley, 22),
                (DynamicEventType.Dealer, RegionId.CentralValley, 16),
                (DynamicEventType.Convoy, RegionId.CentralValley, 14),
                (DynamicEventType.FishingPond, RegionId.CentralValley, 11),
                (DynamicEventType.OakClearing, RegionId.CentralValley, 10),
                (DynamicEventType.HuntersCamp, RegionId.CentralValley, 11),
                (DynamicEventType.Shipwreck, RegionId.CentralValley, 9)
            };

            if (day <= 5 || playerLevel <= 15)
            {
                pool.Add((DynamicEventType.PlaneCrash, RegionId.CentralValley, 10));
            }
            if (hasChopper)
            {
                pool.Add((DynamicEventType.RestStop, RegionId.CentralValley, 15));
                pool.Add((DynamicEventType.Junkyard, RegionId.CentralValley, 12));
            }
            if (eastOpen)
            {
                pool.Add((DynamicEventType.Convoy, RegionId.EastCity, 14));
                pool.Add((DynamicEventType.Airdrop, RegionId.EastCity, 12));
                pool.Add((DynamicEventType.Dealer, RegionId.EastCity, 10));
                if (hasChopper) pool.Add((DynamicEventType.Junkyard, RegionId.EastCity, 12));
            }
            if (northOpen)
            {
                pool.Add((DynamicEventType.OakClearing, RegionId.NorthOakWinter, 14));
                pool.Add((DynamicEventType.FishingPond, RegionId.NorthOakWinter, 12));
                pool.Add((DynamicEventType.HuntersCamp, RegionId.NorthOakWinter, 12));
                if (hasChopper) pool.Add((DynamicEventType.WinterBikeEvent, RegionId.NorthOakWinter, 16));
            }
            if (hasBoat)
            {
                pool.Add((DynamicEventType.Shipwreck, RegionId.SouthIslands, 18));
                pool.Add((DynamicEventType.FishingPond, RegionId.SouthIslands, 14));
                pool.Add((DynamicEventType.Airdrop, RegionId.SouthIslands, 10));
            }
            if (swampOpen)
            {
                pool.Add((DynamicEventType.HuntersCamp, RegionId.WestSwamp, 14));
                pool.Add((DynamicEventType.Airdrop, RegionId.WestSwamp, 12));
                pool.Add((DynamicEventType.Convoy, RegionId.WestSwamp, 10));
            }

            List<(DynamicEventType type, RegionId region, int weight)> filtered = new List<(DynamicEventType, RegionId, int)>();
            int totalW = 0;
            for (int i = 0; i < pool.Count; i++)
            {
                if (!activeTypes.Contains(pool[i].type))
                {
                    filtered.Add(pool[i]);
                    totalW += pool[i].weight;
                }
            }
            if (filtered.Count == 0)
            {
                filtered = pool;
                for (int i = 0; i < filtered.Count; i++) totalW += filtered[i].weight;
            }

            int pick = seedHash % Math.Max(1, totalW);
            int acc = 0;
            for (int i = 0; i < filtered.Count; i++)
            {
                acc += filtered[i].weight;
                if (pick < acc) return (filtered[i].type, filtered[i].region);
            }
            return (filtered[0].type, filtered[0].region);
        }

        private static GridCoord? FindFreeEventCell(
            WorldDefinition world, WorldMetaSave meta, DynamicEventType type, RegionId region, int seedHash)
        {
            GridCoord center = meta.PlayerCell.IsValid ? meta.PlayerCell : world.HomeCell;
            bool preferRoad = type == DynamicEventType.Convoy || type == DynamicEventType.RestStop
                || type == DynamicEventType.Junkyard || type == DynamicEventType.WinterBikeEvent;
            bool preferCoast = type == DynamicEventType.Shipwreck || type == DynamicEventType.FishingPond;
            bool preferOak = type == DynamicEventType.OakClearing;

            List<GridCoord> preferred = new List<GridCoord>();
            List<GridCoord> fallback = new List<GridCoord>();

            for (int y = 2; y < GridCoord.GridSize - 2; y++)
            {
                for (int x = 2; x < GridCoord.GridSize - 2; x++)
                {
                    CellBlueprint c = world.GetCell(x, y);
                    if (c.Region != region) continue;
                    if (c.Barrier != BarrierType.None || c.Poi != PoiType.None || !string.IsNullOrEmpty(c.BotOwnerId) || c.IsWatchtowerPass)
                        continue;
                    int idx = c.Coord.ToIndex();
                    if (meta.PlayerOutpostCellIndices.Contains(idx)) continue;
                    if (FindActiveEventAt(meta, c.Coord) != null) continue;

                    int dist = c.Coord.ChebyshevDistance(center);
                    if (region == RegionId.CentralValley && (dist < 3 || dist > 18)) continue;
                    if (region == RegionId.CentralValley && c.Danger == DangerTier.Red && type == DynamicEventType.PlaneCrash) continue;

                    bool matchesPreference = false;
                    if (preferRoad && c.HasRoad) matchesPreference = true;
                    else if (preferCoast && IsAdjacentToWater(world, c.Coord)) matchesPreference = true;
                    else if (preferOak && (c.Biome == BiomeType.OakForest || c.Biome == BiomeType.PineForest)) matchesPreference = true;
                    else if (!preferRoad && !preferCoast && !preferOak && c.Danger != DangerTier.Red) matchesPreference = true;

                    if (matchesPreference) preferred.Add(c.Coord);
                    else fallback.Add(c.Coord);
                }
            }

            List<GridCoord> list = preferred.Count > 0 ? preferred : fallback;
            if (list.Count == 0) return null;
            int pick = Math.Abs(WorldGenerator64.HashCellSeed(meta.Seed ^ 0xE711UL, seedHash, list.Count)) % list.Count;
            return list[pick];
        }

        private static bool IsAdjacentToWater(WorldDefinition world, GridCoord coord)
        {
            for (int d = 0; d < 4; d++)
            {
                GridCoord nb = coord.Step((GridDirection)d);
                if (!nb.IsValid) continue;
                CellBlueprint nbc = world.GetCell(nb);
                if (nbc.Barrier == BarrierType.OceanWater || nbc.Barrier == BarrierType.SwampRiver || nbc.Biome == BiomeType.Ocean)
                {
                    return true;
                }
            }
            return coord.Y <= 20;
        }
    }
}
