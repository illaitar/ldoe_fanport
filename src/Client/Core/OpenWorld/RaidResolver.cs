using System;
using System.Collections.Generic;

namespace Client.Core.OpenWorld
{
    public static class RaidResolver
    {
        public const int MaxStolenStacksPerRaid = 12;

        public static RaidLogEntry ResolveOfflineRaid(
            BotProfile raider,
            CellSaveEnvelope targetCell,
            CellSaveEnvelope raiderBaseCell,
            double nowSec)
        {
            if (raider == null || targetCell == null)
            {
                return null;
            }

            CellBuildingSummary summary = targetCell.BuildingSummary ?? new CellBuildingSummary();
            int defense = summary.ComputeDefenseScore();
            int raidPower = raider.RaidPower + raider.GrudgeAgainstPlayer * 30;

            // Spikes & turrets deal deterministic damage to the raider
            int trapDamage = summary.SpikeCount * 14 + summary.TurretCount * 65;
            int effectiveDefenseDamage = Math.Min((int)raider.MaxHp + 50, trapDamage + summary.MaxWallTier * 12);

            bool repelled = effectiveDefenseDamage >= (int)(raider.CurrentHp * 0.85f) || defense > raidPower * 1.25;
            int wallsBreached = 0;
            int stacksStolen = 0;

            if (repelled)
            {
                raider.CurrentHp = Math.Max(0f, raider.CurrentHp - effectiveDefenseDamage);
                if (raider.CurrentHp <= 0f)
                {
                    raider.RespawnReadyTimeSec = nowSec + 48.0 * 3600.0;
                    raider.CurrentGoal = BotGoal.Recovering;
                    raider.CarriedLoot.Clear();
                }
                else
                {
                    raider.CurrentGoal = BotGoal.ReturnHome;
                    raider.TargetCell = raider.HomeCell;
                }
                wallsBreached = summary.WallCount > 0 ? 1 : 0;
            }
            else
            {
                raider.CurrentHp = Math.Max(15f, raider.CurrentHp - effectiveDefenseDamage * 0.5f);
                wallsBreached = Math.Min(summary.WallCount, Math.Max(1, Math.Min(3, raider.GearTier)));
                if (summary.WallCount > 0)
                {
                    summary.WallCount = Math.Max(0, summary.WallCount - wallsBreached);
                    summary.SumWallTierSquared = Math.Max(0, summary.SumWallTierSquared - wallsBreached * Math.Max(1, summary.MaxWallTier * summary.MaxWallTier));
                }

                // Steal real stored stacks from target cell and transfer them to raider's persistent base!
                if (targetCell.StoredLoot != null && targetCell.StoredLoot.Count > 0)
                {
                    int takeCount = Math.Min(MaxStolenStacksPerRaid, targetCell.StoredLoot.Count);
                    for (int i = 0; i < takeCount; i++)
                    {
                        BotItemStack stolen = targetCell.StoredLoot[0];
                        targetCell.StoredLoot.RemoveAt(0);
                        AddOrMergeStack(raider.BaseVaultLoot, stolen.ItemId, stolen.Amount);
                        if (raiderBaseCell != null)
                        {
                            AddOrMergeStack(raiderBaseCell.StoredLoot, stolen.ItemId, stolen.Amount);
                        }
                        stacksStolen++;
                    }
                }
                else if (summary.ChestCount > 0)
                {
                    // Even if native chest inventory wasn't mirrored into StoredLoot, transfer representative salvage
                    int salvageStacks = Math.Min(4, summary.ChestCount);
                    for (int i = 0; i < salvageStacks; i++)
                    {
                        string itemId = i == 0 ? "resource_bar_1" : (i == 1 ? "resource_plank_1" : (i == 2 ? "screws" : "bandage"));
                        AddOrMergeStack(raider.BaseVaultLoot, itemId, 8);
                        if (raiderBaseCell != null)
                        {
                            AddOrMergeStack(raiderBaseCell.StoredLoot, itemId, 8);
                        }
                        stacksStolen++;
                    }
                }

                raider.WealthScore += stacksStolen * 25;
                raider.CurrentGoal = BotGoal.ReturnHome;
                raider.TargetCell = raider.HomeCell;
            }

            // Record last raid timestamp on bot's known base entry
            GridCoord targetCoord = new GridCoord(targetCell.Gx, targetCell.Gy);
            for (int i = 0; i < raider.KnownPlayerBases.Count; i++)
            {
                if (raider.KnownPlayerBases[i].Cell == targetCoord)
                {
                    raider.KnownPlayerBases[i].LastRaidedTimeSec = nowSec;
                    break;
                }
            }

            string summaryRu = repelled
                ? $"Рейд {raider.DisplayName} на {targetCoord} отбит защитой (получено {effectiveDefenseDamage} урона)"
                : $"Рейд {raider.DisplayName} на {targetCoord}: пробито стен {wallsBreached}, украдено {stacksStolen} стэков (унесено на базу {raider.HomeCell})";

            return new RaidLogEntry
            {
                WorldTimeSec = nowSec,
                BotId = raider.BotId,
                BotName = raider.DisplayName,
                TargetCell = targetCoord,
                RaiderBaseCell = raider.HomeCell,
                RaiderRepelled = repelled,
                WallsBreached = wallsBreached,
                RaiderDamageTaken = effectiveDefenseDamage,
                StacksStolen = stacksStolen,
                SummaryRu = summaryRu
            };
        }

        public static void AddOrMergeStack(List<BotItemStack> list, string itemId, int amount)
        {
            if (list == null || string.IsNullOrEmpty(itemId) || amount <= 0) return;
            for (int i = 0; i < list.Count; i++)
            {
                if (list[i].ItemId == itemId)
                {
                    list[i].Amount += amount;
                    return;
                }
            }
            list.Add(new BotItemStack(itemId, amount));
        }
    }
}
