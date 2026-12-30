using System;
using System.Collections.Generic;

namespace Client.Core.OpenWorld
{
    public static class WorldGenerator64
    {
        public const string PassEastId = "pass_east";
        public const string PassNorthId = "pass_north";
        public const string PassSwampId = "pass_swamp";
        public const string PassIslandId = "pass_island";

        private sealed class SplitMix64
        {
            private ulong _state;
            public SplitMix64(ulong seed) => _state = seed == 0 ? 0x9E3779B97F4A7C15UL : seed;
            public ulong NextU64()
            {
                ulong z = (_state += 0x9E3779B97F4A7C15UL);
                z = (z ^ (z >> 30)) * 0xBF58476D1CE4E5B9UL;
                z = (z ^ (z >> 27)) * 0x94D049BB133111EBUL;
                return z ^ (z >> 31);
            }
            public int Range(int minInclusive, int maxExclusive)
            {
                if (maxExclusive <= minInclusive) return minInclusive;
                return minInclusive + (int)(NextU64() % (ulong)(maxExclusive - minInclusive));
            }
            public double NextDouble() => (NextU64() >> 11) * (1.0 / (1UL << 53));
        }

        private static readonly (string Name, BotArchetype Arch, RegionId Region)[] BotRoster =
        {
            ("Valkyrie",  BotArchetype.Scavenger,    RegionId.CentralValley),
            ("Drifter",   BotArchetype.Scavenger,    RegionId.CentralValley),
            ("Ironclad",  BotArchetype.Builder,      RegionId.CentralValley),
            ("Nadia_K",   BotArchetype.Builder,      RegionId.CentralValley),
            ("Ghost_RU",  BotArchetype.BunkerHunter, RegionId.CentralValley),
            ("Kira_99",   BotArchetype.Raider,       RegionId.CentralValley),

            ("Rook",      BotArchetype.Builder,      RegionId.EastCity),
            ("Hound",     BotArchetype.BunkerHunter, RegionId.EastCity),
            ("Viper",     BotArchetype.Raider,       RegionId.EastCity),

            ("Sledge",    BotArchetype.Scavenger,    RegionId.NorthOakWinter),
            ("Frost",     BotArchetype.BunkerHunter, RegionId.NorthOakWinter),
            ("Grim",      BotArchetype.Raider,       RegionId.NorthOakWinter),

            ("Warden",    BotArchetype.Builder,      RegionId.WestSwamp),
            ("Mire",      BotArchetype.Raider,       RegionId.WestSwamp),

            ("Atlas",     BotArchetype.Scavenger,    RegionId.SouthIslands),
            ("Corsair",   BotArchetype.BunkerHunter, RegionId.SouthIslands)
        };

        public static WorldDefinition Generate(ulong seed)
        {
            SplitMix64 rng = new SplitMix64(seed);
            WorldDefinition world = new WorldDefinition
            {
                Seed = seed,
                Cells = new CellBlueprint[GridCoord.CellCount]
            };

            StampRegionsAndBarriers(world, seed);
            RegisterWatchtowerPasses(world);
            PlaceHomeBase(world, rng);
            GenerateDifficultyFades(world, rng);
            PlaceAllPois(world, rng);
            BuildRoadNetwork(world);
            PlacePersistentBots(world, rng);
            FinalizeCellTemplatesAndElevation(world, seed);

            return world;
        }

        public static int HashCellSeed(ulong worldSeed, int gx, int gy)
        {
            ulong h = worldSeed ^ ((ulong)(uint)gx * 0x9E3779B185EBCA87UL) ^ ((ulong)(uint)gy * 0xC2B2AE3D27D4EB4FUL);
            h = (h ^ (h >> 30)) * 0xBF58476D1CE4E5B9UL;
            h = (h ^ (h >> 27)) * 0x94D049BB133111EBUL;
            return (int)((h ^ (h >> 31)) & 0x7FFFFFFFUL);
        }

        private static double ValueNoise2D(ulong seed, double x, double y)
        {
            int xi = (int)Math.Floor(x);
            int yi = (int)Math.Floor(y);
            double xf = x - xi;
            double yf = y - yi;
            double u = xf * xf * (3.0 - 2.0 * xf);
            double v = yf * yf * (3.0 - 2.0 * yf);

            double h00 = (HashCellSeed(seed, xi, yi) & 0xFFFF) / 65535.0;
            double h10 = (HashCellSeed(seed, xi + 1, yi) & 0xFFFF) / 65535.0;
            double h01 = (HashCellSeed(seed, xi, yi + 1) & 0xFFFF) / 65535.0;
            double h11 = (HashCellSeed(seed, xi + 1, yi + 1) & 0xFFFF) / 65535.0;

            double nx0 = h00 + (h10 - h00) * u;
            double nx1 = h01 + (h11 - h01) * u;
            return nx0 + (nx1 - nx0) * v;
        }

