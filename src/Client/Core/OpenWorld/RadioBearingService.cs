using System;
using System.Collections.Generic;

namespace Client.Core.OpenWorld
{
    public static class RadioBearingService
    {
        public const double ScanCooldownSec = 4.0 * 3600.0;
        public const double WedgeHalfAngleDeg = 17.5; // 35-degree sector wedge

        public static string GetDailyBunkerCode(ulong worldSeed, double worldTimeSec)
        {
            int day = Math.Max(0, (int)Math.Floor(worldTimeSec / 86400.0));
            int h = WorldGenerator64.HashCellSeed(worldSeed ^ 0xA1FA55UL, day, 1337);
            int code = 10000 + (Math.Abs(h) % 90000);
            return code.ToString("D5");
        }

        public static bool CanScan(WorldMetaSave meta)
        {
            return meta != null && (meta.WorldTimeSec - meta.LastRadioScanTimeSec >= ScanCooldownSec);
        }

        public static double RemainingScanCooldownSec(WorldMetaSave meta)
        {
            if (meta == null) return 0.0;
            return Math.Max(0.0, ScanCooldownSec - (meta.WorldTimeSec - meta.LastRadioScanTimeSec));
        }

        /// <summary>
        /// Standard compass bearing in degrees: 0 = North (+Y), 90 = East (+X), 180 = South (-Y), 270 = West (-X).
        /// </summary>
        public static double ComputeCompassBearingDeg(GridCoord from, GridCoord to)
        {
            double dx = to.X - from.X;
            double dy = to.Y - from.Y;
            double rad = Math.Atan2(dx, dy);
            double deg = rad * (180.0 / Math.PI);
            if (deg < 0.0) deg += 360.0;
            return deg;
        }

        public static string BearingToCompassRu(double deg)
        {
            double norm = ((deg % 360.0) + 360.0) % 360.0;
            if (norm >= 337.5 || norm < 22.5) return "С";
            if (norm < 67.5) return "СВ";
            if (norm < 112.5) return "В";
            if (norm < 157.5) return "ЮВ";
            if (norm < 202.5) return "Ю";
            if (norm < 247.5) return "ЮЗ";
            if (norm < 292.5) return "З";
            return "СЗ";
        }

        public static double AngularDifferenceDeg(double a, double b)
        {
            double diff = Math.Abs(a - b) % 360.0;
            return diff > 180.0 ? 360.0 - diff : diff;
        }

        public static RadioBearingRecord ScanNearestUndiscovered(
            WorldDefinition world, WorldMetaSave meta, GridCoord origin, bool bypassCooldown, out string messageRu)
        {
            messageRu = null;
            if (world == null || meta == null)
            {
                messageRu = "Радио не инициализировано";
                return null;
            }
            if (!bypassCooldown && !CanScan(meta))
            {
                int mins = (int)Math.Ceiling(RemainingScanCooldownSec(meta) / 60.0);
                messageRu = $"Перезарядка сканера радио: ~{mins} мин. игрового времени";
                return null;
            }

            CellBlueprint originCell = world.GetCell(origin);
            string bestId = null;
            string bestName = null;
            GridCoord bestCoord = origin;
            double bestScore = double.MaxValue;

            // Prioritize undiscovered major POIs in same region first, then other regions
            for (int i = 0; i < world.Pois.Count; i++)
            {
                PoiRecord poi = world.Pois[i];
                if (!poi.DiscoverableByRadio) continue;
                if (meta.DiscoveredPoiIds.Contains(poi.Id)) continue;

                double dist = origin.EuclideanDistance(poi.Anchor);
                double regionPenalty = poi.Region == originCell.Region ? 0.0 : 25.0;
                double score = dist + regionPenalty;
                if (score < bestScore)
                {
                    bestScore = score;
                    bestId = poi.Id;
                    bestName = poi.NameRu;
                    bestCoord = poi.Anchor;
                }
            }

            // Fallback: undiscovered Bot Bases
            if (bestId == null)
            {
                for (int i = 0; i < meta.Bots.Count; i++)
                {
                    BotProfile bot = meta.Bots[i];
                    if (meta.DiscoveredBotIds.Contains(bot.BotId)) continue;
                    double dist = origin.EuclideanDistance(bot.HomeCell);
                    if (dist < bestScore)
                    {
                        bestScore = dist;
                        bestId = bot.BotId;
                        bestName = $"База: {bot.DisplayName}";
                        bestCoord = bot.HomeCell;
                    }
                }
            }

            if (bestId == null)
            {
                messageRu = "Эфир чист — все крупные объекты и базы уже обнаружены";
                return null;
            }

            double trueDist = origin.EuclideanDistance(bestCoord);
            double bearing = ComputeCompassBearingDeg(origin, bestCoord);
            string compass = BearingToCompassRu(bearing);
            int roundDist = Math.Max(1, (int)Math.Round(trueDist));
            int minRange = Math.Max(1, roundDist - 2);
            int maxRange = roundDist + 2;

            RadioBearingRecord rec = new RadioBearingRecord
            {
                TargetPoiId = bestId,
                TargetNameRu = bestName,
                OriginCell = origin,
                BearingDegrees = bearing,
                CompassLabelRu = compass,
                MinRangeCells = minRange,
                MaxRangeCells = maxRange,
                CreatedWorldTimeSec = meta.WorldTimeSec,
                Discovered = false
            };

            // Replace existing active bearing for same target if any
            meta.RadioBearings.RemoveAll(b => b.TargetPoiId == bestId);
            meta.RadioBearings.Add(rec);
            meta.LastRadioScanTimeSec = meta.WorldTimeSec;

            // Mark unexplored cells inside the 35-degree wedge (up to maxRange + 2) as RadioHinted
            for (int y = 1; y < GridCoord.GridSize - 1; y++)
            {
                for (int x = 1; x < GridCoord.GridSize - 1; x++)
                {
                    GridCoord gc = new GridCoord(x, y);
                    int idx = gc.ToIndex();
                    if ((FogState)meta.Fog[idx] != FogState.Unexplored) continue;
                    double d = origin.EuclideanDistance(gc);
                    if (d < 1.5 || d > maxRange + 2) continue;
                    double ang = ComputeCompassBearingDeg(origin, gc);
                    if (AngularDifferenceDeg(ang, bearing) <= WedgeHalfAngleDeg)
                    {
                        meta.Fog[idx] = (byte)FogState.RadioHinted;
                    }
                }
            }

            messageRu = $"Сигнал: {bestName} — {compass}, ~{minRange}–{maxRange} клеток";
            return rec;
        }

        public static void MarkTargetDiscovered(WorldMetaSave meta, string targetId)
        {
            if (meta == null || string.IsNullOrEmpty(targetId)) return;
            for (int i = 0; i < meta.RadioBearings.Count; i++)
            {
                if (meta.RadioBearings[i].TargetPoiId == targetId)
                {
                    meta.RadioBearings[i].Discovered = true;
                }
            }
        }
    }
}
