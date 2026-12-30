using System;
using System.Collections.Generic;

namespace Client.Core.OpenWorld
{
    public static class BotSimService
    {
        public const double TickIntervalSec = 600.0;
        public const double StarterGracePeriodSec = 3.0 * 86400.0;
        public const double RaidCooldownPerBaseSec = 3.0 * 86400.0;
        public const double BotRespawnDelaySec = 48.0 * 3600.0;
        public const double BotStepIntervalSec = 1200.0;
        public const double BotChopperRoadStepIntervalSec = 600.0;
        public const double BotChopperOffroadStepIntervalSec = 840.0;
        public const int MaxCatchupTicksPerCall = 4500;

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

        public static void AdjustBotReputation(WorldMetaSave meta, string botId, int delta)
        {
            BotProfile bot = FindBot(meta, botId);
            if (bot == null) return;
            bot.ReputationWithPlayer = Math.Max(-100, Math.Min(100, bot.ReputationWithPlayer + delta));
            if (delta < 0 && bot.ReputationWithPlayer <= -40)
            {
                bot.GrudgeAgainstPlayer = Math.Min(5, bot.GrudgeAgainstPlayer + 1);
            }
            else if (delta > 0 && bot.ReputationWithPlayer >= 20 && bot.GrudgeAgainstPlayer > 0)
            {
                bot.GrudgeAgainstPlayer = Math.Max(0, bot.GrudgeAgainstPlayer - 1);
            }
        }

        public static void RecordBotBarter(WorldMetaSave meta, string botId)
        {
            BotProfile bot = FindBot(meta, botId);
            if (bot == null || meta == null) return;
            bot.TimesTradedWithPlayer++;
            bot.LastBarterTimeSec = meta.WorldTimeSec;
            AdjustBotReputation(meta, botId, +15);
            bot.LastActivitySummaryRu = "Торговал с вами";
        }

        public static string GetDispositionLabelRu(BotDisposition d)
        {
            switch (d)
            {
                case BotDisposition.Friendly: return "Дружелюбный";
                case BotDisposition.Neutral: return "Нейтральный";
                case BotDisposition.Cautious: return "Осторожный";
                case BotDisposition.Hostile: return "Враждебный";
                case BotDisposition.Vendetta: return "Вендетта";
                default: return "Нейтральный";
            }
        }

        public static void OnBotKilledByPlayer(WorldMetaSave meta, string botId)
        {
            BotProfile bot = FindBot(meta, botId);
            if (bot == null) return;
            bot.CurrentHp = 0f;
            bot.RespawnReadyTimeSec = meta.WorldTimeSec + BotRespawnDelaySec;
            bot.CurrentGoal = BotGoal.Recovering;
            bot.CarriedLoot.Clear();
            bot.TimesKilledByPlayer++;
            bot.GrudgeAgainstPlayer = Math.Min(5, bot.GrudgeAgainstPlayer + 2);
            bot.ReputationWithPlayer = Math.Max(-100, bot.ReputationWithPlayer - 45);
            bot.CurrentCell = bot.HomeCell;
            bot.TargetCell = bot.HomeCell;
            bot.LastActivitySummaryRu = "Восстанавливается на базе после боя";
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
            bot.ReputationWithPlayer = Math.Max(-100, bot.ReputationWithPlayer - 20);
            bot.LastActivitySummaryRu = "Отступает на базу с добычей";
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
                        bot.SecondaryWeaponId = WorldGenerator64.PickSecondaryMeleeForTier(bot.GearTier);
                        bot.AmmoCount = bot.GearTier >= 2 ? 16 : 0;
                        bot.BandagesCount = 3 + bot.GearTier;
                        bot.MedkitsCount = bot.GearTier >= 2 ? 1 : 0;
                        bot.GrenadesCount = bot.GearTier >= 3 ? 1 : 0;
                        bot.LastActivitySummaryRu = "Вернулся в строй";
                    }
                    continue;
                }

                if (bot.CurrentCell == bot.HomeCell && bot.CurrentHp < bot.MaxHp)
                {
                    bot.CurrentHp = Math.Min(bot.MaxHp, bot.CurrentHp + 18f);
                }

                if (bot.CurrentCell == meta.PlayerCell && bot.CurrentGoal != BotGoal.RaidTarget)
                {
                    continue;
                }

                if (bot.CurrentGoal == BotGoal.IdleAtBase)
                {
                    ChooseNextGoal(world, meta, store, bot, simNow, playerLevel, playerHasRadio, onNotify);
                }