        private static void StampRegionsAndBarriers(WorldDefinition world, ulong seed)
        {
            // Island centers in South Ocean (y: 1..16, x: 17..61)
            (int cx, int cy, int r)[] islands =
            {
                (38, 12, 3), // TowerIsland hub
                (25, 9,  4), // Quarry & West Island
                (52, 11, 4), // Old Mine & East Island
                (39, 4,  3), // Oil Platform / Deep South Island
                (19, 4,  2)  // Cave Island
            };

            for (int y = 0; y < GridCoord.GridSize; y++)
            {
                for (int x = 0; x < GridCoord.GridSize; x++)
                {
                    CellBlueprint c = new CellBlueprint
                    {
                        Gx = x,
                        Gy = y,
                        CellSeed = HashCellSeed(seed, x, y),
                        Danger = DangerTier.Green,
                        Poi = PoiType.None,
                        PoiAnchor = new GridCoord(x, y),
                        PoiFootprintSize = 1
                    };

                    if (x == 0 || x == GridCoord.GridSize - 1 || y == 0 || y == GridCoord.GridSize - 1)
                    {
                        c.Barrier = BarrierType.WorldEdge;
                        c.Region = y <= 17 ? RegionId.SouthIslands : (y >= 49 ? RegionId.NorthOakWinter : (x <= 15 ? RegionId.WestSwamp : (x >= 47 ? RegionId.EastCity : RegionId.CentralValley)));
                        c.Biome = y <= 17 ? BiomeType.Ocean : BiomeType.LimestoneQuarry;
                    }
                    else if (y <= 17)
                    {
                        c.Region = RegionId.SouthIslands;
                        bool isLand = false;
                        for (int i = 0; i < islands.Length; i++)
                        {
                            double d = Math.Sqrt((x - islands[i].cx) * (x - islands[i].cx) + (y - islands[i].cy) * (y - islands[i].cy));
                            double n = ValueNoise2D(seed ^ 0x55AAUL, x * 0.35, y * 0.35) * 1.1;
                            if (d <= islands[i].r + n - 0.45 && y <= 15)
                            {
                                isLand = true;
                                break;
                            }
                        }
                        if (isLand)
                        {
                            c.Barrier = BarrierType.None;
                            c.Biome = BiomeType.RockyIsland;
                        }
                        else
                        {
                            c.Barrier = BarrierType.OceanWater;
                            c.Biome = BiomeType.Ocean;
                        }
                    }
                    else if (y == 48 && x >= 16)
                    {
                        c.Region = RegionId.NorthOakWinter;
                        c.Barrier = BarrierType.MountainRidge;
                        c.Biome = BiomeType.LimestoneQuarry;
                    }
                    else if (y >= 49 && x >= 16)
                    {
                        c.Region = RegionId.NorthOakWinter;
                        c.Barrier = BarrierType.None;
                        c.Biome = y <= 54 ? BiomeType.OakForest : (ValueNoise2D(seed ^ 0x7711UL, x * 0.22, y * 0.22) > 0.62 ? BiomeType.CopperQuarry : BiomeType.SnowyPine);
                    }
                    else if (x <= 15 && y >= 55)
                    {
                        c.Region = RegionId.NorthOakWinter;
                        c.Barrier = BarrierType.MountainRidge;
                        c.Biome = BiomeType.SnowyPine;
                    }
                    else if (x == 15 && y >= 18 && y <= 54)
                    {
                        c.Region = RegionId.WestSwamp;
                        c.Barrier = BarrierType.SwampRiver;
                        c.Biome = BiomeType.AshSwamp;
                    }
                    else if (x <= 14 && y >= 18 && y <= 54)
                    {
                        c.Region = RegionId.WestSwamp;
                        c.Barrier = BarrierType.None;
                        c.Biome = BiomeType.AshSwamp;
                    }
                    else if (x == 46 && y >= 18 && y <= 47)
                    {
                        c.Region = RegionId.EastCity;
                        c.Barrier = BarrierType.ConcreteWall;
                        c.Biome = BiomeType.UrbanRuins;
                    }
                    else if (x >= 47 && y >= 18 && y <= 47)
                    {
                        c.Region = RegionId.EastCity;
                        c.Barrier = BarrierType.None;
                        double n = ValueNoise2D(seed ^ 0x3311UL, x * 0.2, y * 0.2);
                        c.Biome = n > 0.35 ? BiomeType.UrbanRuins : BiomeType.PineForest;
                    }
                    else
                    {
                        c.Region = RegionId.CentralValley;
                        c.Barrier = BarrierType.None;
                        double n = ValueNoise2D(seed ^ 0x1199UL, x * 0.16, y * 0.16);
                        if (n < 0.22) c.Biome = BiomeType.Meadow;
                        else if (n < 0.66) c.Biome = BiomeType.PineForest;
                        else c.Biome = BiomeType.LimestoneQuarry;
                    }

                    world.Cells[c.Coord.ToIndex()] = c;
                }
            }
        }

