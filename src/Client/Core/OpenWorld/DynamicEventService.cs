using System;
using System.Collections.Generic;

namespace Client.Core.OpenWorld
{
    public static class DynamicEventService
    {
        public const int MaxActiveEvents = 3;
        public const double EventSpawnIntervalSec = 6.0 * 3600.0; // Every 6 in-game hours
        public const double DefaultEventLifetimeSec = 8.0 * 3600.0;

        public static void TickEvents(
            WorldDefinition world, WorldMetaSave meta, bool hasChopper, Action<string> onNotify)
        {
            if (world == null || meta == null) return;

            // Expire old or cleared events
            meta.ActiveEvents.RemoveAll(e => e.Cleared || meta.WorldTimeSec >= e.ExpireWorldTimeSec);

            if (meta.WorldTimeSec - meta.LastEventSimTimeSec < EventSpawnIntervalSec && meta.ActiveEvents.Count > 0)
            {
                return;
            }
            meta.LastEventSimTimeSec = meta.WorldTimeSec;

            if (meta.ActiveEvents.Count >= MaxActiveEvents) return;

            DynamicEventType type = PickNextEventType(meta, hasChopper);
            GridCoord? cell = FindFreeEventCell(world, meta);
            if (!cell.HasValue) return;

            meta.TotalEventsSpawned++;
            string evId = $"ev_{meta.TotalEventsSpawned:D4}_{type.ToString().ToLowerInvariant()}";
            GetEventMetadata(type, out string nameRu, out string gmId, out string tplId);

            DynamicEventRecord rec = new DynamicEventRecord
            {
                EventId = evId,
                Type = type,
                NameRu = nameRu,
                Cell = cell.Value,
                GlobalMapLocationId = gmId,
                LocationTemplateId = tplId,
                SpawnWorldTimeSec = meta.WorldTimeSec,
                ExpireWorldTimeSec = meta.WorldTimeSec + DefaultEventLifetimeSec,
                Cleared = false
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

        private static DynamicEventType PickNextEventType(WorldMetaSave meta, bool hasChopper)
        {
            int day = (int)Math.Floor(meta.WorldTimeSec / 86400.0);
            int roll = Math.Abs(WorldGenerator64.HashCellSeed(meta.Seed ^ 0xE7E47UL, meta.TotalEventsSpawned + 1, day)) % 100;
            if (day <= 2 && meta.TotalEventsSpawned == 0) return DynamicEventType.PlaneCrash;
            if (hasChopper && roll < 25) return DynamicEventType.RestStop;
            if (roll < 65) return DynamicEventType.Airdrop;
            return DynamicEventType.Dealer;
        }

        private static void GetEventMetadata(DynamicEventType type, out string nameRu, out string gmId, out string tplId)
        {
            switch (type)
            {
                case DynamicEventType.PlaneCrash:
                    nameRu = "Разбитый самолёт";
                    gmId = "Aircraft_61";
                    tplId = "aircraft";
                    break;
                case DynamicEventType.RestStop:
                    nameRu = "Привал на дороге";
                    gmId = "BikeEvent_63";
                    tplId = "bike_event_1";
                    break;
                case DynamicEventType.Dealer:
                    nameRu = "Торговец";
                    gmId = "Airdrop_39";
                    tplId = "airdrop";
                    break;
                default:
                    nameRu = "Гуманитарный груз";
                    gmId = "Airdrop_39";
                    tplId = "airdrop";
                    break;
            }
        }

        private static GridCoord? FindFreeEventCell(WorldDefinition world, WorldMetaSave meta)
        {
            GridCoord center = meta.PlayerCell.IsValid ? meta.PlayerCell : world.HomeCell;
            List<GridCoord> candidates = new List<GridCoord>();
            for (int y = 18; y <= 47; y++)
            {
                for (int x = 16; x <= 45; x++)
                {
                    CellBlueprint c = world.GetCell(x, y);
                    if (c.Barrier != BarrierType.None || c.Poi != PoiType.None || !string.IsNullOrEmpty(c.BotOwnerId))
                        continue;
                    if (c.Danger == DangerTier.Red) continue;
                    int idx = c.Coord.ToIndex();
                    if (meta.PlayerOutpostCellIndices.Contains(idx)) continue;
                    if (FindActiveEventAt(meta, c.Coord) != null) continue;
                    int dist = c.Coord.ChebyshevDistance(center);
                    if (dist < 3 || dist > 14) continue;
                    candidates.Add(c.Coord);
                }
            }
            if (candidates.Count == 0) return null;
            int pick = Math.Abs(WorldGenerator64.HashCellSeed(meta.Seed ^ 0xE711UL, meta.TotalEventsSpawned, candidates.Count)) % candidates.Count;
            return candidates[pick];
        }
    }
}
