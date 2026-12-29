using System;
using System.Collections.Generic;

namespace Client.Core.OpenWorld
{
    public static class BotSimService
    {
        public const double TickIntervalSec = 600.0; // 10 in-game minutes
        public const double StarterGracePeriodSec = 3.0 * 86400.0; // 3 in-game days
        public const double RaidCooldownPerBaseSec = 3.0 * 86400.0;
        public const double BotRespawnDelaySec = 48.0 * 3600.0;
        public const double BotStepIntervalSec = 1200.0; // 20 in-game minutes per grid cell
        public const int MaxCatchupTicksPerCall = 4500; // Up to 31 in-game days in one batch

        public static void AdvanceSimulation(
            WorldDefinition world,
            WorldMetaSave meta,
            CellDiskStore store,
            int playerLevel,
            bool playerHasRadio,
            Action<string> onNotify,
            Action<RaidWarningRecord> onLiveRaidArrival)
        {
            if (world == null || meta == null || store == null) return;
            if (meta.WorldTimeSec <= meta.LastBotSimTimeSec) return;

            int ticks = 0;
            while (meta.LastBotSimTimeSec + TickIntervalSec <= meta.WorldTimeSec && ticks < MaxCatchupTicksPerCall)
            {
                meta.LastBotSimTimeSec += TickIntervalSec;
                ticks++;
                StepAllBots(world, meta, store, meta.LastBotSimTimeSec, playerLevel, playerHasRadio, onNotify, onLiveRaidArrival);
            }
        }

        public static List<BotProfile> GetAliveBotsInCell(WorldMetaSave meta, GridCoord cell)
        {
            List<BotProfile> list = new List<BotProfile>();
            if (meta == null) return list;
            for (int i = 0; i < meta.Bots.Count; i++)
            {
                BotProfile b = meta.Bots[i];
                if (b.CurrentCell == cell && b.IsAlive(meta.WorldTimeSec))
                {
                    list.Add(b);
                }
            }
            return list;
        }

        public static void OnBotKilledByPlayer(WorldMetaSave meta, string botId)
        {
            BotProfile bot = FindBot(meta, botId);
            if (bot == null) return;
            bot.CurrentHp = 0f;
            bot.RespawnReadyTimeSec = meta.WorldTimeSec + BotRespawnDelaySec;
            bot.CurrentGoal = BotGoal.Recovering;
            bot.CarriedLoot.Clear();
            bot.GrudgeAgainstPlayer = Math.Min(5, bot.GrudgeAgainstPlayer + 2);
            bot.CurrentCell = bot.HomeCell;
            bot.TargetCell = bot.HomeCell;
        }

        public static void OnBotFledToNeighbor(WorldDefinition world, WorldMetaSave meta, string botId, GridDirection fleeDir)
        {
            BotProfile bot = FindBot(meta, botId);
            if (bot == null) return;
            GridCoord next = bot.CurrentCell.Step(fleeDir);
            if (next.IsValid && world.GetCell(next).Barrier == BarrierType.None)
            {
                bot.CurrentCell = next;
            }
            bot.CurrentGoal = BotGoal.ReturnHome;
            bot.TargetCell = bot.HomeCell;
            bot.GrudgeAgainstPlayer = Math.Min(5, bot.GrudgeAgainstPlayer + 1);
        }

        public static BotProfile FindBot(WorldMetaSave meta, string botId)
        {
            if (meta == null || string.IsNullOrEmpty(botId)) return null;
            for (int i = 0; i < meta.Bots.Count; i++)
            {
                if (meta.Bots[i].BotId == botId) return meta.Bots[i];
            }
            return null;
        }