        private static void RegisterWatchtowerPasses(WorldDefinition world)
        {
            BarrierPassRecord[] passes =
            {
                new BarrierPassRecord
                {
                    PassId = PassEastId,
                    NameRu = "Восточная вышка",
                    Coord = new GridCoord(46, 33),
                    BarrierType = BarrierType.ConcreteWall,
                    TargetRegion = RegionId.EastCity,
                    WatchtowerPoi = PoiType.WatchtowerEast,
                    RequirementLabelRu = "Зачистить и починить Восточную вышку",
                    ScoutRadius = 4
                },
                new BarrierPassRecord
                {
                    PassId = PassNorthId,
                    NameRu = "Северная вышка",
                    Coord = new GridCoord(30, 48),
                    BarrierType = BarrierType.MountainRidge,
                    TargetRegion = RegionId.NorthOakWinter,
                    WatchtowerPoi = PoiType.WatchtowerNorth,
                    RequirementLabelRu = "Привезти генератор на Чоппере к Северной вышке",
                    ScoutRadius = 4
                },
                new BarrierPassRecord
                {
                    PassId = PassSwampId,
                    NameRu = "Болотная вышка",
                    Coord = new GridCoord(15, 34),
                    BarrierType = BarrierType.SwampRiver,
                    TargetRegion = RegionId.WestSwamp,
                    WatchtowerPoi = PoiType.WatchtowerSwamp,
                    RequirementLabelRu = "Требуется Вездеход для переправы через Болотную вышку",
                    ScoutRadius = 4
                },
                new BarrierPassRecord
                {
                    PassId = PassIslandId,
                    NameRu = "Островная вышка",
                    Coord = new GridCoord(38, 12),
                    BarrierType = BarrierType.OceanWater,
                    TargetRegion = RegionId.SouthIslands,
                    WatchtowerPoi = PoiType.WatchtowerIsland,
                    RequirementLabelRu = "Требуется Лодка из Порта",
                    ScoutRadius = 4
                }
            };

            foreach (BarrierPassRecord p in passes)
            {
                world.Passes.Add(p);
                CellBlueprint cell = world.GetCell(p.Coord);
                cell.PassId = p.PassId;
                cell.Barrier = BarrierType.None;
                cell.Poi = p.WatchtowerPoi;
                cell.PoiAnchor = p.Coord;
                cell.PoiFootprintSize = 1;
                cell.PoiNameRu = p.NameRu;
                cell.Danger = DangerTier.Yellow;

                string gmId = p.WatchtowerPoi == PoiType.WatchtowerEast ? "Tower_town"
                    : p.WatchtowerPoi == PoiType.WatchtowerNorth ? "Tower_01_16"
                    : p.WatchtowerPoi == PoiType.WatchtowerSwamp ? "Tower_02_17"
                    : "TowerIsland";
                string locId = p.WatchtowerPoi == PoiType.WatchtowerEast ? "tower_town"
                    : p.WatchtowerPoi == PoiType.WatchtowerNorth ? "tower_01"
                    : p.WatchtowerPoi == PoiType.WatchtowerSwamp ? "tower_03_swamp"
                    : "tower_island_location";

                cell.GlobalMapLocationId = gmId;
                cell.LocationTemplateId = locId;

                world.Pois.Add(new PoiRecord
                {
                    Id = p.PassId,
                    Type = p.WatchtowerPoi,
                    NameRu = p.NameRu,
                    Region = p.TargetRegion,
                    Anchor = p.Coord,
                    FootprintSize = 1,
                    GlobalMapLocationId = gmId,
                    LocationTemplateId = locId,
                    DiscoverableByRadio = true
                });
            }
        }

        private static void PlaceHomeBase(WorldDefinition world, SplitMix64 rng)
        {
            int hx = rng.Range(26, 31);
            int hy = rng.Range(32, 37);
            world.HomeCell = new GridCoord(hx, hy);

            CellBlueprint home = world.GetCell(world.HomeCell);
            home.Biome = BiomeType.Meadow;
            home.Danger = DangerTier.Green;
            home.Poi = PoiType.Home;
            home.PoiAnchor = world.HomeCell;
            home.PoiFootprintSize = 1;
            home.PoiNameRu = "Дом";
            home.GlobalMapLocationId = "home";
            home.LocationTemplateId = "home";

            world.Pois.Add(new PoiRecord
            {
                Id = "poi_home",
                Type = PoiType.Home,
                NameRu = "Дом",
                Region = RegionId.CentralValley,
                Anchor = world.HomeCell,
                FootprintSize = 1,
                GlobalMapLocationId = "home",
                LocationTemplateId = "home",
                DiscoverableByRadio = false
            });
        }

