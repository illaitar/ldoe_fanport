using System;
using System.IO;
using Newtonsoft.Json;

namespace Client.Core.OpenWorld
{
    public sealed class CellDiskStore
    {
        public const double SecondsPerInGameDay = 86400.0;
        public const double WildContainerRefreshSec = 72.0 * 3600.0;
        public const double SurfacePoiResetSec = 48.0 * 3600.0;
        public const double UndergroundBunkerResetSec = 12.0 * 3600.0;

        private readonly string _rootDir;
        private readonly string _cellsDir;
        private readonly string _metaPath;

        private static readonly JsonSerializerSettings JsonSettings = new JsonSerializerSettings
        {
            Formatting = Formatting.None,
            NullValueHandling = NullValueHandling.Ignore
        };

        public string RootDir => _rootDir;

        public CellDiskStore(string rootDir)
        {
            _rootDir = rootDir;
            _cellsDir = Path.Combine(rootDir, "cells");
            _metaPath = Path.Combine(rootDir, "world_meta.json");
            Directory.CreateDirectory(_rootDir);
            Directory.CreateDirectory(_cellsDir);
        }

        public bool MetaExists() => File.Exists(_metaPath);

        public string GetCellPath(int gx, int gy) => Path.Combine(_cellsDir, $"c_{gx:D2}_{gy:D2}.json");
        public bool CellExists(int gx, int gy) => File.Exists(GetCellPath(gx, gy));

        public void SaveWorldMeta(WorldMetaSave meta)
        {
            if (meta == null) return;
            string json = JsonConvert.SerializeObject(meta, JsonSettings);
            WriteAtomic(_metaPath, json);
        }

        public WorldMetaSave LoadWorldMeta()
        {
            if (!File.Exists(_metaPath)) return null;
            string json = File.ReadAllText(_metaPath);
            WorldMetaSave meta = JsonConvert.DeserializeObject<WorldMetaSave>(json, JsonSettings);
            if (meta != null && (meta.Fog == null || meta.Fog.Length != GridCoord.CellCount))
            {
                meta.Fog = new byte[GridCoord.CellCount];
            }
            return meta;
        }

        public void SaveCell(CellSaveEnvelope envelope)
        {
            if (envelope == null) return;
            string json = JsonConvert.SerializeObject(envelope, JsonSettings);
            WriteAtomic(GetCellPath(envelope.Gx, envelope.Gy), json);
        }

        public CellSaveEnvelope LoadCell(int gx, int gy)
        {
            string path = GetCellPath(gx, gy);
            if (!File.Exists(path)) return null;
            string json = File.ReadAllText(path);
            return JsonConvert.DeserializeObject<CellSaveEnvelope>(json, JsonSettings);
        }

        public CellSaveEnvelope LoadOrCreateCell(CellBlueprint bp, double nowSec)
        {
            CellSaveEnvelope env = LoadCell(bp.Gx, bp.Gy);
            if (env == null)
            {
                env = new CellSaveEnvelope
                {
                    Gx = bp.Gx,
                    Gy = bp.Gy,
                    CellSeed = bp.CellSeed,
                    LastVisitedWorldTimeSec = nowSec,
                    LastRegenWorldTimeSec = nowSec,
                    HasPlayerBuildings = bp.Poi == PoiType.Home,
                    BotOwnerId = bp.BotOwnerId,
                    WildResourceRatio = 1.0f,
                    WildEnemyRatio = 1.0f
                };
                return env;
            }

            ApplyAbsenceRegen(env, bp, nowSec);
            return env;
        }

        public static void ApplyAbsenceRegen(CellSaveEnvelope env, CellBlueprint bp, double nowSec)
        {
            if (env == null || bp == null) return;
            if (nowSec <= env.LastRegenWorldTimeSec) return;

            // Home, Player Outposts, and Bot Bases NEVER reset or decay automatically
            if (env.HasPlayerBuildings || !string.IsNullOrEmpty(env.BotOwnerId) || bp.Poi == PoiType.Home || bp.Poi == PoiType.BotBase)
            {
                env.LastRegenWorldTimeSec = nowSec;
                return;
            }

            double dt = nowSec - env.LastRegenWorldTimeSec;

            // Surface POIs refresh containers & zombies every 48 in-game hours when empty
            if (bp.Poi != PoiType.None)
            {
                if (dt >= SurfacePoiResetSec)
                {
                    env.WildEnemyRatio = 1.0f;
                    env.ContainersLooted = false;
                    env.NativeLocationSnapshot = null;
                    env.LastRegenWorldTimeSec = nowSec;
                }
                return;
            }

            // Empty wild cells: +20% wild resources & +25% roaming zombies per 24h away; containers refresh after 72h
            int fullDays = (int)Math.Floor(dt / SecondsPerInGameDay);
            if (fullDays > 0)
            {
                env.WildResourceRatio = Math.Min(1.0f, env.WildResourceRatio + fullDays * 0.20f);
                env.WildEnemyRatio = Math.Min(1.0f, env.WildEnemyRatio + fullDays * 0.25f);
                if (env.HarvestedNodeIndices != null && env.HarvestedNodeIndices.Count > 0)
                {
                    if (fullDays >= 5)
                    {
                        env.HarvestedNodeIndices.Clear();
                    }
                    else
                    {
                        int regrowCount = Math.Max(1, (int)Math.Ceiling(env.HarvestedNodeIndices.Count * Math.Min(1.0, fullDays * 0.20)));
                        int removeCount = Math.Min(regrowCount, env.HarvestedNodeIndices.Count);
                        env.HarvestedNodeIndices.RemoveRange(0, removeCount);
                    }
                }
                env.LastRegenWorldTimeSec += fullDays * SecondsPerInGameDay;
            }

            if (env.ContainersLooted && nowSec - env.ContainersLootedTimeSec >= WildContainerRefreshSec)
            {
                env.ContainersLooted = false;
            }
        }

        public static bool ShouldResetUndergroundBunker(WorldMetaSave meta, string bunkerId, double nowSec)
        {
            if (meta == null || string.IsNullOrEmpty(bunkerId)) return false;
            if (!meta.UndergroundResetTimes.TryGetValue(bunkerId, out double lastReset))
            {
                meta.UndergroundResetTimes[bunkerId] = nowSec;
                return false;
            }
            if (nowSec - lastReset >= UndergroundBunkerResetSec)
            {
                meta.UndergroundResetTimes[bunkerId] = nowSec;
                return true;
            }
            return false;
        }

        private static void WriteAtomic(string targetPath, string content)
        {
            string dir = Path.GetDirectoryName(targetPath);
            if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
            {
                Directory.CreateDirectory(dir);
            }
            string tmpPath = targetPath + ".tmp";
            File.WriteAllText(tmpPath, content);
            if (File.Exists(targetPath))
            {
                File.Replace(tmpPath, targetPath, null);
            }
            else
            {
                File.Move(tmpPath, targetPath);
            }
        }
    }
}