        private static void StepAllBots(
            WorldDefinition world,
            WorldMetaSave meta,
            CellDiskStore store,
            double simNow,
            int playerLevel,
            bool playerHasRadio,
            Action<string> onNotify,
            Action<RaidWarningRecord> onLiveRaidArrival)
        {
            for (int i = 0; i < meta.Bots.Count; i++)
            {
                BotProfile bot = meta.Bots[i];

                // Respawn check
                if (bot.CurrentHp <= 0f)
                {
                    if (simNow >= bot.RespawnReadyTimeSec)
                    {
                        bot.CurrentHp = bot.MaxHp;
                        bot.CurrentCell = bot.HomeCell;
                        bot.TargetCell = bot.HomeCell;
                        bot.CurrentGoal = BotGoal.IdleAtBase;
                        bot.GearTier = Math.Max(1, bot.GearTier - 1);
                        bot.WeaponId = WorldGenerator64.PickWeaponForTier(bot.GearTier, bot.Archetype);
                        bot.BandagesCount = 3;
                    }
                    continue;
                }

                // Slowly regenerate HP while resting at home
                if (bot.CurrentCell == bot.HomeCell && bot.CurrentHp < bot.MaxHp)
                {
                    bot.CurrentHp = Math.Min(bot.MaxHp, bot.CurrentHp + 15f);
                }

                // Do not teleport a bot off the player's currently occupied live cell while player is inside
                if (bot.CurrentCell == meta.PlayerCell && bot.CurrentGoal != BotGoal.RaidTarget)
                {
                    continue;
                }

                if (bot.CurrentGoal == BotGoal.IdleAtBase)
                {
                    ChooseNextGoal(world, meta, store, bot, simNow, playerLevel, playerHasRadio, onNotify);
                }

                // Advance movement toward TargetCell
                if (bot.CurrentCell != bot.TargetCell && simNow >= bot.NextMoveTimeSec)
                {
                    bot.CurrentCell = StepToward(world, bot.CurrentCell, bot.TargetCell);
                    bot.NextMoveTimeSec = simNow + BotStepIntervalSec;

                    // Update active raid warning position if raiding
                    UpdateRaidWarningPosition(meta, bot, simNow, playerHasRadio, onNotify);

                    // Passive scouting: if bot steps into Home or any Player Outpost, record it!
                    TryScoutPlayerBase(world, meta, store, bot, simNow);
                }

                if (bot.CurrentCell == bot.TargetCell)
                {
                    ResolveGoalAtTarget(world, meta, store, bot, simNow, onNotify, onLiveRaidArrival);
                }
            }

            meta.ActiveRaids.RemoveAll(r => r.Resolved);
        }

        private static void ChooseNextGoal(
            WorldDefinition world,
            WorldMetaSave meta,
            CellDiskStore store,
            BotProfile bot,
            double simNow,
            int playerLevel,
            bool playerHasRadio,
            Action<string> onNotify)
        {
            // Check if a Rust-style raid on a known player base/outpost is justified
            BotKnownBase raidTarget = SelectPlayerRaidTarget(world, meta, store, bot, simNow, playerLevel);
            if (raidTarget != null)
            {
                bot.CurrentGoal = BotGoal.RaidTarget;
                bot.TargetCell = raidTarget.Cell;
                bot.LastRaidLaunchTimeSec = simNow;
                meta.TotalRaidsLaunched++;

                int dist = Math.Max(1, bot.CurrentCell.ChebyshevDistance(raidTarget.Cell));
                double eta = simNow + dist * BotStepIntervalSec;
                RaidWarningRecord warn = new RaidWarningRecord
                {
                    RaidId = $"raid_{meta.TotalRaidsLaunched:D4}",
                    BotId = bot.BotId,
                    BotName = bot.DisplayName,
                    OriginCell = bot.HomeCell,
                    CurrentCell = bot.CurrentCell,
                    TargetCell = raidTarget.Cell,
                    EtaWorldTimeSec = eta,
                    AnnouncedOnRadio = false,
                    Resolved = false
                };
                meta.ActiveRaids.Add(warn);

                if (playerHasRadio && eta - simNow <= 2.5 * 3600.0)
                {
                    warn.AnnouncedOnRadio = true;
                    double hrs = Math.Max(0.2, (eta - simNow) / 3600.0);
                    onNotify?.Invoke($"Перехват рации: {bot.DisplayName} идёт в рейд на {raidTarget.Cell} (~{hrs:F1} ч)");
                }
                return;
            }

            int h = Math.Abs(WorldGenerator64.HashCellSeed(meta.Seed ^ (ulong)bot.BotId.GetHashCode(), (int)(simNow / TickIntervalSec), bot.Level));

            // Contest active Airdrop if nearby
            if (bot.Archetype == BotArchetype.BunkerHunter || bot.Archetype == BotArchetype.Raider)
            {
                for (int i = 0; i < meta.ActiveEvents.Count; i++)
                {
                    DynamicEventRecord ev = meta.ActiveEvents[i];
                    if (!ev.Cleared && ev.Cell.ChebyshevDistance(bot.HomeCell) <= 12)
                    {
                        bot.CurrentGoal = BotGoal.LootPoiOrEvent;
                        bot.TargetCell = ev.Cell;
                        return;
                    }
                }
            }

            // Raiders and BunkerHunters scout wider; Scavengers/Builders farm nearby
            int radius = (bot.Archetype == BotArchetype.Raider || bot.Archetype == BotArchetype.BunkerHunter) ? 10 : 5;
            bool shouldScout = (bot.Archetype == BotArchetype.Raider && (h % 100) < 55) || (h % 100) < 25;

            GridCoord? dest = PickRegionalCell(world, bot.HomeCell, bot.HomeRegion, radius, h);
            if (dest.HasValue)
            {
                bot.CurrentGoal = shouldScout ? BotGoal.ScoutMap : BotGoal.FarmResources;
                bot.TargetCell = dest.Value;
                bot.NextMoveTimeSec = simNow + BotStepIntervalSec;
            }
        }