        private static void GenerateDifficultyFades(WorldDefinition world, SplitMix64 rng)
        {
            int[] redCounts = { 5, 3, 3, 2, 2 }; // Central, East, North, West, Islands
            List<GridCoord> redSeeds = new List<GridCoord>();
            HashSet<int> redCells = new HashSet<int>();

            for (int rIdx = 0; rIdx < redCounts.Length; rIdx++)
            {
                RegionId region = (RegionId)rIdx;
                List<GridCoord> candidates = new List<GridCoord>();
                for (int y = 2; y < GridCoord.GridSize - 2; y++)
                {
                    for (int x = 2; x < GridCoord.GridSize - 2; x++)
                    {
                        CellBlueprint c = world.GetCell(x, y);
                        if (c.Region != region || c.Barrier != BarrierType.None || c.IsWatchtowerPass) continue;
                        if (region == RegionId.CentralValley && c.Coord.ChebyshevDistance(world.HomeCell) < 7) continue;
                        if (region == RegionId.NorthOakWinter && y < 52) continue;
                        candidates.Add(c.Coord);
                    }
                }

                int placed = 0;
                int attempts = 0;
                while (placed < redCounts[rIdx] && attempts < 500 && candidates.Count > 0)
                {
                    attempts++;
                    GridCoord pick = candidates[rng.Range(0, candidates.Count)];
                    bool tooClose = false;
                    for (int i = 0; i < redSeeds.Count; i++)
                    {
                        if (pick.ChebyshevDistance(redSeeds[i]) < 6)
                        {
                            tooClose = true;
                            break;
                        }
                    }
                    if (tooClose) continue;

                    redSeeds.Add(pick);
                    redCells.Add(pick.ToIndex());
                    placed++;

                    // Grow irregular 2..3-cell red core cluster
                    int clusterTarget = rng.Range(2, 4);
                    GridCoord cur = pick;
                    for (int g = 1; g < clusterTarget; g++)
                    {
                        GridDirection dir = (GridDirection)rng.Range(0, 4);
                        GridCoord next = cur.Step(dir);
                        if (!next.IsValid) continue;
                        CellBlueprint nc = world.GetCell(next);
                        if (nc.Region != region || nc.Barrier != BarrierType.None || nc.IsWatchtowerPass) continue;
                        if (region == RegionId.CentralValley && next.ChebyshevDistance(world.HomeCell) < 6) continue;
                        redCells.Add(next.ToIndex());
                        cur = next;
                    }
                }
            }

            // Exact BFS distance from Red Core cells across passable terrain guarantees Red -> Yellow -> Green monotonicity!
            int[] dist = new int[GridCoord.CellCount];
            for (int i = 0; i < dist.Length; i++) dist[i] = 999;

            Queue<GridCoord> q = new Queue<GridCoord>();
            foreach (int idx in redCells)
            {
                dist[idx] = 0;
                q.Enqueue(GridCoord.FromIndex(idx));
            }

            int[] dx8 = { -1, 0, 1, -1, 1, -1, 0, 1 };
            int[] dy8 = { -1, -1, -1, 0, 0, 1, 1, 1 };
            while (q.Count > 0)
            {
                GridCoord cur = q.Dequeue();
                int curD = dist[cur.ToIndex()];
                CellBlueprint curCell = world.GetCell(cur);
                for (int k = 0; k < 8; k++)
                {
                    GridCoord nb = new GridCoord(cur.X + dx8[k], cur.Y + dy8[k]);
                    if (!nb.IsValid) continue;
                    CellBlueprint nbCell = world.GetCell(nb);
                    if (nbCell.Barrier != BarrierType.None || nbCell.Region != curCell.Region) continue;
                    int nIdx = nb.ToIndex();
                    if (dist[nIdx] > curD + 1)
                    {
                        dist[nIdx] = curD + 1;
                        q.Enqueue(nb);
                    }
                }
            }

            for (int i = 0; i < GridCoord.CellCount; i++)
            {
                CellBlueprint c = world.Cells[i];
                if (c.Barrier != BarrierType.None || c.Poi == PoiType.Home) continue;
                int d = dist[i];
                if (c.Coord.ChebyshevDistance(world.HomeCell) <= 2)
                {
                    c.Danger = DangerTier.Green;
                }
                else if (d == 0)
                {
                    c.Danger = DangerTier.Red;
                }
                else if (d <= 2)
                {
                    c.Danger = DangerTier.Yellow;
                }
                else if (d == 3 && ((c.CellSeed & 3) == 0))
                {
                    c.Danger = DangerTier.Yellow;
                }
                else
                {
                    c.Danger = DangerTier.Green;
                }
            }

            // Guarantee Home 5x5 safety buffer is strictly Green
            for (int dy = -2; dy <= 2; dy++)
            {
                for (int dx = -2; dx <= 2; dx++)
                {
                    GridCoord gc = new GridCoord(world.HomeCell.X + dx, world.HomeCell.Y + dy);
                    if (gc.IsValid && world.GetCell(gc).Barrier == BarrierType.None)
                    {
                        world.GetCell(gc).Danger = DangerTier.Green;
                    }
                }
            }
        }

