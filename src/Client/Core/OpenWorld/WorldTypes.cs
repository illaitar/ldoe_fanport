using System;
using System.Collections.Generic;

namespace Client.Core.OpenWorld
{
    public enum RegionId : byte
    {
        CentralValley = 0,
        EastCity = 1,
        NorthOakWinter = 2,
        WestSwamp = 3,
        SouthIslands = 4
    }

    public enum BiomeType : byte
    {
        Meadow = 0,
        PineForest = 1,
        LimestoneQuarry = 2,
        UrbanRuins = 3,
        OakForest = 4,
        SnowyPine = 5,
        CopperQuarry = 6,
        AshSwamp = 7,
        Ocean = 8,
        RockyIsland = 9
    }

    public enum BarrierType : byte
    {
        None = 0,
        WorldEdge = 1,
        ConcreteWall = 2,
        MountainRidge = 3,
        SwampRiver = 4,
        OceanWater = 5
    }

    public enum DangerTier : byte
    {
        Safe = 0,
        Green = 1,
        Yellow = 2,
        Red = 3
    }

    public enum PoiType : byte
    {
        None = 0,
        Home = 1,
        Motel = 2,
        GasStation = 3,
        Farm = 4,
        BunkerAlpha = 5,
        BunkerBravo = 6,
        Port = 7,
        FishingPier = 8,
        Factory = 9,
        PoliceStation = 10,
        TransportHub = 11,
        WatchtowerEast = 12,
        WatchtowerNorth = 13,
        WatchtowerSwamp = 14,
        WatchtowerIsland = 15,
        WinterBoss = 16,
        SwampBoss = 17,
        IslandQuarry = 18,
        OldMine = 19,
        OilPlatform = 20,
        CaveIsland = 21,
        BotBase = 22
    }

    public enum FogState : byte
    {
        Unexplored = 0,
        RadioHinted = 1,
        Scouted = 2,
        Visited = 3
    }

    [Flags]
    public enum RoadEdgeFlags : byte
    {
        None = 0,
        North = 1,
        East = 2,
        South = 4,
        West = 8
    }

    public enum GridDirection : byte
    {
        North = 0,
        East = 1,
        South = 2,
        West = 3
    }

    public enum BotArchetype : byte
    {
        Scavenger = 0,
        Builder = 1,
        BunkerHunter = 2,
        Raider = 3
    }

    public enum BotDisposition : byte
    {
        Friendly = 0,
        Neutral = 1,
        Cautious = 2,
        Hostile = 3,
        Vendetta = 4
    }

    public enum BotGoal : byte
    {
        IdleAtBase = 0,
        FarmResources = 1,
        LootPoiOrEvent = 2,
        ReturnHome = 3,
        ScoutMap = 4,
        RaidTarget = 5,
        Recovering = 6
    }

    public enum DynamicEventType : byte
    {
        Airdrop = 0,
        Dealer = 1,
        PlaneCrash = 2,
        RestStop = 3,
        Convoy = 4,
        Junkyard = 5,
        OakClearing = 6,
        FishingPond = 7,
        Shipwreck = 8,
        WinterBikeEvent = 9,
        HuntersCamp = 10
    }

    [Serializable]
    public struct GridCoord : IEquatable<GridCoord>
    {
        public const int GridSize = 64;
        public const int CellCount = GridSize * GridSize;
        public const float CellMeters = 80f;

        public int X;
        public int Y;

        public GridCoord(int x, int y)
        {
            X = x;
            Y = y;
        }

        public bool IsValid => X >= 0 && X < GridSize && Y >= 0 && Y < GridSize;
        public int ToIndex() => Y * GridSize + X;
        public static GridCoord FromIndex(int idx) => new GridCoord(idx % GridSize, idx / GridSize);

        public int ChebyshevDistance(GridCoord other) => Math.Max(Math.Abs(X - other.X), Math.Abs(Y - other.Y));
        public int ManhattanDistance(GridCoord other) => Math.Abs(X - other.X) + Math.Abs(Y - other.Y);
        public double EuclideanDistance(GridCoord other)
        {
            double dx = X - other.X;
            double dy = Y - other.Y;
            return Math.Sqrt(dx * dx + dy * dy);
        }