        private static BotKnownBase SelectPlayerRaidTarget(
            WorldDefinition world,
            WorldMetaSave meta,
            CellDiskStore store,
            BotProfile bot,
            double simNow,
            int playerLevel)
        {
            if (bot.Archetype != BotArchetype.Raider && bot.GrudgeAgainstPlayer <= 0) return null;
            if (simNow - bot.LastRaidLaunchTimeSec < 2.0 * 86400.0) return null;
            if (bot.KnownPlayerBases.Count == 0) return null;

            BotKnownBase best = null;
            int bestPriority = int.MinValue;

            for (int i = 0; i < bot.KnownPlayerBases.Count; i++)
            {
                BotKnownBase kb = bot.KnownPlayerBases[i];
                if (simNow - kb.LastRaidedTimeSec < RaidCooldownPerBaseSec) continue;

                CellSaveEnvelope env = store.LoadCell(kb.Cell.X, kb.Cell.Y);
                if (env == null || !env.HasPlayerBuildings) continue;

                bool isStarterHome = kb.Cell == world.HomeCell;
                if (isStarterHome)
                {
                    if (simNow < StarterGracePeriodSec || playerLevel < 10 || env.BuildingSummary.ChestCount < 3)
                    {
                        continue;
                    }
                }

                int wealth = env.BuildingSummary.ComputeWealthScore();
                int defense = env.BuildingSummary.ComputeDefenseScore();
                kb.EstimatedWealth = wealth;
                kb.EstimatedDefense = defense;

                if (wealth < 200) continue;
                int effectivePower = bot.RaidPower + bot.GrudgeAgainstPlayer * 30;
                if (effectivePower <= defense * 0.7) continue;

                int priority = wealth - defense + bot.GrudgeAgainstPlayer * 100;
                if (priority > bestPriority)
                {
                    bestPriority = priority;
                    best = kb;
                }
            }

            return best;
        }

        private static void TryScoutPlayerBase(
            WorldDefinition world, WorldMetaSave meta, CellDiskStore store, BotProfile bot, double simNow)
        {
            GridCoord c = bot.CurrentCell;
            bool isPlayerSite = c == world.HomeCell || meta.PlayerOutpostCellIndices.Contains(c.ToIndex());
            if (!isPlayerSite) return;

            CellSaveEnvelope env = store.LoadCell(c.X, c.Y);
            if (env == null || !env.HasPlayerBuildings) return;

            int wealth = env.BuildingSummary.ComputeWealthScore();
            int defense = env.BuildingSummary.ComputeDefenseScore();

            for (int i = 0; i < bot.KnownPlayerBases.Count; i++)
            {
                if (bot.KnownPlayerBases[i].Cell == c)
                {
                    bot.KnownPlayerBases[i].EstimatedWealth = wealth;
                    bot.KnownPlayerBases[i].EstimatedDefense = defense;
                    return;
                }
            }

            bot.KnownPlayerBases.Add(new BotKnownBase
            {
                Cell = c,
                DiscoveredTimeSec = simNow,
                EstimatedWealth = wealth,
                EstimatedDefense = defense,
                LastRaidedTimeSec = -999999.0
            });
        }