                if (bot.CurrentCell != bot.TargetCell && simNow >= bot.NextMoveTimeSec)
                {
                    GridCoord nextStep = StepToward(world, bot, bot.CurrentCell, bot.TargetCell);
                    bot.CurrentCell = nextStep;
                    bool onRoad = world.GetCell(nextStep).HasRoad;
                    double stepInterval = bot.HasChopper
                        ? (onRoad ? BotChopperRoadStepIntervalSec : BotChopperOffroadStepIntervalSec)
                        : BotStepIntervalSec;
                    bot.NextMoveTimeSec = simNow + stepInterval;

                    UpdateRaidWarningPosition(meta, bot, simNow, playerHasRadio, onNotify);
                    TryScoutPlayerBase(world, meta, store, bot, simNow);
                }

                if (bot.CurrentCell == bot.TargetCell)
                {
                    ResolveGoalAtTarget(world, meta, store, bot, simNow, playerHasRadio, onNotify, onLiveRaidArrival);
                }
            }

            ResolveInterBotEncounters(world, meta, simNow, playerHasRadio, onNotify);
            meta.ActiveRaids.RemoveAll(r => r.Resolved);
        }

        private static void ResolveInterBotEncounters(
            WorldDefinition world,
            WorldMetaSave meta,
            double simNow,
            bool playerHasRadio,
            Action<string> onNotify)
        {
            for (int i = 0; i < meta.Bots.Count; i++)
            {
                BotProfile a = meta.Bots[i];
                if (!a.IsAlive(simNow) || a.CurrentCell == meta.PlayerCell || a.CurrentCell == a.HomeCell) continue;

                for (int j = i + 1; j < meta.Bots.Count; j++)
                {
                    BotProfile b = meta.Bots[j];
                    if (!b.IsAlive(simNow) || b.CurrentCell != a.CurrentCell || b.CurrentCell == b.HomeCell) continue;

                    DynamicEventRecord evHere = DynamicEventService.FindActiveEventAt(meta, a.CurrentCell);
                    bool hostileEncounter = a.Archetype == BotArchetype.Raider
                        || b.Archetype == BotArchetype.Raider
                        || evHere != null;
                    if (!hostileEncounter) continue;

                    int hash = Math.Abs(WorldGenerator64.HashCellSeed(meta.Seed ^ 0xB07F16UL, (int)(simNow / TickIntervalSec), i * 31 + j));
                    double scoreA = a.RaidPower + a.CurrentHp * 0.6 + (hash % 45);
                    double scoreB = b.RaidPower + b.CurrentHp * 0.6 + ((hash / 7) % 45);
                    BotProfile winner = scoreA >= scoreB ? a : b;
                    BotProfile loser = scoreA >= scoreB ? b : a;

                    winner.InterBotWins++;
                    winner.WealthScore = Math.Min(15000, winner.WealthScore + 65);
                    winner.CurrentHp = Math.Max(25f, winner.CurrentHp - 28f);
                    winner.LastActivitySummaryRu = $"Победил {loser.DisplayName} в стычке";

                    int lootCount = Math.Max(1, loser.CarriedLoot.Count / 2);
                    for (int k = 0; k < lootCount && loser.CarriedLoot.Count > 0; k++)
                    {
                        BotItemStack stolen = loser.CarriedLoot[0];
                        loser.CarriedLoot.RemoveAt(0);
                        RaidResolver.AddOrMergeStack(winner.CarriedLoot, stolen.ItemId, stolen.Amount);
                    }

                    bool loserEscapes = loser.HasChopper || (hash % 100) < 45;
                    if (loserEscapes)
                    {
                        loser.CurrentHp = Math.Max(15f, loser.MaxHp * 0.22f);
                        loser.CurrentGoal = BotGoal.ReturnHome;
                        loser.TargetCell = loser.HomeCell;
                        loser.LastActivitySummaryRu = $"Еле ушёл от {winner.DisplayName}";
                    }
                    else
                    {
                        loser.CurrentHp = 0f;
                        loser.RespawnReadyTimeSec = simNow + BotRespawnDelaySec;
                        loser.CurrentGoal = BotGoal.Recovering;
                        loser.CarriedLoot.Clear();
                        loser.CurrentCell = loser.HomeCell;
                        loser.TargetCell = loser.HomeCell;
                        loser.LastActivitySummaryRu = $"Погиб в стычке с {winner.DisplayName}";
                    }

                    if (evHere != null)
                    {
                        evHere.ContestedByBotId = winner.BotId;
                        evHere.ContestedByBotName = winner.DisplayName;
                    }

                    if (playerHasRadio && a.CurrentCell.ChebyshevDistance(meta.PlayerCell) <= 14 && (hash % 100) < 35)
                    {
                        onNotify?.Invoke($"Радио: перестрелка в {a.CurrentCell} — {winner.DisplayName} одолел {loser.DisplayName}");
                    }
                    break;
                }
            }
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
            BotKnownBase raidTarget = SelectPlayerRaidTarget(world, meta, store, bot, simNow, playerLevel);
            if (raidTarget != null)
            {
                bot.CurrentGoal = BotGoal.RaidTarget;
                bot.TargetCell = raidTarget.Cell;
                bot.LastRaidLaunchTimeSec = simNow;
                bot.LastActivitySummaryRu = $"Вышел в рейд на {raidTarget.Cell}";
                meta.TotalRaidsLaunched++;

                int dist = Math.Max(1, bot.CurrentCell.ChebyshevDistance(raidTarget.Cell));
                double stepSec = bot.HasChopper ? BotChopperOffroadStepIntervalSec : BotStepIntervalSec;
                double eta = simNow + dist * stepSec;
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

            // Contest active dynamic events (especially BunkerHunters, Raiders, and Chopper owners!)
            int eventRange = bot.HasChopper ? 24 : 14;
            bool likesEvents = bot.Archetype == BotArchetype.BunkerHunter
                || bot.Archetype == BotArchetype.Raider
                || (bot.Archetype == BotArchetype.Scavenger && (h % 100) < 40);
            if (likesEvents && meta.ActiveEvents.Count > 0)
            {
                DynamicEventRecord bestEv = null;
                int bestDist = int.MaxValue;
                for (int i = 0; i < meta.ActiveEvents.Count; i++)
                {
                    DynamicEventRecord ev = meta.ActiveEvents[i];
                    if (ev.Cleared || ev.BotLootedFraction >= 0.65f) continue;
                    if (ev.RequiresBoat && !bot.HasBoat) continue;
                    if (ev.Region == RegionId.WestSwamp && !bot.HasAtv) continue;
                    int d = ev.Cell.ChebyshevDistance(bot.HomeCell);
                    if (d <= eventRange && d < bestDist)
                    {
                        bestDist = d;
                        bestEv = ev;
                    }
                }
                if (bestEv != null)
                {
                    bot.CurrentGoal = BotGoal.LootPoiOrEvent;
                    bot.TargetCell = bestEv.Cell;
                    bot.LastActivitySummaryRu = $"Идёт к событию «{bestEv.NameRu}»";
                    bot.NextMoveTimeSec = simNow + (bot.HasChopper ? BotChopperOffroadStepIntervalSec : BotStepIntervalSec);
                    return;
                }
            }

            int radius = (bot.Archetype == BotArchetype.Raider || bot.Archetype == BotArchetype.BunkerHunter) ? 11 : 6;
            if (bot.HasChopper) radius += 4;
            bool shouldScout = (bot.Archetype == BotArchetype.Raider && (h % 100) < 55) || (h % 100) < 25;

            GridCoord? dest = PickRegionalCell(world, bot.HomeCell, bot.HomeRegion, radius, h);
            if (dest.HasValue)
            {
                bot.CurrentGoal = shouldScout ? BotGoal.ScoutMap : BotGoal.FarmResources;
                bot.TargetCell = dest.Value;
                bot.LastActivitySummaryRu = shouldScout ? "Разведует окрестности" : "Собирает ресурсы";
                bot.NextMoveTimeSec = simNow + (bot.HasChopper ? BotChopperOffroadStepIntervalSec : BotStepIntervalSec);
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
            if (bot.ReputationWithPlayer >= 15 && bot.GrudgeAgainstPlayer <= 0) return null;
            if (bot.Archetype != BotArchetype.Raider && bot.GrudgeAgainstPlayer <= 0 && bot.Disposition < BotDisposition.Hostile) return null;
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

                int priority = wealth - defense + bot.GrudgeAgainstPlayer * 100 - bot.ReputationWithPlayer;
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
            bool playerHasRadio,
            Action<string> onNotify,
            Action<RaidWarningRecord> onLiveRaidArrival)
        {
            if (bot.CurrentGoal == BotGoal.FarmResources || bot.CurrentGoal == BotGoal.ScoutMap || bot.CurrentGoal == BotGoal.LootPoiOrEvent)
            {
                CellBlueprint bp = world.GetCell(bot.CurrentCell);
                int yieldMult = Math.Max(1, (int)bp.Danger);
                string primaryRes = PickBiomeResourceItem(bp.Biome);
                RaidResolver.AddOrMergeStack(bot.CarriedLoot, primaryRes, 6 * yieldMult);

                DynamicEventRecord ev = DynamicEventService.FindActiveEventAt(meta, bot.CurrentCell);
                if (bot.CurrentGoal == BotGoal.LootPoiOrEvent && ev != null && !ev.Cleared)
                {
                    bool firstContender = string.IsNullOrEmpty(ev.ContestedByBotId);
                    ev.ContestedByBotId = bot.BotId;
                    ev.ContestedByBotName = bot.DisplayName;
                    ev.BotLootedFraction = Math.Min(0.65f, ev.BotLootedFraction + 0.30f);
                    bot.EventsWonCount++;
                    bot.LastActivitySummaryRu = $"Обыскал «{ev.NameRu}»";

                    RaidResolver.AddOrMergeStack(bot.CarriedLoot, "aid_kit", 1 + yieldMult / 2);
                    RaidResolver.AddOrMergeStack(bot.CarriedLoot, PickEventRareItem(ev.Type), 1);
                    bot.WealthScore += 75 * yieldMult;

                    if (playerHasRadio && firstContender)
                    {
                        onNotify?.Invoke($"Радио: {bot.DisplayName} замечен у события «{ev.NameRu}» {ev.Cell}!");
                    }
                }
                else if (bot.CurrentGoal == BotGoal.LootPoiOrEvent)
                {
                    RaidResolver.AddOrMergeStack(bot.CarriedLoot, "bandage", 2 * yieldMult);
                    RaidResolver.AddOrMergeStack(bot.CarriedLoot, "screws", 3 * yieldMult);
                    bot.WealthScore += 45 * yieldMult;
                }
                else
                {
                    RaidResolver.AddOrMergeStack(bot.CarriedLoot, bp.Danger >= DangerTier.Yellow ? "screws" : "stone", 4 * yieldMult);
                    bot.WealthScore += 20 * yieldMult;
                }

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

            int targetWallTier = Math.Min(4, 1 + bot.WealthScore / 600);
            if (targetWallTier > bot.BaseWallTier)
            {
                bot.BaseWallTier = targetWallTier;
                WorldGenerator64.GetBotBaseTemplate(bot.BaseWallTier, out string gmId, out string locId);
                bp.GlobalMapLocationId = gmId;
                bp.LocationTemplateId = locId;
            }

            int targetFloors = Math.Min(36, 9 + bot.WealthScore / 120);
            if (targetFloors > bot.BaseFloorCount) bot.BaseFloorCount = targetFloors;

            int targetChests = Math.Min(12, 2 + bot.WealthScore / 250);
            if (targetChests > bot.BaseChestCount) bot.BaseChestCount = targetChests;

            int targetSpikes = Math.Min(12, (bot.Archetype == BotArchetype.Builder ? 4 : 1) + bot.WealthScore / 400);
            if (targetSpikes > bot.SpikeCount) bot.SpikeCount = targetSpikes;

            int targetTurrets = Math.Min(3, bot.WealthScore / 1200);
            if (targetTurrets > bot.TurretCount) bot.TurretCount = targetTurrets;

            if (!bot.HasChopper && (bot.WealthScore >= 550 || bot.Level >= 18))
            {
                bot.HasChopper = true;
                bot.LastActivitySummaryRu = "Собрал Чоппер";
            }
            if (!bot.HasBoat && (bot.WealthScore >= 1400 || bot.Level >= 34))
            {
                bot.HasBoat = true;
                bot.LastActivitySummaryRu = "Собрал Лодку";
            }
            if (!bot.HasAtv && (bot.WealthScore >= 2800 || bot.Level >= 50))
            {
                bot.HasAtv = true;
                bot.LastActivitySummaryRu = "Собрал Вездеход";
            }

            int targetGear = Math.Min(4, 1 + bot.Level / 15);
            if (targetGear > bot.GearTier)
            {
                bot.GearTier = targetGear;
                bot.MaxHp = 100f + bot.GearTier * 15f;
                bot.CurrentHp = bot.MaxHp;
                bot.WeaponId = WorldGenerator64.PickWeaponForTier(bot.GearTier, bot.Archetype);
                bot.SecondaryWeaponId = WorldGenerator64.PickSecondaryMeleeForTier(bot.GearTier);
                bot.ArmorSetId = $"armor_tier_{bot.GearTier}";
            }

            if (string.IsNullOrEmpty(bot.SecondaryWeaponId))
            {
                bot.SecondaryWeaponId = WorldGenerator64.PickSecondaryMeleeForTier(bot.GearTier);
            }
            bot.AmmoCount = Math.Max(bot.AmmoCount, bot.GearTier >= 2 ? 12 + bot.GearTier * 8 : 0);
            bot.BandagesCount = Math.Min(12, Math.Max(bot.BandagesCount, 3 + bot.GearTier * 2));
            bot.MedkitsCount = Math.Min(6, Math.Max(bot.MedkitsCount, bot.GearTier >= 2 ? bot.GearTier : 0));
            bot.GrenadesCount = Math.Min(4, Math.Max(bot.GrenadesCount, bot.GearTier >= 3 ? (bot.Archetype == BotArchetype.Raider ? 2 : 1) : 0));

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

        private static string PickBiomeResourceItem(BiomeType biome)
        {
            switch (biome)
            {
                case BiomeType.LimestoneQuarry: return "resource_ore_1";
                case BiomeType.CopperQuarry: return "resource_copper_ore";
                case BiomeType.OakForest: return "resource_wood_2";
                case BiomeType.AshSwamp: return "resource_wood_3";
                case BiomeType.UrbanRuins: return "screws";
                case BiomeType.RockyIsland: return "resource_quartz";
                default: return "wood";
            }
        }

        private static string PickEventRareItem(DynamicEventType type)
        {
            switch (type)
            {
                case DynamicEventType.RestStop:
                case DynamicEventType.WinterBikeEvent:
                    return "resource_gasoline";
                case DynamicEventType.Junkyard:
                    return "engine_parts";
                case DynamicEventType.Convoy:
                    return "rifle_m16";
                case DynamicEventType.Shipwreck:
                    return "boat_pump";
                case DynamicEventType.OakClearing:
                    return "resource_plank_2";
                case DynamicEventType.FishingPond:
                    return "food_jerky";
                case DynamicEventType.HuntersCamp:
                    return "resource_leather";
                case DynamicEventType.Dealer:
                    return "car_battery";
                default:
                    return "aid_kit";
            }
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
                double stepSec = bot.HasChopper ? BotChopperOffroadStepIntervalSec : BotStepIntervalSec;
                r.EtaWorldTimeSec = simNow + rem * stepSec;
                if (playerHasRadio && !r.AnnouncedOnRadio && (r.EtaWorldTimeSec - simNow) <= 2.0 * 3600.0)
                {
                    r.AnnouncedOnRadio = true;
                    double hrs = Math.Max(0.2, (r.EtaWorldTimeSec - simNow) / 3600.0);
                    onNotify?.Invoke($"Перехват рации: {bot.DisplayName} приближается к {r.TargetCell} (~{hrs:F1} ч)");
                }
            }
        }

        private static GridCoord StepToward(WorldDefinition world, BotProfile bot, GridCoord cur, GridCoord target)
        {
            int dx = Math.Sign(target.X - cur.X);
            int dy = Math.Sign(target.Y - cur.Y);
            GridCoord[] tries =
            {
                new GridCoord(cur.X + dx, cur.Y + dy),
                new GridCoord(cur.X + dx, cur.Y),
                new GridCoord(cur.X, cur.Y + dy)
            };
            GridCoord best = default;
            double bestCost = double.MaxValue;
            for (int i = 0; i < tries.Length; i++)
            {
                if (tries[i] == cur || !tries[i].IsValid) continue;
                CellBlueprint bp = world.GetCell(tries[i]);
                bool passable = bp.Barrier == BarrierType.None
                    || tries[i] == target
                    || (bp.Barrier == BarrierType.OceanWater && bot.HasBoat);
                if (!passable) continue;
                double cost = tries[i].EuclideanDistance(target) - (bot.HasChopper && bp.HasRoad ? 0.35 : 0.0);
                if (cost < bestCost)
                {
                    bestCost = cost;
                    best = tries[i];
                }
            }
            return best.IsValid ? best : target;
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