        public GridCoord Step(GridDirection dir)
        {
            switch (dir)
            {
                case GridDirection.North: return new GridCoord(X, Y + 1);
                case GridDirection.East: return new GridCoord(X + 1, Y);
                case GridDirection.South: return new GridCoord(X, Y - 1);
                case GridDirection.West: return new GridCoord(X - 1, Y);
                default: return this;
            }
        }

        public bool Equals(GridCoord other) => X == other.X && Y == other.Y;
        public override bool Equals(object obj) => obj is GridCoord c && Equals(c);
        public override int GetHashCode() => (Y << 8) ^ X;
        public static bool operator ==(GridCoord a, GridCoord b) => a.X == b.X && a.Y == b.Y;
        public static bool operator !=(GridCoord a, GridCoord b) => !a.Equals(b);
        public override string ToString() => $"[{X}, {Y}]";
    }

    public sealed class CellBlueprint
    {
        public int Gx;
        public int Gy;
        public RegionId Region;
        public BiomeType Biome;
        public BarrierType Barrier;
        public DangerTier Danger;
        public PoiType Poi;
        public GridCoord PoiAnchor;
        public int PoiFootprintSize;
        public string PoiNameRu;
        public string GlobalMapLocationId;
        public string LocationTemplateId;
        public RoadEdgeFlags RoadMask;
        public int CellSeed;
        public string BotOwnerId;
        public string PassId;
        public float Elevation;

        public GridCoord Coord => new GridCoord(Gx, Gy);
        public bool HasRoad => RoadMask != RoadEdgeFlags.None;
        public bool IsWatchtowerPass => !string.IsNullOrEmpty(PassId);
        public bool IsHardBarrier => Barrier != BarrierType.None && !IsWatchtowerPass;
        public bool IsBuildableOutpostCell =>
            Barrier == BarrierType.None
            && Poi == PoiType.None
            && string.IsNullOrEmpty(BotOwnerId);
    }

    public sealed class PoiRecord
    {
        public string Id;
        public PoiType Type;
        public string NameRu;
        public RegionId Region;
        public GridCoord Anchor;
        public int FootprintSize;
        public string GlobalMapLocationId;
        public string LocationTemplateId;
        public bool DiscoverableByRadio;
    }

    public sealed class BarrierPassRecord
    {
        public string PassId;
        public string NameRu;
        public GridCoord Coord;
        public BarrierType BarrierType;
        public RegionId TargetRegion;
        public PoiType WatchtowerPoi;
        public string RequirementLabelRu;
        public int ScoutRadius;
    }

    public sealed class WorldDefinition
    {
        public ulong Seed;
        public GridCoord HomeCell;
        public CellBlueprint[] Cells;
        public List<PoiRecord> Pois = new List<PoiRecord>();
        public List<BarrierPassRecord> Passes = new List<BarrierPassRecord>();
        public List<BotProfile> InitialBots = new List<BotProfile>();

        public CellBlueprint GetCell(int gx, int gy) => Cells[gy * GridCoord.GridSize + gx];
        public CellBlueprint GetCell(GridCoord c) => Cells[c.ToIndex()];

        public PoiRecord FindPoiById(string id)
        {
            for (int i = 0; i < Pois.Count; i++)
            {
                if (Pois[i].Id == id) return Pois[i];
            }
            return null;
        }

        public BarrierPassRecord FindPassById(string passId)
        {
            for (int i = 0; i < Passes.Count; i++)
            {
                if (Passes[i].PassId == passId) return Passes[i];
            }
            return null;
        }
    }

    public sealed class RadioBearingRecord
    {
        public string TargetPoiId;
        public string TargetNameRu;
        public GridCoord OriginCell;
        public double BearingDegrees;
        public string CompassLabelRu;
        public int MinRangeCells;
        public int MaxRangeCells;
        public double CreatedWorldTimeSec;
        public bool Discovered;
    }

