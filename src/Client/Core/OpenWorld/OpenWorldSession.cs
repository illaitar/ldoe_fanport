using System;
using System.Collections.Generic;

namespace Client.Core.OpenWorld
{
    public sealed class OpenWorldSession
    {
        public WorldDefinition World { get; private set; }
        public WorldMetaSave Meta { get; private set; }
        public CellDiskStore Store { get; private set; }
        public Queue<string> PendingNotifications { get; } = new Queue<string>();

        public event Action<string> NotificationEmitted;
        public event Action<RaidWarningRecord> LiveRaidArrived;
        public event Action<GridCoord> ActiveCellChanged;

        public GridCoord ActiveCell => Meta.PlayerCell;
        public CellBlueprint ActiveBlueprint => World.GetCell(Meta.PlayerCell);

        public OpenWorldSession(string saveRootDir, ulong? overrideSeed = null)
        {
            Store = new CellDiskStore(saveRootDir);
            WorldMetaSave loaded = Store.LoadWorldMeta();
            if (loaded != null && loaded.Seed != 0)
            {
                World = WorldGenerator64.Generate(loaded.Seed);
                Meta = loaded;
                if (Meta.Bots == null || Meta.Bots.Count == 0)
                {
                    Meta.Bots = World.InitialBots;
                }
                if (!Meta.PlayerCell.IsValid)
                {
                    Meta.PlayerCell = World.HomeCell;
                }
                // Always ensure radius-1 neighbors around every Visited cell (and current cell) are revealed
                EnsureRadius1AroundAllVisited();
            }
            else
            {
                ulong seed = overrideSeed ?? GenerateDefaultSeed();
                World = WorldGenerator64.Generate(seed);
                Meta = new WorldMetaSave
                {
                    Seed = seed,
                    WorldTimeSec = 8.0 * 3600.0,
                    LastBotSimTimeSec = 8.0 * 3600.0,
                    LastEventSimTimeSec = 8.0 * 3600.0,
                    PlayerCell = World.HomeCell,
                    Bots = World.InitialBots
                };
                EnterCellInternal(World.HomeCell, emitToast: false);
                SaveMeta();
            }
        }

        private static ulong GenerateDefaultSeed()
        {
            long ticks = DateTime.UtcNow.Ticks;
            return (ulong)(ticks ^ (ticks >> 23) ^ 0x517CC1B727220A95L);
        }

        public void SaveMeta() => Store.SaveWorldMeta(Meta);

        public CellSaveEnvelope LoadActiveCellEnvelope()
        {
            return Store.LoadOrCreateCell(ActiveBlueprint, Meta.WorldTimeSec);
        }

        public CellSaveEnvelope EnterCell(GridCoord target)
        {
            CellSaveEnvelope env = EnterCellInternal(target, emitToast: true, persistNow: true);
            SaveMeta();
            ActiveCellChanged?.Invoke(target);
            return env;
        }

        public void EnterCellInMemoryOnly(GridCoord target)
        {
            EnterCellInternal(target, emitToast: true, persistNow: false);
            ActiveCellChanged?.Invoke(target);
        }

        public void PersistCellVisitAndMeta(GridCoord cellCoord)
        {
            if (!cellCoord.IsValid) return;
            CellBlueprint bp = World.GetCell(cellCoord);
            CellSaveEnvelope env = Store.LoadOrCreateCell(bp, Meta.WorldTimeSec);
            env.LastVisitedWorldTimeSec = Meta.WorldTimeSec;
            Store.SaveCell(env);
            SaveMeta();
        }

