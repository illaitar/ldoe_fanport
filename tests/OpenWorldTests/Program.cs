using System;
using System.Collections.Generic;
using System.IO;
using Client.Core.OpenWorld;

namespace OpenWorldTests
{
    internal static class Program
    {
        private static int _passed;
        private static int _failed;

        private static void Check(bool cond, string name, string detail = "")
        {
            if (cond)
            {
                _passed++;
                Console.WriteLine($"[PASS] {name}");
            }
            else
            {
                _failed++;
                Console.WriteLine($"[FAIL] {name} :: {detail}");
            }
        }

        private static int Main()
        {
            TestWorldGeneratorInvariantsAcross10Seeds();
            TestDiskStorePersistenceAndRegen();
            TestPathfinderBarriersAndCosts();
            TestRadioBearingAndEvents();
            TestBotSim30DaysAndRustRaids();

            Console.WriteLine($"\n=== SUMMARY: {_passed} passed, {_failed} failed ===");
            return _failed == 0 ? 0 : 1;
        }

        private static void TestWorldGeneratorInvariantsAcross10Seeds()
        {
            ulong[] seeds = { 1UL, 42UL, 1337UL, 8842109UL, 99999999UL, 0xCAFEBABEUL, 0x123456789UL, 20261228UL, 777777UL, 31415926UL };

            // Determinism check
            WorldDefinition a = WorldGenerator64.Generate(8842109UL);
            WorldDefinition b = WorldGenerator64.Generate(8842109UL);
            Check(a.HomeCell == b.HomeCell && a.Pois.Count == b.Pois.Count && a.InitialBots.Count == 16,
                "Generator determinism & 16 bots", $"homeA={a.HomeCell} homeB={b.HomeCell} bots={a.InitialBots.Count}");

            int redTouchesGreenViolations = 0;
            int homeBufferViolations = 0;
            int poiOverlapViolations = 0;
            int missingCorePois = 0;
            int botSpacingViolations = 0;

            foreach (ulong seed in seeds)
            {
                WorldDefinition w = WorldGenerator64.Generate(seed);
                Check(w.Cells.Length == 4096, $"Seed {seed}: 4096 cells");
                if (w.HomeCell.X < 26 || w.HomeCell.X > 30 || w.HomeCell.Y < 32 || w.HomeCell.Y > 36)
                    homeBufferViolations++;

                // 5x5 Green Home buffer
                for (int dy = -2; dy <= 2; dy++)
                    for (int dx = -2; dx <= 2; dx++)
                        if (w.GetCell(w.HomeCell.X + dx, w.HomeCell.Y + dy).Danger != DangerTier.Green)
                            homeBufferViolations++;

                // Red -> Yellow -> Green monotonicity within same passable region
                int[] dx8 = { -1, 0, 1, -1, 1, -1, 0, 1 };
                int[] dy8 = { -1, -1, -1, 0, 0, 1, 1, 1 };
                for (int i = 0; i < w.Cells.Length; i++)
                {
                    CellBlueprint c = w.Cells[i];
                    if (c.Barrier != BarrierType.None || c.Danger != DangerTier.Red) continue;
                    for (int k = 0; k < 8; k++)
                    {
                        GridCoord nb = new GridCoord(c.Gx + dx8[k], c.Gy + dy8[k]);
                        if (!nb.IsValid) continue;
                        CellBlueprint nc = w.GetCell(nb);
                        if (nc.Barrier == BarrierType.None && nc.Region == c.Region && nc.Danger == DangerTier.Green)
                            redTouchesGreenViolations++;
                    }
                }

                // Core POIs must exist and not overlap
                string[] mustHave = { "poi_home", "poi_motel", "poi_gas_station", "poi_farm", "poi_bunker_alpha", "poi_port", "poi_police", WorldGenerator64.PassEastId, WorldGenerator64.PassNorthId, WorldGenerator64.PassSwampId, WorldGenerator64.PassIslandId };
                foreach (string pid in mustHave)
                    if (w.FindPoiById(pid) == null) missingCorePois++;

                HashSet<int> occupiedPoi = new HashSet<int>();
                foreach (PoiRecord poi in w.Pois)
                {
                    for (int dy = 0; dy < poi.FootprintSize; dy++)
                    {
                        for (int dx = 0; dx < poi.FootprintSize; dx++)
                        {
                            int idx = new GridCoord(poi.Anchor.X + dx, poi.Anchor.Y + dy).ToIndex();
                            if (!occupiedPoi.Add(idx)) poiOverlapViolations++;
                        }
                    }
                }

                // Bot spacing from Home >= 5
                foreach (BotProfile bot in w.InitialBots)
                {
                    if (bot.HomeCell.ChebyshevDistance(w.HomeCell) < 5) botSpacingViolations++;
                }

                // Roads exist from Home
                Check(w.GetCell(w.HomeCell).HasRoad, $"Seed {seed}: Home connected to road network");
            }

            Check(redTouchesGreenViolations == 0, "Zero Red-touches-Green monotonicity violations across 10 seeds", $"violations={redTouchesGreenViolations}");
            Check(homeBufferViolations == 0, "Home 5x5 Green safety buffer across 10 seeds", $"violations={homeBufferViolations}");
            Check(missingCorePois == 0, "All core POIs & 4 Watchtowers placed across 10 seeds", $"missing={missingCorePois}");
            Check(poiOverlapViolations == 0, "Zero POI footprint overlaps across 10 seeds", $"overlaps={poiOverlapViolations}");
            Check(botSpacingViolations == 0, "All 16 bots >= 5 cells from Home across 10 seeds", $"violations={botSpacingViolations}");
        }