        private static void ResolveGoalAtTarget(
            WorldDefinition world,
            WorldMetaSave meta,
            CellDiskStore store,
            BotProfile bot,
            double simNow,
            Action<string> onNotify,
            Action<RaidWarningRecord> onLiveRaidArrival)
        {
            if (bot.CurrentGoal == BotGoal.FarmResources || bot.CurrentGoal == BotGoal.ScoutMap || bot.CurrentGoal == BotGoal.LootPoiOrEvent)
            {
                CellBlueprint bp = world.GetCell(bot.CurrentCell);
                int yieldMult = Math.Max(1, (int)bp.Danger);
                RaidResolver.AddOrMergeStack(bot.CarriedLoot, bp.Biome == BiomeType.LimestoneQuarry ? "resource_iron_1" : "resource_wood_1", 6 * yieldMult);
                if (bot.CurrentGoal == BotGoal.LootPoiOrEvent)
                {
                    RaidResolver.AddOrMergeStack(bot.CarriedLoot, "bandage", 2 * yieldMult);
                    bot.WealthScore += 45 * yieldMult;
                }
                else
                {
                    bot.WealthScore += 18 * yieldMult;
                }

                // Cap wealth/level cleanly so 30-day sims never run away
                bot.WealthScore = Math.Min(15000, bot.WealthScore);
                if (bot.Level < 99 && (bot.WealthScore / 150) > bot.Level)
                {
                    bot.Level = Math.Min(99, bot.Level + 1);
                }

                bot.CurrentGoal = BotGoal.ReturnHome;
                bot.TargetCell = bot.HomeCell;
                return;
            }

            if (bot.CurrentGoal == BotGoal.ReturnHome)
            {
                DepositAndUpgradeBotBase(world, store, bot, simNow);
                bot.CurrentGoal = BotGoal.IdleAtBase;
                return;
            }

            if (bot.CurrentGoal == BotGoal.RaidTarget)
            {
                RaidWarningRecord activeWarn = meta.ActiveRaids.Find(r => r.BotId == bot.BotId && !r.Resolved);
                if (meta.PlayerCell == bot.CurrentCell && onLiveRaidArrival != null && activeWarn != null)
                {
                    activeWarn.Resolved = true;
                    onLiveRaidArrival(activeWarn);
                    return;
                }

                CellSaveEnvelope targetEnv = store.LoadCell(bot.CurrentCell.X, bot.CurrentCell.Y);
                CellBlueprint botBaseBp = world.GetCell(bot.HomeCell);
                CellSaveEnvelope botBaseEnv = store.LoadOrCreateCell(botBaseBp, simNow);
                if (targetEnv != null)
                {
                    RaidLogEntry log = RaidResolver.ResolveOfflineRaid(bot, targetEnv, botBaseEnv, simNow);
                    store.SaveCell(targetEnv);
                    store.SaveCell(botBaseEnv);
                    if (log != null)
                    {
                        meta.RaidHistory.Add(log);
                        if (meta.RaidHistory.Count > 30) meta.RaidHistory.RemoveAt(0);
                        onNotify?.Invoke(log.SummaryRu);
                    }
                }
                if (activeWarn != null) activeWarn.Resolved = true;
            }
        }

        private static void DepositAndUpgradeBotBase(WorldDefinition world, CellDiskStore store, BotProfile bot, double simNow)
        {
            CellBlueprint bp = world.GetCell(bot.HomeCell);
            CellSaveEnvelope baseEnv = store.LoadOrCreateCell(bp, simNow);
            baseEnv.BotOwnerId = bot.BotId;

            for (int i = 0; i < bot.CarriedLoot.Count; i++)
            {
                RaidResolver.AddOrMergeStack(bot.BaseVaultLoot, bot.CarriedLoot[i].ItemId, bot.CarriedLoot[i].Amount);
                RaidResolver.AddOrMergeStack(baseEnv.StoredLoot, bot.CarriedLoot[i].ItemId, bot.CarriedLoot[i].Amount);
            }
            bot.CarriedLoot.Clear();

            // Natural progression capped cleanly (no infinite growth)
            int targetWallTier = Math.Min(4, 1 + bot.WealthScore / 600);
            if (targetWallTier > bot.BaseWallTier) bot.BaseWallTier = targetWallTier;

            int targetFloors = Math.Min(36, 9 + bot.WealthScore / 120);
            if (targetFloors > bot.BaseFloorCount) bot.BaseFloorCount = targetFloors;

            int targetChests = Math.Min(12, 2 + bot.WealthScore / 250);
            if (targetChests > bot.BaseChestCount) bot.BaseChestCount = targetChests;

            int targetSpikes = Math.Min(12, (bot.Archetype == BotArchetype.Builder ? 4 : 1) + bot.WealthScore / 400);
            if (targetSpikes > bot.SpikeCount) bot.SpikeCount = targetSpikes;

            int targetTurrets = Math.Min(3, bot.WealthScore / 1200);
            if (targetTurrets > bot.TurretCount) bot.TurretCount = targetTurrets;

            int targetGear = Math.Min(4, 1 + bot.Level / 15);
            if (targetGear > bot.GearTier)
            {
                bot.GearTier = targetGear;
                bot.MaxHp = 100f + bot.GearTier * 15f;
                bot.CurrentHp = bot.MaxHp;
                bot.WeaponId = WorldGenerator64.PickWeaponForTier(bot.GearTier, bot.Archetype);
                bot.ArmorSetId = $"armor_tier_{bot.GearTier}";
            }
            bot.BandagesCount = Math.Min(12, Math.Max(bot.BandagesCount, 3 + bot.GearTier * 2));

            baseEnv.BuildingSummary.FoundationCount = bot.BaseFloorCount;
            baseEnv.BuildingSummary.WallCount = Math.Max(8, bot.BaseFloorCount / 2);
            baseEnv.BuildingSummary.MaxWallTier = bot.BaseWallTier;
            baseEnv.BuildingSummary.SumWallTierSquared = baseEnv.BuildingSummary.WallCount * bot.BaseWallTier * bot.BaseWallTier;
            baseEnv.BuildingSummary.ChestCount = bot.BaseChestCount;
            baseEnv.BuildingSummary.WorkbenchCount = bot.BaseWorkbenchCount;
            baseEnv.BuildingSummary.SpikeCount = bot.SpikeCount;
            baseEnv.BuildingSummary.TurretCount = bot.TurretCount;
            baseEnv.BuildingSummary.EstimatedRareItemValue = bot.WealthScore;
            baseEnv.LastVisitedWorldTimeSec = simNow;
            store.SaveCell(baseEnv);
        }