        private static void PlaceAllPois(WorldDefinition world, SplitMix64 rng)
        {
            // Fixed-coast Port (2x2 on Central south coast y=18..19)
            PlacePoi(world, rng, "poi_port", PoiType.Port, "Порт", RegionId.CentralValley, 2,
                "Port", "port_location", c => c.Gy == 18 && c.Gx >= 24 && c.Gx <= 40, true);

            PlacePoi(world, rng, "poi_fishing_pier", PoiType.FishingPier, "Рыбацкий причал", RegionId.CentralValley, 1,
                "FishingPier", "fishing_pond_event_location", c => c.Gy == 18 && c.Gx >= 18 && c.Gx <= 43, true);

            // Central Valley core POIs matched to danger fade
            PlacePoi(world, rng, "poi_motel", PoiType.Motel, "Мотель", RegionId.CentralValley, 1,
                "Motel", "motel", c => c.Danger == DangerTier.Green && c.Coord.ChebyshevDistance(world.HomeCell) >= 3 && c.Coord.ChebyshevDistance(world.HomeCell) <= 8, true);

            PlacePoi(world, rng, "poi_gas_station", PoiType.GasStation, "Заправка", RegionId.CentralValley, 1,
                "New_Gas_Station_01", "new_gas_station", c => c.Danger <= DangerTier.Yellow && c.Coord.ChebyshevDistance(world.HomeCell) >= 4 && c.Coord.ChebyshevDistance(world.HomeCell) <= 10, true);

            PlacePoi(world, rng, "poi_farm", PoiType.Farm, "Ферма", RegionId.CentralValley, 2,
                "Farm_01", "farm", c => c.Danger == DangerTier.Yellow && c.Coord.ChebyshevDistance(world.HomeCell) >= 5, true);

            PlacePoi(world, rng, "poi_bunker_alpha", PoiType.BunkerAlpha, "Бункер Альфа", RegionId.CentralValley, 2,
                "Shelter_01_8", "shelter_alpha", c => c.Danger >= DangerTier.Yellow && c.Coord.ChebyshevDistance(world.HomeCell) >= 7, true);

            PlacePoi(world, rng, "poi_bunker_bravo", PoiType.BunkerBravo, "Бункер Браво", RegionId.CentralValley, 2,
                "Shelter_01_60", "shelter_beta", c => c.Danger == DangerTier.Red && c.Coord.ChebyshevDistance(world.HomeCell) >= 9, true);

            PlacePoi(world, rng, "poi_factory", PoiType.Factory, "Завод", RegionId.CentralValley, 1,
                "Trees_01_3", "factory", c => c.Danger == DangerTier.Yellow && c.Coord.ChebyshevDistance(world.HomeCell) >= 6, true);

            // East City POIs
            PlacePoi(world, rng, "poi_police", PoiType.PoliceStation, "Полицейский участок", RegionId.EastCity, 2,
                "Police_Station_01", "police_station", c => c.Danger >= DangerTier.Yellow, true);

            PlacePoi(world, rng, "poi_transport_hub", PoiType.TransportHub, "Транспортный хаб", RegionId.EastCity, 2,
                "TransportHub", "transport_hub", c => c.Danger >= DangerTier.Yellow, true);

            // North Winter Boss
            PlacePoi(world, rng, "poi_winter_boss", PoiType.WinterBoss, "Логово Борея", RegionId.NorthOakWinter, 1,
                "WinterRegion_Boss", "winter_region_boss_location", c => c.Gy >= 56 && c.Danger >= DangerTier.Yellow, true);

            // West Swamp Boss
            PlacePoi(world, rng, "poi_swamp_boss", PoiType.SwampBoss, "Логово Левиафана", RegionId.WestSwamp, 1,
                "Swamp_Region_Boss", "swamp_region_leviathan_boss_location", c => c.Danger >= DangerTier.Yellow, true);

            // South Islands POIs
            PlacePoi(world, rng, "poi_island_quarry", PoiType.IslandQuarry, "Островной карьер", RegionId.SouthIslands, 1,
                "Quarry", "quarry_location", c => c.Gx <= 30, true);
            PlacePoi(world, rng, "poi_old_mine", PoiType.OldMine, "Старая шахта", RegionId.SouthIslands, 1,
                "IslandRegion_OldMine", "old_mine_location", c => c.Gx >= 46, true);
            PlacePoi(world, rng, "poi_oil_platform", PoiType.OilPlatform, "Нефтяная вышка", RegionId.SouthIslands, 1,
                "OilPlatform", "quarry_location", c => c.Gy <= 7 && c.Gx >= 35, true);
            PlacePoi(world, rng, "poi_cave_island", PoiType.CaveIsland, "Пещерный остров", RegionId.SouthIslands, 1,
                "CaveIsland", "cave_island_location", c => c.Gy <= 7 && c.Gx <= 24, true);
        }

        private static void PlacePoi(
            WorldDefinition world, SplitMix64 rng, string id, PoiType type, string nameRu, RegionId region,
            int footprint, string gmId, string locTemplate, Func<CellBlueprint, bool> predicate, bool radioDiscoverable)
        {
            List<GridCoord> strict = new List<GridCoord>();
            List<GridCoord> relaxed = new List<GridCoord>();

            for (int y = 2; y <= GridCoord.GridSize - 2 - footprint; y++)
            {
                for (int x = 2; x <= GridCoord.GridSize - 2 - footprint; x++)
                {
                    if (!CanFitFootprint(world, x, y, footprint, region)) continue;
                    CellBlueprint anchor = world.GetCell(x, y);
                    relaxed.Add(anchor.Coord);
                    if (predicate(anchor)) strict.Add(anchor.Coord);
                }
            }

            List<GridCoord> pool = strict.Count > 0 ? strict : relaxed;
            if (pool.Count == 0) return;

            GridCoord chosen = pool[rng.Range(0, pool.Count)];
            for (int dy = 0; dy < footprint; dy++)
            {
                for (int dx = 0; dx < footprint; dx++)
                {
                    CellBlueprint c = world.GetCell(chosen.X + dx, chosen.Y + dy);
                    c.Poi = type;
                    c.PoiAnchor = chosen;
                    c.PoiFootprintSize = footprint;
                    c.PoiNameRu = nameRu;
                    c.GlobalMapLocationId = gmId;
                    c.LocationTemplateId = locTemplate;
                }
            }

            world.Pois.Add(new PoiRecord
            {
                Id = id,
                Type = type,
                NameRu = nameRu,
                Region = region,
                Anchor = chosen,
                FootprintSize = footprint,
                GlobalMapLocationId = gmId,
                LocationTemplateId = locTemplate,
                DiscoverableByRadio = radioDiscoverable
            });
        }

        private static bool CanFitFootprint(WorldDefinition world, int ax, int ay, int footprint, RegionId region)
        {
            // Keep 1-cell clearance from other POIs
            for (int dy = -1; dy <= footprint; dy++)
            {
                for (int dx = -1; dx <= footprint; dx++)
                {
                    GridCoord gc = new GridCoord(ax + dx, ay + dy);
                    if (!gc.IsValid) return false;
                    CellBlueprint c = world.GetCell(gc);
                    bool inside = dx >= 0 && dx < footprint && dy >= 0 && dy < footprint;
                    if (inside)
                    {
                        if (c.Region != region || c.Barrier != BarrierType.None || c.Poi != PoiType.None || c.IsWatchtowerPass)
                            return false;
                    }
                    else if (c.Poi != PoiType.None)
                    {
                        return false;
                    }
                }
            }
            return true;
        }