    public sealed class DynamicEventRecord
    {
        public string EventId;
        public DynamicEventType Type;
        public string NameRu;
        public RegionId Region;
        public GridCoord Cell;
        public string GlobalMapLocationId;
        public string LocationTemplateId;
        public double SpawnWorldTimeSec;
        public double ExpireWorldTimeSec;
        public bool Cleared;
        public string ContestedByBotId;
        public string ContestedByBotName;
        public float BotLootedFraction;
        public bool RequiresChopper;
        public bool RequiresBoat;
    }

    public sealed class RaidWarningRecord
    {
        public string RaidId;
        public string BotId;
        public string BotName;
        public GridCoord OriginCell;
        public GridCoord CurrentCell;
        public GridCoord TargetCell;
        public double EtaWorldTimeSec;
        public bool AnnouncedOnRadio;
        public bool Resolved;
    }

    public sealed class RaidLogEntry
    {
        public double WorldTimeSec;
        public string BotId;
        public string BotName;
        public GridCoord TargetCell;
        public GridCoord RaiderBaseCell;
        public bool RaiderRepelled;
        public int WallsBreached;
        public int RaiderDamageTaken;
        public int StacksStolen;
        public string SummaryRu;
    }

    public sealed class BotItemStack
    {
        public string ItemId;
        public int Amount;

        public BotItemStack() { }
        public BotItemStack(string itemId, int amount)
        {
            ItemId = itemId;
            Amount = amount;
        }
    }

    public sealed class BotKnownBase
    {
        public GridCoord Cell;
        public double DiscoveredTimeSec;
        public int EstimatedWealth;
        public int EstimatedDefense;
        public double LastRaidedTimeSec;
    }

    public sealed class BotProfile
    {
        public string BotId;
        public string DisplayName;
        public BotArchetype Archetype;
        public RegionId HomeRegion;
        public GridCoord HomeCell;
        public GridCoord CurrentCell;
        public GridCoord TargetCell;
        public BotGoal CurrentGoal;
        public int Level;
        public int GearTier;
        public float CurrentHp;
        public float MaxHp;
        public string WeaponId;
        public string SecondaryWeaponId;
        public string ArmorSetId;
        public int AmmoCount;
        public int GrenadesCount;
        public int BandagesCount;
        public int MedkitsCount;
        public bool HasChopper;
        public bool HasBoat;
        public bool HasAtv;
        public int ReputationWithPlayer;
        public int TimesMetPlayer;
        public int TimesTradedWithPlayer;
        public int TimesKilledByPlayer;
        public int EventsWonCount;
        public int InterBotWins;
        public double LastBarterTimeSec = -999999.0;
        public string LastActivitySummaryRu;
        public int WealthScore;
        public int BaseWallTier;
        public int BaseFloorCount;
        public int BaseChestCount;
        public int BaseWorkbenchCount;
        public int SpikeCount;
        public int TurretCount;
        public int GrudgeAgainstPlayer;
        public double RespawnReadyTimeSec;
        public double NextMoveTimeSec;
        public double LastRaidLaunchTimeSec;
        public List<BotItemStack> CarriedLoot = new List<BotItemStack>();
        public List<BotItemStack> BaseVaultLoot = new List<BotItemStack>();
        public List<BotKnownBase> KnownPlayerBases = new List<BotKnownBase>();

        public bool IsAlive(double nowSec) => CurrentHp > 0f && nowSec >= RespawnReadyTimeSec;

        public BotDisposition Disposition
        {
            get
            {
                if (GrudgeAgainstPlayer >= 3 || ReputationWithPlayer <= -70) return BotDisposition.Vendetta;
                if (ReputationWithPlayer <= -35) return BotDisposition.Hostile;
                if (ReputationWithPlayer < -10) return BotDisposition.Cautious;
                if (ReputationWithPlayer >= 30) return BotDisposition.Friendly;
                return BotDisposition.Neutral;
            }
        }

        public int RaidPower => 70 + Level * 6 + GearTier * 35
            + (Archetype == BotArchetype.Raider ? 55 : 0)
            + (HasChopper ? 20 : 0)
            + GrenadesCount * 15
            + (Disposition == BotDisposition.Vendetta ? 40 : 0);
    }