        private CellSaveEnvelope EnterCellInternal(GridCoord target, bool emitToast, bool persistNow = true)
        {
            Meta.PlayerCell = target;
            CellBlueprint bp = World.GetCell(target);
            int idx = target.ToIndex();
            bool wasVisited = (FogState)Meta.Fog[idx] == FogState.Visited;
            Meta.Fog[idx] = (byte)FogState.Visited;
            RevealRadius1Around(target);

            // Mark linked 2x2 POI footprint as discovered and emit toast
            if (bp.Poi != PoiType.None && bp.Poi != PoiType.Home && bp.Poi != PoiType.BotBase)
            {
                PoiRecord poi = FindPoiAtCell(bp);
                if (poi != null && Meta.DiscoveredPoiIds.Add(poi.Id))
                {
                    for (int dy = 0; dy < poi.FootprintSize; dy++)
                    {
                        for (int dx = 0; dx < poi.FootprintSize; dx++)
                        {
                            GridCoord fc = new GridCoord(poi.Anchor.X + dx, poi.Anchor.Y + dy);
                            if (fc.IsValid && (FogState)Meta.Fog[fc.ToIndex()] < FogState.Scouted)
                            {
                                Meta.Fog[fc.ToIndex()] = (byte)FogState.Scouted;
                            }
                        }
                    }
                    RadioBearingService.MarkTargetDiscovered(Meta, poi.Id);
                    if (emitToast)
                    {
                        EmitNotification($"Обнаружен объект: {poi.NameRu} {poi.Anchor}");
                    }
                }
            }
            else if (bp.Poi == PoiType.BotBase && !string.IsNullOrEmpty(bp.BotOwnerId))
            {
                if (Meta.DiscoveredBotIds.Add(bp.BotOwnerId))
                {
                    RadioBearingService.MarkTargetDiscovered(Meta, bp.BotOwnerId);
                    if (emitToast)
                    {
                        EmitNotification($"Найдена база выжившего: {bp.PoiNameRu} {target}");
                    }
                }
            }

            // If stepping onto a Watchtower cell for the first time, hint how to unlock or auto-unlock East when cleared
            if (!wasVisited && bp.IsWatchtowerPass && !Meta.UnlockedPasses.Contains(bp.PassId) && emitToast)
            {
                BarrierPassRecord pass = World.FindPassById(bp.PassId);
                if (pass != null)
                {
                    EmitNotification($"{pass.NameRu} {target}: {pass.RequirementLabelRu}");
                }
            }

            if (!persistNow)
            {
                return null;
            }

            CellSaveEnvelope env = Store.LoadOrCreateCell(bp, Meta.WorldTimeSec);
            env.LastVisitedWorldTimeSec = Meta.WorldTimeSec;
            Store.SaveCell(env);
            return env;
        }

        public bool TryStepBorder(GridDirection dir, TravelCapabilities caps, out GridCoord nextCell, out string blockedReasonRu)
        {
            nextCell = Meta.PlayerCell.Step(dir);
            if (!GridPathfinder.CanEnterCell(World, Meta, nextCell, caps, out blockedReasonRu))
            {
                EmitNotification(blockedReasonRu);
                return false;
            }
            EnterCell(nextCell);
            return true;
        }

        public FastTravelPlan PlanFastTravel(GridCoord target, TravelCapabilities caps)
        {
            return GridPathfinder.FindPath(World, Meta, Meta.PlayerCell, target, caps);
        }

        public bool TryExecuteFastTravel(
            GridCoord target, bool useChopper, TravelCapabilities caps, int playerLevel, bool playerHasRadio,
            out FastTravelPlan plan, out string failReasonRu)
        {
            failReasonRu = null;
            plan = GridPathfinder.FindPath(World, Meta, Meta.PlayerCell, target, caps);
            if (!plan.Reachable)
            {
                failReasonRu = plan.BlockedReasonRu ?? "Маршрут недоступен";
                return false;
            }

            if (useChopper)
            {
                if (caps == null || !caps.HasChopper)
                {
                    failReasonRu = "Нужен собранный Чоппер";
                    return false;
                }
                if (caps.AvailableFuel < plan.ChopperFuelCost)
                {
                    failReasonRu = $"Недостаточно топлива ({caps.AvailableFuel}/{plan.ChopperFuelCost})";
                    return false;
                }
                AdvanceWorldTime(plan.ChopperSimTimeSec, playerLevel, caps.HasChopper, playerHasRadio, caps.HasBoat, caps.HasAtv);
            }
            else
            {
                if (caps != null && caps.AvailableEnergy < plan.RunEnergyCost)
                {
                    failReasonRu = $"Недостаточно энергии ({caps.AvailableEnergy}/{plan.RunEnergyCost})";
                    return false;
                }
                AdvanceWorldTime(plan.RunSimTimeSec, playerLevel, caps != null && caps.HasChopper, playerHasRadio, caps != null && caps.HasBoat, caps != null && caps.HasAtv);
            }

            EnterCell(target);
            return true;
        }

        public void RevealRadius1Around(GridCoord center)
        {
            if (Meta?.Fog == null || !center.IsValid) return;
            for (int dy = -1; dy <= 1; dy++)
            {
                for (int dx = -1; dx <= 1; dx++)
                {
                    GridCoord nb = new GridCoord(center.X + dx, center.Y + dy);
                    if (!nb.IsValid) continue;
                    int idx = nb.ToIndex();
                    if ((FogState)Meta.Fog[idx] < FogState.Scouted)
                    {
                        Meta.Fog[idx] = (byte)FogState.Scouted;
                    }
                }
            }
        }

        public void EnsureRadius1AroundAllVisited()
        {
            if (Meta?.Fog == null) return;
            List<GridCoord> visited = new List<GridCoord>();
            for (int i = 0; i < Meta.Fog.Length; i++)
            {
                if ((FogState)Meta.Fog[i] == FogState.Visited)
                {
                    visited.Add(GridCoord.FromIndex(i));
                }
            }
            for (int i = 0; i < visited.Count; i++)
            {
                RevealRadius1Around(visited[i]);
            }
            RevealRadius1Around(Meta.PlayerCell);
        }