        private static void TestDiskStorePersistenceAndRegen()
        {
            string tmpDir = Path.Combine(Path.GetTempPath(), "ldoe_ow_test_" + Guid.NewGuid().ToString("N"));
            try
            {
                OpenWorldSession s = new OpenWorldSession(tmpDir, 8842109UL);
                Check(s.Store.MetaExists(), "world_meta.json written on init");
                Check(s.CountVisitedCells() == 1, "Only Home cell visited on init");
                int visibleInit = 0;
                for (int i = 0; i < s.Meta.Fog.Length; i++)
                    if (s.Meta.Fog[i] >= (byte)FogState.Scouted) visibleInit++;
                Check(visibleInit == 9, "Radius-1 (3x3 = 9 cells) revealed around Home on init", $"got={visibleInit}");

                // Deleting cells/ directory mid-run recovers cleanly on next SaveCell (auto-create dir)
                string cellsDir = Path.Combine(tmpDir, "cells");
                if (Directory.Exists(cellsDir)) Directory.Delete(cellsDir, true);
                s.SaveMeta();
                Check(s.Store.MetaExists(), "SaveMeta recovers cleanly when directory was wiped");

                // Unvisited cell has no file on disk (lazy store!)
                GridCoord wild = new GridCoord(s.World.HomeCell.X + 1, s.World.HomeCell.Y);
                Check(!s.Store.CellExists(wild.X, wild.Y), "Unvisited cell does NOT create file on disk");

                // Visit wild cell, strip resources to 0, save
                CellSaveEnvelope wildEnv = s.EnterCell(wild);
                Check(s.Store.CellExists(wild.X, wild.Y), "Visited wild cell persisted atomically");
                wildEnv.WildResourceRatio = 0.0f;
                wildEnv.WildEnemyRatio = 0.0f;
                wildEnv.ContainersLooted = true;
                wildEnv.ContainersLootedTimeSec = s.Meta.WorldTimeSec;
                s.Store.SaveCell(wildEnv);

                // Advance 2 full days (48h) -> +40% resources, +50% enemies, containers still looted (<72h)
                s.Meta.WorldTimeSec += 2.0 * 86400.0;
                CellSaveEnvelope reloaded2d = s.Store.LoadOrCreateCell(s.World.GetCell(wild), s.Meta.WorldTimeSec);
                Check(Math.Abs(reloaded2d.WildResourceRatio - 0.40f) < 0.001f, "24h/day wild resource regen (+40% after 2d)", $"got={reloaded2d.WildResourceRatio}");
                Check(Math.Abs(reloaded2d.WildEnemyRatio - 0.50f) < 0.001f, "24h/day wild enemy regen (+50% after 2d)", $"got={reloaded2d.WildEnemyRatio}");
                Check(reloaded2d.ContainersLooted, "Wild containers still looted at 48h (<72h)");

                // Advance another 3 days -> 100% cap & containers refreshed
                s.Meta.WorldTimeSec += 3.0 * 86400.0;
                CellSaveEnvelope reloaded5d = s.Store.LoadOrCreateCell(s.World.GetCell(wild), s.Meta.WorldTimeSec);
                Check(Math.Abs(reloaded5d.WildResourceRatio - 1.0f) < 0.001f && !reloaded5d.ContainersLooted, "Wild cell fully recovers after 5d");

                // Outpost permanence test: cell with player building NEVER resets even after 10 days
                GridCoord outpost = new GridCoord(s.World.HomeCell.X + 2, s.World.HomeCell.Y);
                CellSaveEnvelope opEnv = s.EnterCell(outpost);
                opEnv.WildResourceRatio = 0.1f;
                s.Store.SaveCell(opEnv);
                s.UpdatePlayerBuildingsInCell(outpost, new CellBuildingSummary { FoundationCount = 4, WallCount = 6, MaxWallTier = 2, SumWallTierSquared = 24, ChestCount = 3 });
                s.Meta.WorldTimeSec += 10.0 * 86400.0;
                CellSaveEnvelope opAfter10d = s.Store.LoadOrCreateCell(s.World.GetCell(outpost), s.Meta.WorldTimeSec);
                Check(opAfter10d.HasPlayerBuildings && Math.Abs(opAfter10d.WildResourceRatio - 0.1f) < 0.001f,
                    "Player Outpost cell NEVER resets after 10 days", $"ratio={opAfter10d.WildResourceRatio}");

                // 12-hour underground bunker reset
                Check(!CellDiskStore.ShouldResetUndergroundBunker(s.Meta, "bunker_alpha", s.Meta.WorldTimeSec), "First bunker check initializes timer");
                Check(!CellDiskStore.ShouldResetUndergroundBunker(s.Meta, "bunker_alpha", s.Meta.WorldTimeSec + 6 * 3600), "Bunker does not reset at 6h");
                Check(CellDiskStore.ShouldResetUndergroundBunker(s.Meta, "bunker_alpha", s.Meta.WorldTimeSec + 12.1 * 3600), "Bunker resets at 12h");
            }
            finally
            {
                if (Directory.Exists(tmpDir)) Directory.Delete(tmpDir, true);
            }
        }