    public sealed class WorldMetaSave
    {
        public int FormatVersion = 1;
        public ulong Seed;
        public double WorldTimeSec = 8.0 * 3600.0;
        public GridCoord PlayerCell;
        public byte[] Fog = new byte[GridCoord.CellCount];
        public HashSet<string> UnlockedPasses = new HashSet<string>(StringComparer.Ordinal);
        public HashSet<string> DiscoveredPoiIds = new HashSet<string>(StringComparer.Ordinal);
        public HashSet<string> DiscoveredBotIds = new HashSet<string>(StringComparer.Ordinal);
        public HashSet<int> PlayerOutpostCellIndices = new HashSet<int>();
        public double LastRadioScanTimeSec = -999999.0;
        public List<RadioBearingRecord> RadioBearings = new List<RadioBearingRecord>();
        public List<DynamicEventRecord> ActiveEvents = new List<DynamicEventRecord>();
        public List<BotProfile> Bots = new List<BotProfile>();
        public List<RaidWarningRecord> ActiveRaids = new List<RaidWarningRecord>();
        public List<RaidLogEntry> RaidHistory = new List<RaidLogEntry>();
        public Dictionary<string, double> UndergroundResetTimes = new Dictionary<string, double>(StringComparer.Ordinal);
        public double LastBotSimTimeSec = 8.0 * 3600.0;
        public double LastEventSimTimeSec = 8.0 * 3600.0;
        public int TotalEventsSpawned;
        public int TotalRaidsLaunched;
    }

    public sealed class CellBuildingSummary
    {
        public int FoundationCount;
        public int WallCount;
        public int MaxWallTier;
        public int SumWallTierSquared;
        public int ChestCount;
        public int WorkbenchCount;
        public int SpikeCount;
        public int TurretCount;
        public int EstimatedRareItemValue;
        public bool HasRadio;

        public bool HasAnyPlayerBuilding => FoundationCount > 0 || WallCount > 0 || ChestCount > 0 || WorkbenchCount > 0 || SpikeCount > 0 || TurretCount > 0 || HasRadio;
        public int ComputeWealthScore() => 50 * ChestCount + 40 * WorkbenchCount + (int)(0.1 * EstimatedRareItemValue);
        public int ComputeDefenseScore() => SumWallTierSquared * 15 + 35 * SpikeCount + 180 * TurretCount;
    }

    public sealed class CellSaveEnvelope
    {
        public int Gx;
        public int Gy;
        public int CellSeed;
        public double LastVisitedWorldTimeSec;
        public double LastRegenWorldTimeSec;
        public bool HasPlayerBuildings;
        public string BotOwnerId;
        public float WildResourceRatio = 1.0f;
        public float WildEnemyRatio = 1.0f;
        public bool ContainersLooted;
        public double ContainersLootedTimeSec;
        public CellBuildingSummary BuildingSummary = new CellBuildingSummary();
        public List<BotItemStack> StoredLoot = new List<BotItemStack>();
        public List<int> HarvestedNodeIndices = new List<int>();
        public Dictionary<string, object> NativeLocationSnapshot;
    }

    public sealed class TravelCapabilities
    {
        public bool HasChopper;
        public bool HasBoat;
        public bool HasAtv;
        public int AvailableEnergy = 200;
        public int AvailableFuel = 100;
        public bool AllowDeepFog;
    }

    public enum OpenWorldTravelMode
    {
        Walk = 0,
        Run = 1,
        Ride = 2
    }

    public sealed class FastTravelPlan
    {
        public bool Reachable;
        public bool EligibleByFog;
        public string BlockedReasonRu;
        public List<GridCoord> Path = new List<GridCoord>();
        public double WeightedDistance;
        public double RoadDistance;
        public double OffroadDistance;
        public int RunEnergyCost;
        public double RunSimTimeSec;
        public double WalkSimTimeSec;
        public double WalkRealTimeSec;
        public int ChopperFuelCost;
        public double ChopperSimTimeSec;
        public bool RequiresBoat;
        public bool RequiresAtv;
    }
}