        private static void BuildRoadNetwork(WorldDefinition world)
        {
            List<GridCoord> hubs = new List<GridCoord> { world.HomeCell };
            string[] roadPoiIds = { "poi_motel", "poi_gas_station", "poi_farm", "poi_bunker_alpha", "poi_port", PassEastId, PassNorthId, PassSwampId };
            for (int i = 0; i < roadPoiIds.Length; i++)
            {
                PoiRecord p = world.FindPoiById(roadPoiIds[i]);
                if (p != null) hubs.Add(p.Anchor);
            }

            // Connect Central hubs sequentially via simple MST (Prim)
            HashSet<int> connected = new HashSet<int> { 0 };
            while (connected.Count < hubs.Count)
            {
                int bestA = -1, bestB = -1;
                double bestD = double.MaxValue;
                foreach (int a in connected)
                {
                    for (int b = 0; b < hubs.Count; b++)
                    {
                        if (connected.Contains(b)) continue;
                        double d = hubs[a].EuclideanDistance(hubs[b]);
                        if (d < bestD) { bestD = d; bestA = a; bestB = b; }
                    }
                }
                if (bestB < 0) break;
                CarveRoadAStar(world, hubs[bestA], hubs[bestB]);
                connected.Add(bestB);
            }

            // Connect East City Watchtower to Police & TransportHub
            PoiRecord eastPass = world.FindPoiById(PassEastId);
            PoiRecord police = world.FindPoiById("poi_police");
            PoiRecord hub = world.FindPoiById("poi_transport_hub");
            if (eastPass != null && police != null) CarveRoadAStar(world, eastPass.Anchor, police.Anchor);
            if (police != null && hub != null) CarveRoadAStar(world, police.Anchor, hub.Anchor);
        }

        private static void CarveRoadAStar(WorldDefinition world, GridCoord start, GridCoord goal)
        {
            int n = GridCoord.CellCount;
            double[] gScore = new double[n];
            int[] cameFrom = new int[n];
            bool[] closed = new bool[n];
            for (int i = 0; i < n; i++) { gScore[i] = 1e18; cameFrom[i] = -1; }

            List<(int idx, double f)> open = new List<(int, double)>();
            int sIdx = start.ToIndex();
            int gIdx = goal.ToIndex();
            gScore[sIdx] = 0;
            open.Add((sIdx, start.ManhattanDistance(goal)));

            while (open.Count > 0)
            {
                int bestPos = 0;
                for (int i = 1; i < open.Count; i++)
                    if (open[i].f < open[bestPos].f) bestPos = i;
                int curIdx = open[bestPos].idx;
                open.RemoveAt(bestPos);

                if (curIdx == gIdx) break;
                if (closed[curIdx]) continue;
                closed[curIdx] = true;

                GridCoord cur = GridCoord.FromIndex(curIdx);
                for (int d = 0; d < 4; d++)
                {
                    GridCoord nb = cur.Step((GridDirection)d);
                    if (!nb.IsValid) continue;
                    int nbIdx = nb.ToIndex();
                    if (closed[nbIdx]) continue;
                    CellBlueprint c = world.GetCell(nb);
                    if (c.Barrier != BarrierType.None && nbIdx != gIdx) continue;

                    double stepCost = c.HasRoad ? 0.5 : (c.Danger == DangerTier.Red ? 1.8 : 1.0);
                    double tentative = gScore[curIdx] + stepCost;
                    if (tentative < gScore[nbIdx])
                    {
                        cameFrom[nbIdx] = curIdx;
                        gScore[nbIdx] = tentative;
                        open.Add((nbIdx, tentative + nb.ManhattanDistance(goal)));
                    }
                }
            }

            if (cameFrom[gIdx] < 0) return;
            int trace = gIdx;
            while (cameFrom[trace] >= 0)
            {
                int prev = cameFrom[trace];
                GridCoord a = GridCoord.FromIndex(prev);
                GridCoord b = GridCoord.FromIndex(trace);
                LinkRoad(world.GetCell(a), world.GetCell(b));
                trace = prev;
            }
        }

        private static void LinkRoad(CellBlueprint a, CellBlueprint b)
        {
            int dx = b.Gx - a.Gx;
            int dy = b.Gy - a.Gy;
            if (dx == 1) { a.RoadMask |= RoadEdgeFlags.East; b.RoadMask |= RoadEdgeFlags.West; }
            else if (dx == -1) { a.RoadMask |= RoadEdgeFlags.West; b.RoadMask |= RoadEdgeFlags.East; }
            else if (dy == 1) { a.RoadMask |= RoadEdgeFlags.North; b.RoadMask |= RoadEdgeFlags.South; }
            else if (dy == -1) { a.RoadMask |= RoadEdgeFlags.South; b.RoadMask |= RoadEdgeFlags.North; }
        }