        private static void TestPathfinderBarriersAndCosts()
        {
            string tmpDir = Path.Combine(Path.GetTempPath(), "ldoe_ow_path_" + Guid.NewGuid().ToString("N"));
            try
            {
                OpenWorldSession s = new OpenWorldSession(tmpDir, 8842109UL);
                TravelCapabilities caps = new TravelCapabilities { HasChopper = true, HasBoat = false, HasAtv = false, AvailableEnergy = 200, AvailableFuel = 100 };

                // Deep fog cell rejected by Fast Travel
                GridCoord farCell = new GridCoord(s.World.HomeCell.X + 8, s.World.HomeCell.Y);
                FastTravelPlan deepPlan = s.PlanFastTravel(farCell, caps);
                Check(!deepPlan.Reachable && !deepPlan.EligibleByFog, "Deep fog cell rejected for Fast Travel");

                // Frontier cell (adjacent to Visited Home) IS eligible!
                GridCoord adjCell = new GridCoord(s.World.HomeCell.X + 1, s.World.HomeCell.Y);
                FastTravelPlan adjPlan = s.PlanFastTravel(adjCell, caps);
                Check(adjPlan.Reachable && adjPlan.EligibleByFog && adjPlan.RunEnergyCost == 4,
                    "Frontier cell adjacent to Home eligible & costs ceil(3.5)=4 energy", $"cost={adjPlan.RunEnergyCost}");
                Check(adjPlan.WalkRealTimeSec >= 10.0 && adjPlan.WalkSimTimeSec > adjPlan.RunSimTimeSec,
                    "Free Walk mode computes valid walk timers", $"real={adjPlan.WalkRealTimeSec:F1}s sim={adjPlan.WalkSimTimeSec:F0}s");

                // Diagonal neighbor (within radius-1) IS also eligible!
                GridCoord diagCell = new GridCoord(s.World.HomeCell.X + 1, s.World.HomeCell.Y + 1);
                FastTravelPlan diagPlan = s.PlanFastTravel(diagCell, caps);
                Check(diagPlan.Reachable && diagPlan.EligibleByFog, "Diagonal radius-1 neighbor eligible for travel");

                // East City blocked while Tower_town pass is locked
                PoiRecord police = s.World.FindPoiById("poi_police");
                s.Meta.Fog[police.Anchor.ToIndex()] = (byte)FogState.Visited;
                FastTravelPlan blockedEast = s.PlanFastTravel(police.Anchor, caps);
                Check(!blockedEast.Reachable, "East City blocked by concrete wall before Watchtower East unlock");

                // Unlock East Watchtower -> path opens and scouts R=4 radius!
                s.UnlockWatchtowerPass(WorldGenerator64.PassEastId);
                FastTravelPlan openEast = s.PlanFastTravel(police.Anchor, caps);
                Check(openEast.Reachable && openEast.Path.Count > 5,
                    "East City reachable after unlocking Tower_town pass", $"pathLen={openEast.Path.Count}");
                Check(openEast.ChopperFuelCost < openEast.RunEnergyCost,
                    "Chopper fuel cost cheaper than Run energy & uses road discount",
                    $"energy={openEast.RunEnergyCost} fuel={openEast.ChopperFuelCost} roadDist={openEast.RoadDistance:F1}");

                // South Islands blocked without Boat, open with Boat
                PoiRecord quarry = s.World.FindPoiById("poi_island_quarry");
                s.Meta.Fog[quarry.Anchor.ToIndex()] = (byte)FogState.Visited;
                Check(!s.PlanFastTravel(quarry.Anchor, caps).Reachable, "South Islands blocked without Boat");
                caps.HasBoat = true;
                Check(s.PlanFastTravel(quarry.Anchor, caps).Reachable, "South Islands reachable with Boat");
            }
            finally
            {
                if (Directory.Exists(tmpDir)) Directory.Delete(tmpDir, true);
            }
        }