        private static void UpdateRaidWarningPosition(
            WorldMetaSave meta, BotProfile bot, double simNow, bool playerHasRadio, Action<string> onNotify)
        {
            for (int i = 0; i < meta.ActiveRaids.Count; i++)
            {
                RaidWarningRecord r = meta.ActiveRaids[i];
                if (r.Resolved || r.BotId != bot.BotId) continue;
                r.CurrentCell = bot.CurrentCell;
                int rem = Math.Max(0, bot.CurrentCell.ChebyshevDistance(r.TargetCell));
                r.EtaWorldTimeSec = simNow + rem * BotStepIntervalSec;
                if (playerHasRadio && !r.AnnouncedOnRadio && (r.EtaWorldTimeSec - simNow) <= 2.0 * 3600.0)
                {
                    r.AnnouncedOnRadio = true;
                    double hrs = Math.Max(0.2, (r.EtaWorldTimeSec - simNow) / 3600.0);
                    onNotify?.Invoke($"Перехват рации: {bot.DisplayName} приближается к {r.TargetCell} (~{hrs:F1} ч)");
                }
            }
        }

        private static GridCoord StepToward(WorldDefinition world, GridCoord cur, GridCoord target)
        {
            int dx = Math.Sign(target.X - cur.X);
            int dy = Math.Sign(target.Y - cur.Y);
            GridCoord[] tries =
            {
                new GridCoord(cur.X + dx, cur.Y + dy),
                new GridCoord(cur.X + dx, cur.Y),
                new GridCoord(cur.X, cur.Y + dy)
            };
            for (int i = 0; i < tries.Length; i++)
            {
                if (tries[i] == cur || !tries[i].IsValid) continue;
                if (world.GetCell(tries[i]).Barrier == BarrierType.None || tries[i] == target)
                {
                    return tries[i];
                }
            }
            return target;
        }

        private static GridCoord? PickRegionalCell(WorldDefinition world, GridCoord origin, RegionId region, int radius, int hash)
        {
            List<GridCoord> pool = new List<GridCoord>();
            int minX = Math.Max(1, origin.X - radius);
            int maxX = Math.Min(GridCoord.GridSize - 2, origin.X + radius);
            int minY = Math.Max(1, origin.Y - radius);
            int maxY = Math.Min(GridCoord.GridSize - 2, origin.Y + radius);
            for (int y = minY; y <= maxY; y++)
            {
                for (int x = minX; x <= maxX; x++)
                {
                    if (x == origin.X && y == origin.Y) continue;
                    CellBlueprint c = world.GetCell(x, y);
                    if (c.Region == region && c.Barrier == BarrierType.None)
                    {
                        pool.Add(c.Coord);
                    }
                }
            }
            if (pool.Count == 0) return null;
            return pool[Math.Abs(hash) % pool.Count];
        }
    }
}