        private static void PlacePersistentBots(WorldDefinition world, SplitMix64 rng)
        {
            List<GridCoord> placedBotHomes = new List<GridCoord>();
            for (int i = 0; i < BotRoster.Length; i++)
            {
                var spec = BotRoster[i];
                List<GridCoord> candidates = new List<GridCoord>();
                List<GridCoord> fallback = new List<GridCoord>();

                for (int y = 2; y < GridCoord.GridSize - 2; y++)
                {
                    for (int x = 2; x < GridCoord.GridSize - 2; x++)
                    {
                        CellBlueprint c = world.GetCell(x, y);
                        if (c.Region != spec.Region || c.Barrier != BarrierType.None || c.Poi != PoiType.None || c.IsWatchtowerPass)
                            continue;
                        if (c.Coord.ChebyshevDistance(world.HomeCell) < 5) continue;

                        bool okPoi = true;
                        for (int p = 0; p < world.Pois.Count; p++)
                        {
                            if (c.Coord.ChebyshevDistance(world.Pois[p].Anchor) < 4)
                            {
                                okPoi = false;
                                break;
                            }
                        }
                        bool okBot = true;
                        for (int b = 0; b < placedBotHomes.Count; b++)
                        {
                            if (c.Coord.ChebyshevDistance(placedBotHomes[b]) < 4)
                            {
                                okBot = false;
                                break;
                            }
                        }

                        if (okPoi && okBot) candidates.Add(c.Coord);
                        else if (okBot) fallback.Add(c.Coord);
                    }
                }

                List<GridCoord> pool = candidates.Count > 0 ? candidates : fallback;
                if (pool.Count == 0) continue;

                GridCoord home = pool[rng.Range(0, pool.Count)];
                placedBotHomes.Add(home);

                int baseTier = spec.Region == RegionId.CentralValley ? 1
                    : (spec.Region == RegionId.EastCity ? 2 : 3);
                int startLevel = baseTier * 8 + rng.Range(1, 7);
                int baseWallTier = spec.Arch == BotArchetype.Builder ? Math.Min(3, baseTier + 1) : baseTier;
                GetBotBaseTemplate(baseWallTier, out string botBaseGmId, out string botBaseLocId);

                string botId = $"bot_{i + 1:D2}_{spec.Name.ToLowerInvariant()}";
                CellBlueprint cell = world.GetCell(home);
                cell.Poi = PoiType.BotBase;
                cell.PoiAnchor = home;
                cell.PoiFootprintSize = 1;
                cell.PoiNameRu = $"База: {spec.Name}";
                cell.BotOwnerId = botId;
                cell.GlobalMapLocationId = botBaseGmId;
                cell.LocationTemplateId = botBaseLocId;

                int initRep = spec.Arch == BotArchetype.Scavenger ? 15
                    : (spec.Arch == BotArchetype.Builder ? 5
                        : (spec.Arch == BotArchetype.BunkerHunter ? -5 : -45));

                List<BotItemStack> vault = new List<BotItemStack>
                {
                    new BotItemStack("wood", 20 * baseTier),
                    new BotItemStack("resource_bar_1", 8 * baseTier),
                    new BotItemStack("screws", 6 * baseTier),
                    new BotItemStack("bandage", 5 * baseTier)
                };
                if (baseTier >= 2)
                {
                    vault.Add(new BotItemStack("aid_kit", 2 * baseTier));
                    vault.Add(new BotItemStack("engine_parts", baseTier));
                    vault.Add(new BotItemStack("resource_gasoline", 4 * baseTier));
                }
                if (baseTier >= 3)
                {
                    vault.Add(new BotItemStack("resource_bar_2", 4));
                    vault.Add(new BotItemStack("grenade", 2));
                }

                BotProfile bot = new BotProfile
                {
                    BotId = botId,
                    DisplayName = spec.Name,
                    Archetype = spec.Arch,
                    HomeRegion = spec.Region,
                    HomeCell = home,
                    CurrentCell = home,
                    TargetCell = home,
                    CurrentGoal = BotGoal.IdleAtBase,
                    Level = startLevel,
                    GearTier = baseTier,
                    MaxHp = 100f + baseTier * 15f,
                    CurrentHp = 100f + baseTier * 15f,
                    WeaponId = PickWeaponForTier(baseTier, spec.Arch),
                    SecondaryWeaponId = PickSecondaryMeleeForTier(baseTier),
                    ArmorSetId = $"armor_tier_{baseTier}",
                    AmmoCount = baseTier >= 2 ? (12 + baseTier * 8) : 0,
                    GrenadesCount = baseTier >= 3 ? (spec.Arch == BotArchetype.Raider ? 2 : 1) : 0,
                    BandagesCount = 3 + baseTier * 2,
                    MedkitsCount = baseTier >= 2 ? baseTier : 0,
                    HasChopper = baseTier >= 3 || (spec.Arch == BotArchetype.Raider && baseTier >= 2),
                    HasBoat = spec.Region == RegionId.SouthIslands,
                    HasAtv = spec.Region == RegionId.WestSwamp,
                    ReputationWithPlayer = initRep,
                    LastActivitySummaryRu = "Укрепляет лагерь",
                    WealthScore = 120 + baseTier * 100,
                    BaseWallTier = baseWallTier,
                    BaseFloorCount = 9 + baseTier * 4,
                    BaseChestCount = 2 + baseTier,
                    BaseWorkbenchCount = 1 + baseTier,
                    SpikeCount = spec.Arch == BotArchetype.Builder ? 4 : baseTier,
                    TurretCount = baseTier >= 3 ? 1 : 0,
                    BaseVaultLoot = vault
                };

                world.InitialBots.Add(bot);
            }
        }