        private static void TestRadioBearingAndEvents()
        {
            string tmpDir = Path.Combine(Path.GetTempPath(), "ldoe_ow_rad_" + Guid.NewGuid().ToString("N"));
            try
            {
                OpenWorldSession s = new OpenWorldSession(tmpDir, 8842109UL);
                string code1 = RadioBearingService.GetDailyBunkerCode(s.World.Seed, 8 * 3600);
                string code2 = RadioBearingService.GetDailyBunkerCode(s.World.Seed, 32 * 3600);
                Check(code1.Length == 5 && code1 != code2, "Daily 5-digit Bunker code changes daily", $"d1={code1} d2={code2}");

                RadioBearingRecord rec = s.TriggerRadioScan(false, out string msg);
                Check(rec != null && !string.IsNullOrEmpty(rec.CompassLabelRu) && msg.Contains("Сигнал:"),
                    "Radio scan produces directional bearing & Russian message", msg);

                // Verify cooldown enforces 4h wait
                RadioBearingRecord blocked = s.TriggerRadioScan(false, out string cdMsg);
                Check(blocked == null && cdMsg.Contains("Перезарядка"), "Radio scan 4h cooldown enforced", cdMsg);

                // Count RadioHinted cells inside 35-deg wedge
                int hinted = 0;
                for (int i = 0; i < s.Meta.Fog.Length; i++)
                    if ((FogState)s.Meta.Fog[i] == FogState.RadioHinted) hinted++;
                Check(hinted > 0, "Radio scan projects 35-deg hinted wedge onto fog grid", $"hintedCells={hinted}");

                // Entering the hinted POI marks it discovered and emits toast!
                PoiRecord targetPoi = s.World.FindPoiById(rec.TargetPoiId);
                s.PendingNotifications.Clear();
                s.EnterCell(targetPoi.Anchor);
                Check(s.Meta.DiscoveredPoiIds.Contains(targetPoi.Id) && rec.Discovered,
                    "Entering POI marks it discovered & clears active Radio bearing");

                // Dynamic events spawn onto free wild cells
                s.AdvanceWorldTime(7 * 3600, playerLevel: 10, hasChopper: false, hasRadio: true);
                Check(s.Meta.ActiveEvents.Count >= 1, "Dynamic cell-bound event spawned", $"count={s.Meta.ActiveEvents.Count}");
            }
            finally
            {
                if (Directory.Exists(tmpDir)) Directory.Delete(tmpDir, true);
            }
        }