        public void CompleteMapTravel(GridCoord target, double simTimeSec, int playerLevel, bool hasChopper, bool hasRadio, bool hasBoat = false, bool hasAtv = false)
        {
            if (simTimeSec > 0.0)
            {
                AdvanceWorldTime(simTimeSec, playerLevel, hasChopper, hasRadio, hasBoat, hasAtv);
            }
            EnterCell(target);
        }

        public bool UnlockWatchtowerPass(string passId)
        {
            BarrierPassRecord pass = World.FindPassById(passId);
            if (pass == null) return false;
            bool added = Meta.UnlockedPasses.Add(passId);
            // Reveal scout radius R around the Watchtower
            for (int dy = -pass.ScoutRadius; dy <= pass.ScoutRadius; dy++)
            {
                for (int dx = -pass.ScoutRadius; dx <= pass.ScoutRadius; dx++)
                {
                    GridCoord gc = new GridCoord(pass.Coord.X + dx, pass.Coord.Y + dy);
                    if (!gc.IsValid) continue;
                    int idx = gc.ToIndex();
                    if ((FogState)Meta.Fog[idx] < FogState.Scouted)
                    {
                        Meta.Fog[idx] = (byte)FogState.Scouted;
                    }
                }
            }
            if (added)
            {
                EmitNotification($"Открыт проход: {pass.NameRu} — регион доступен!");
                SaveMeta();
            }
            return added;
        }

        public RadioBearingRecord TriggerRadioScan(bool bypassCooldown, out string messageRu)
        {
            RadioBearingRecord rec = RadioBearingService.ScanNearestUndiscovered(World, Meta, Meta.PlayerCell, bypassCooldown, out messageRu);
            if (!string.IsNullOrEmpty(messageRu))
            {
                EmitNotification(messageRu);
            }
            if (rec != null) SaveMeta();
            return rec;
        }

        public void UpdatePlayerBuildingsInCell(GridCoord cell, CellBuildingSummary summary, List<BotItemStack> storedLoot = null)
        {
            CellBlueprint bp = World.GetCell(cell);
            CellSaveEnvelope env = Store.LoadOrCreateCell(bp, Meta.WorldTimeSec);
            env.BuildingSummary = summary ?? new CellBuildingSummary();
            env.HasPlayerBuildings = env.BuildingSummary.HasAnyPlayerBuilding || bp.Poi == PoiType.Home;
            if (storedLoot != null)
            {
                env.StoredLoot = storedLoot;
            }
            if (env.HasPlayerBuildings && cell != World.HomeCell)
            {
                Meta.PlayerOutpostCellIndices.Add(cell.ToIndex());
            }
            else if (!env.HasPlayerBuildings)
            {
                Meta.PlayerOutpostCellIndices.Remove(cell.ToIndex());
            }
            Store.SaveCell(env);
            SaveMeta();
        }

        public void AdvanceWorldTime(double deltaSimSec, int playerLevel, bool hasChopper, bool hasRadio)
        {
            AdvanceWorldTime(deltaSimSec, playerLevel, hasChopper, hasRadio, hasBoat: false, hasAtv: false);
        }

        public void AdvanceWorldTime(double deltaSimSec, int playerLevel, bool hasChopper, bool hasRadio, bool hasBoat, bool hasAtv)
        {
            if (deltaSimSec <= 0.0) return;
            Meta.WorldTimeSec += deltaSimSec;
            DynamicEventService.TickEvents(World, Meta, playerLevel, hasChopper, hasBoat, hasAtv, EmitNotification);
            BotSimService.AdvanceSimulation(World, Meta, Store, playerLevel, hasRadio, EmitNotification, r => LiveRaidArrived?.Invoke(r));
            SaveMeta();
        }

        public string FormatWorldClockRu()
        {
            int day = (int)Math.Floor(Meta.WorldTimeSec / 86400.0) + 1;
            double daySec = Meta.WorldTimeSec % 86400.0;
            int hours = (int)(daySec / 3600.0);
            int mins = (int)((daySec % 3600.0) / 60.0);
            return $"День {day}, {hours:D2}:{mins:D2}";
        }

        public int CountVisitedCells()
        {
            int count = 0;
            for (int i = 0; i < Meta.Fog.Length; i++)
            {
                if ((FogState)Meta.Fog[i] == FogState.Visited) count++;
            }
            return count;
        }

        private PoiRecord FindPoiAtCell(CellBlueprint bp)
        {
            for (int i = 0; i < World.Pois.Count; i++)
            {
                PoiRecord p = World.Pois[i];
                if (p.Anchor == bp.PoiAnchor && p.Type == bp.Poi) return p;
            }
            return null;
        }

        public void EmitNotification(string msg)
        {
            if (string.IsNullOrEmpty(msg)) return;
            PendingNotifications.Enqueue(msg);
            NotificationEmitted?.Invoke(msg);
        }
    }
}