        public static void GetBotBaseTemplate(int wallTier, out string gmId, out string locId)
        {
            if (wallTier >= 4)
            {
                gmId = "Enemy_Base_02_59";
                locId = "enemy_04";
            }
            else if (wallTier == 3)
            {
                gmId = "Enemy_Base_01_9";
                locId = "enemy_03";
            }
            else if (wallTier == 2)
            {
                gmId = "Enemy_Base_01_11";
                locId = "enemy_02";
            }
            else
            {
                gmId = "Enemy_Base_01_10";
                locId = "enemy_01";
            }
        }

        public static string PickWeaponForTier(int tier, BotArchetype arch)
        {
            if (tier <= 1) return arch == BotArchetype.Raider ? "machete" : (arch == BotArchetype.BunkerHunter ? "lead_pipe" : "crowbar");
            if (tier == 2) return arch == BotArchetype.Scavenger ? "machete" : (arch == BotArchetype.Builder ? "sawblade" : "glock");
            if (tier == 3) return arch == BotArchetype.Builder ? "shotgun" : (arch == BotArchetype.Scavenger ? "glock" : "rifle_m16");
            if (arch == BotArchetype.BunkerHunter) return "rifle_svd";
            if (arch == BotArchetype.Builder) return "shotgun";
            if (arch == BotArchetype.Scavenger) return "rifle_m16";
            return "rifle_ak47";
        }

        public static string PickSecondaryMeleeForTier(int tier)
        {
            if (tier <= 1) return "crowbar";
            if (tier == 2) return "cleaver";
            if (tier == 3) return "machete";
            return "sawblade";
        }

        private static void FinalizeCellTemplatesAndElevation(WorldDefinition world, ulong seed)
        {
            for (int i = 0; i < GridCoord.CellCount; i++)
            {
                CellBlueprint c = world.Cells[i];
                double n = ValueNoise2D(seed ^ 0xBEEFUL, c.Gx * 0.14, c.Gy * 0.14);

                if (c.Barrier == BarrierType.OceanWater) c.Elevation = -1.2f;
                else if (c.Barrier == BarrierType.MountainRidge || c.Barrier == BarrierType.WorldEdge) c.Elevation = 3.2f + (float)n * 1.6f;
                else if (c.Barrier == BarrierType.ConcreteWall) c.Elevation = 2.0f;
                else if (c.Barrier == BarrierType.SwampRiver) c.Elevation = -0.45f;
                else if (c.Biome == BiomeType.LimestoneQuarry || c.Biome == BiomeType.CopperQuarry) c.Elevation = 0.7f + (float)n * 0.8f;
                else if (c.Biome == BiomeType.AshSwamp) c.Elevation = 0.05f + (float)n * 0.2f;
                else c.Elevation = 0.2f + (float)n * 0.45f;

                if (!string.IsNullOrEmpty(c.GlobalMapLocationId)) continue;

                switch (c.Biome)
                {
                    case BiomeType.Meadow:
                        c.GlobalMapLocationId = "Trees_01_1";
                        c.LocationTemplateId = "easy_forest";
                        break;
                    case BiomeType.PineForest:
                        c.GlobalMapLocationId = c.Danger == DangerTier.Red ? "Trees_01_2" : (c.Danger == DangerTier.Yellow ? "Trees_01_2" : "Trees_01_1");
                        c.LocationTemplateId = c.Danger == DangerTier.Red ? "hard_forest" : (c.Danger == DangerTier.Yellow ? "normal_forest" : "easy_forest");
                        break;
                    case BiomeType.LimestoneQuarry:
                        c.GlobalMapLocationId = c.Danger == DangerTier.Red ? "Stones_01_7" : (c.Danger == DangerTier.Yellow ? "Stones_01_6" : "Stones_01_5");
                        c.LocationTemplateId = c.Danger == DangerTier.Red ? "hard_rocks" : (c.Danger == DangerTier.Yellow ? "normal_rocks" : "easy_rocks");
                        break;
                    case BiomeType.UrbanRuins:
                        c.GlobalMapLocationId = c.Danger == DangerTier.Red ? "Stones_01_7" : "Trees_01_2";
                        c.LocationTemplateId = c.Danger == DangerTier.Red ? "hard_rocks" : "normal_forest";
                        break;
                    case BiomeType.OakForest:
                        c.GlobalMapLocationId = "Trees_02_14";
                        c.LocationTemplateId = "tier_02_oak_normal_forest";
                        break;
                    case BiomeType.SnowyPine:
                    case BiomeType.CopperQuarry:
                        c.GlobalMapLocationId = c.Danger == DangerTier.Red ? "Stones_02_79" : "Trees_02_13";
                        c.LocationTemplateId = c.Danger == DangerTier.Red ? "tier_02_winter_hard_forest" : "tier_02_winter_normal_forest";
                        break;
                    case BiomeType.AshSwamp:
                        c.GlobalMapLocationId = c.Danger == DangerTier.Red ? "Swamp_01_2" : "Swamp_01_1";
                        c.LocationTemplateId = c.Danger == DangerTier.Red ? "tier_03_hard_swamp" : "tier_03_normal_swamp";
                        break;
                    case BiomeType.RockyIsland:
                        c.GlobalMapLocationId = "Quarry";
                        c.LocationTemplateId = "quarry_location";
                        break;
                    default:
                        c.GlobalMapLocationId = "Trees_01_1";
                        c.LocationTemplateId = "easy_forest";
                        break;
                }
            }
        }
    }
}