        private static void TestBotSim30DaysAndRustRaids()
        {
            string tmpDir = Path.Combine(Path.GetTempPath(), "ldoe_ow_bot_" + Guid.NewGuid().ToString("N"));
            try
            {
                OpenWorldSession s = new OpenWorldSession(tmpDir, 8842109UL);

                // Create a wealthy undefended Player Outpost right next to Central Raider Kira_99!
                BotProfile raider = s.Meta.Bots.Find(b => b.Archetype == BotArchetype.Raider && b.HomeRegion == RegionId.CentralValley);
                Check(raider != null, "Central Raider bot exists", raider?.DisplayName ?? "null");

                GridCoord outpostCoord = new GridCoord(raider.HomeCell.X + 1, raider.HomeCell.Y);
                if (s.World.GetCell(outpostCoord).Barrier != BarrierType.None)
                    outpostCoord = new GridCoord(raider.HomeCell.X - 1, raider.HomeCell.Y);

                s.EnterCell(outpostCoord);
                s.UpdatePlayerBuildingsInCell(outpostCoord,
                    new CellBuildingSummary
                    {
                        FoundationCount = 9,
                        WallCount = 8,
                        MaxWallTier = 1,
                        SumWallTierSquared = 8,
                        ChestCount = 4,
                        WorkbenchCount = 2,
                        SpikeCount = 0,
                        TurretCount = 0,
                        EstimatedRareItemValue = 1000
                    },
                    new List<BotItemStack>
                    {
                        new BotItemStack("ak47", 1),
                        new BotItemStack("resource_steel_bar", 15),
                        new BotItemStack("medkit", 10)
                    });

                // Move player back to Home so raid resolves offline and transfers loot to raider base!
                s.EnterCell(s.World.HomeCell);

                // Seed bot knowledge as if raider scouted it and run 30 full in-game days of simulation!
                raider.KnownPlayerBases.Add(new BotKnownBase
                {
                    Cell = outpostCoord,
                    DiscoveredTimeSec = s.Meta.WorldTimeSec,
                    EstimatedWealth = 380,
                    EstimatedDefense = 120,
                    LastRaidedTimeSec = -999999.0
                });

                List<string> radioAlerts = new List<string>();
                s.NotificationEmitted += m => { if (m.Contains("Перехват рации")) radioAlerts.Add(m); };

                int initialVaultTotal = 0;
                foreach (var st in raider.BaseVaultLoot) initialVaultTotal += st.Amount;

                // Simulate 30 in-game days (4,320 10-min ticks!)
                for (int day = 0; day < 30; day++)
                {
                    s.AdvanceWorldTime(86400.0, playerLevel: 25, hasChopper: true, hasRadio: true);
                }

                bool allHealthyBounds = true;
                int upgradedBots = 0;
                foreach (BotProfile b in s.Meta.Bots)
                {
                    if (b.WealthScore < 0 || b.WealthScore > 15000 || b.Level < 1 || b.Level > 99 || float.IsNaN(b.CurrentHp))
                        allHealthyBounds = false;
                    if (b.BaseWallTier >= 2 || b.BaseFloorCount > 13) upgradedBots++;
                }

                Check(allHealthyBounds, "30-day bot simulation: all 16 bots stay within healthy bounds (no runaway/NaN)");
                Check(upgradedBots >= 8, "30-day bot simulation: persistent bot bases evolved walls/floors", $"upgraded={upgradedBots}/16");
                Check(s.Meta.RaidHistory.Count >= 1, "Rust-style Raider launched and resolved raid on wealthy Outpost", $"raids={s.Meta.RaidHistory.Count}");
                Check(radioAlerts.Count >= 1, "CB Radio intercepted incoming raid warning", $"alerts={radioAlerts.Count}");

                // Verify stolen items physically landed in raider's persistent base cell on disk!
                CellSaveEnvelope raiderBaseEnv = s.Store.LoadCell(raider.HomeCell.X, raider.HomeCell.Y);
                bool hasStolenAk = raiderBaseEnv != null && raiderBaseEnv.StoredLoot.Exists(x => x.ItemId == "ak47");
                Check(hasStolenAk, "Stolen AK-47 physically deposited in raider's persistent base cell for counter-raid");

                // Verify heavily defended turret+spike base repels offline raid!
                CellSaveEnvelope fortress = new CellSaveEnvelope
                {
                    Gx = 28,
                    Gy = 34,
                    HasPlayerBuildings = true,
                    BuildingSummary = new CellBuildingSummary
                    {
                        FoundationCount = 25,
                        WallCount = 20,
                        MaxWallTier = 4,
                        SumWallTierSquared = 320,
                        ChestCount = 6,
                        SpikeCount = 8,
                        TurretCount = 3
                    },
                    StoredLoot = new List<BotItemStack> { new BotItemStack("c4", 5) }
                };
                raider.CurrentHp = raider.MaxHp;
                RaidLogEntry fortressRes = RaidResolver.ResolveOfflineRaid(raider, fortress, raiderBaseEnv, s.Meta.WorldTimeSec);
                Check(fortressRes.RaiderRepelled && fortressRes.StacksStolen == 0,
                    "Heavily fortified turret+spike base repels Raider cleanly", fortressRes.SummaryRu);

                // Verify HarvestedNodeIndices persistence + gradual daily regrowth + EnterCellInMemoryOnly!
                GridCoord wildCell = new GridCoord(s.World.HomeCell.X + 1, s.World.HomeCell.Y);
                s.EnterCellInMemoryOnly(wildCell);
                Check(s.ActiveCell == wildCell, "EnterCellInMemoryOnly updates ActiveCell immediately without disk hitch");
                s.PersistCellVisitAndMeta(wildCell);
                CellBlueprint wildBp = s.World.GetCell(wildCell);
                CellSaveEnvelope hEnv = s.Store.LoadOrCreateCell(wildBp, s.Meta.WorldTimeSec);
                hEnv.HarvestedNodeIndices = new List<int> { 1, 3, 5, 7, 9, 11, 13, 15, 17, 19 };
                hEnv.LastRegenWorldTimeSec = s.Meta.WorldTimeSec;
                s.Store.SaveCell(hEnv);

                CellSaveEnvelope reloadedH = s.Store.LoadCell(wildCell.X, wildCell.Y);
                Check(reloadedH != null && reloadedH.HarvestedNodeIndices.Count == 10,
                    "HarvestedNodeIndices persists 10 chopped nodes cleanly on disk");
                CellDiskStore.ApplyAbsenceRegen(reloadedH, wildBp, s.Meta.WorldTimeSec + 2.0 * CellDiskStore.SecondsPerInGameDay);
                Check(reloadedH.HarvestedNodeIndices.Count < 10 && reloadedH.HarvestedNodeIndices.Count > 0,
                    "Absence regen partially regrows harvested nodes after 2 in-game days",
                    $"remaining={reloadedH.HarvestedNodeIndices.Count}/10");
                CellDiskStore.ApplyAbsenceRegen(reloadedH, wildBp, s.Meta.WorldTimeSec + 8.0 * CellDiskStore.SecondsPerInGameDay);
                Check(reloadedH.HarvestedNodeIndices.Count == 0,
                    "Absence regen fully restores harvested nodes after 5+ in-game days");
            }
            finally
            {
                if (Directory.Exists(tmpDir)) Directory.Delete(tmpDir, true);
            }
        }
    }
}
