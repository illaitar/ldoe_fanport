# Open World 64×64 Mode — Design Specification

**Branch:** `feat/openworld-64x64` (branched from `stable-legacy-v1` / `ebb0846c`)  
**Engine Baseline:** Unity 6 (`6000.3.29f1` ARM64 Metal) + 1-to-1 ported `Client.dll` (Classic Legacy ruleset: no Trophy Road, no Settlement, no monetization, 4× craft/fuel/travel timers, classic watchtower progression).

---

## 1. Purpose & High-Level Vision

Transform the Classic Legacy single-player LDOE port into a self-contained PC open-world survival sandbox built on a finite, persistent **`64 × 64` cell world (`4,096` cells, `5.12 × 5.12 km`)** while preserving 100% of the native 1-to-1 combat, animations, crafting, inventory, vehicles, buildings, and underground dungeons from `Client.dll`.

Core pillars:
1. **Finite, handcrafted macro-world with seeded replayability:** 5 distinct macro-regions separated by physical terrain barriers and Watchtower pass gates, with seeded danger clusters (`Red Core → Yellow Ring → Green Outer`), POIs, roads, and bot bases inside each region.
2. **True cell persistence with hybrid outposts:** Player Home and any player-built Outpost cells persist permanently. Unbuilt wild cells remember every chopped tree, looted container, and killed enemy, recovering gradually over multiple in-game days.
3. **Exploration-first fog of war + Radio + Fast Travel:** Cells start hidden under per-cell fog of war until physically entered (or scouted around an unlocked Watchtower). Discovering POIs triggers notifications. CB Radio provides compass-bearing scans (35° arc on the 3D map) and raid-intercept warnings. Fast Travel via Run (Energy) or Chopper (Fuel + Road discount) works across visited cells and the immediate exploration frontier.
4. **Two-phase path to full seamless `3×3` streaming:** Phase 1 delivers the entire playable `64×64` world with fast (`~0.2 s`) border-to-border transitions and a chunk-ready disk format; Phase 2 replaces border swaps with `OpenWorldLocationModel` live `3×3` streaming and async `NavMesh` updates over the exact same save files.
5. **Beautiful 3D Grid Map (`M`):** Upgraded isometric 3D diorama grid displaying terrain relief, biome barriers, per-cell fog clouds, danger tints, POI miniatures, roads, active cell-bound events, Radio arcs, and A* Fast Travel previews.
6. **Persistent living bot-players & Rust-style raids:** 16 named autonomous survivor bots simulate farming, base building, looting, and scouting off-screen, spawn with their real gear/loot when encountered in the field, fight with utility-based tactical AI, and scout/raid player bases and outposts based on wealth vs defense.

---

## 2. World Geometry, Regions & Seeded Generation

### 2.1 Coordinate System & Cell Footprint
- **Grid dimensions:** `64 × 64` cells, indexed `(gx, gy)` where `gx ∈ [0, 63]` (West → East) and `gy ∈ [0, 63]` (South → North).
- **Physical cell size:** `80 × 80 m` (`8 × 8` tiles at `10 m` chunk scale, matching native LDOE `easy_forest`, `normal_forest`, `winter`, `swamp`, and `home` `81 × 72 m`).
- **World dimensions:** `5,120 × 5,120 m` (`5.12 × 5.12 km`).
- **Cell footprints:**
  - `1 × 1` (`80 × 80 m`): Home (`home`), Player Outposts, Bot Bases, Wild Resource cells, `Motel`, `New_Gas_Station_01`, `FishingPier`, Watchtower passes (`Tower_town`, `Tower_01_16`, `Tower_02_17`, `TowerIsland`), Dynamic Event cells.
  - `2 × 2` (`160 × 160 m`, 4 linked grid cells referencing one `poiAnchorCell`): `Farm_01`, `Police_Station_01`, `Port`, `Shelter_01_8` (Bunker Alpha surface + elevator to underground `bunker_level_1..4`), `Shelter_01_60` (Bunker Bravo surface + elevator), `TransportHub`.
- **Underground instances:** Bunker Alpha (`bunker_level_1..4`), Bunker Bravo, Laboratory, and cellars remain instanced locations entered via elevator/hatch from their surface POI cell and reset on a 12-hour timer.

### 2.2 Fixed 5-Region Macro-Geography & Barrier Gates

| Region | Grid Bounds | Biome Templates | Physical Barrier | Unlock Gate (Pass Cell) | Major POIs |
|---|---|---|---|---|---|
| **Central Valley** | `x: 16..46, y: 18..48` | Pine Forest, Limestone Quarry, Meadow | None (starting region) | Open at start | Home (`[28±2, 34±2]`), Motel, Gas Station, Farm (`2×2`), Bunker Alpha (`2×2`), Bunker Bravo (`2×2`), Port (`2×2`, south coast `y=18..19`), Fishing Pier |
| **East — City & Suburbs** | `x: 47..63, y: 18..48` | Urban Ruins, Pine/Quarry fringe | Collapsed Highway & Concrete Wall (`x = 46..47`) | **Eastern Watchtower (`Tower_town`)** at `[46, 33]` — clear zombies & repair switch | Police Station (`2×2`), Transport Hub (`2×2`), 3 Bot Bases |
| **North — Oak & Winter** | `x: 12..54, y: 49..63` | Oak Grove (`y: 49..54`), Snowy Pine & Copper (`y: 55..63`) | Impassable Mountain Ridge (`y = 48..49`) | **Northern Watchtower (`Tower_01_16`)** at `[30, 48]` — bring Generator on Chopper | Winter Boss arena, Copper Quarries, Oak Forests, 3 Bot Bases |
| **West — Swamps** | `x: 0..15, y: 18..54` | Flooded Ash Swamp, Peat & Sulfur | Deep Swamp River (`x = 15..16`) | **Swamp Watchtower (`Tower_02_17`)** at `[15, 34]` — requires ATV | Swamp Boss arena, Ash Forests, 2 Bot Bases |
| **South — Coast & Islands** | `x: 16..63, y: 0..17` | Open Ocean + Rocky/Jungle Islands | Ocean Water (`y ≤ 17`) | **Port (`Port`)** + **Boat**, then **Island Watchtower (`TowerIsland`)** at `[38, 12]` | Quarry, Old Mine, Oil Platform, Cave Island, 2 Bot Bases |

- Outer world boundary (`gx ∈ {0, 63}` or `gy ∈ {0, 63}`): impassable natural cliff/ocean wall.
- Barrier cells (`BarrierType.ConcreteWall`, `MountainRidge`, `SwampRiver`, `OceanWater`) cannot be entered or crossed on foot/Chopper and block A* pathfinding until their governing Watchtower pass is unlocked (or Boat/ATV requirement is satisfied).

### 2.3 Seeded Interior Generation (`WorldGenerator64`)
Given a 64-bit `worldSeed`, `WorldGenerator64.Generate(ulong seed)` deterministically produces the complete `WorldDefinition` (4,096 `CellBlueprint` entries) in `< 50 ms`:
1. **Assign Macro-Regions & Barriers:** Stamp the 5 region masks, impassable barrier lines, and the 4 fixed Watchtower pass cells.
2. **Place Home Base:** Pick `homeCell` in `[26..30, 32..36]`. Reserve a `5 × 5` green safety buffer around it.
3. **Place Red Danger Cores & Compute Fade (`Red → Yellow → Green`):**
   - Place `4–5` Red Core seeds in Central Valley (minimum Chebyshev distance `≥ 7` from `homeCell` and `≥ 6` from each other), `2–3` in East City, `3` in North (1 Oak, 2 Winter), `2` in West Swamp, `2` in Islands.
   - Grow each Red Core via seeded flood-fill into a `2–3`-cell irregular red cluster (`DangerTier = 3`).
   - Compute Manhattan/Chebyshev weighted distance `d` (with ±0.6 simplex noise) from every region cell to the nearest Red Core cell:
     - `d == 0` → **Red (`3`)** (`hard_forest` / `hard_stones` / heavy zombies, high-tier loot).
     - `1 ≤ d ≤ 2.5` → **Yellow (`2`)** (`normal_forest` / `normal_stones` / medium zombies).
     - `d > 2.5` → **Green (`1`)** (`easy_forest` / `easy_stones` / weak zombies).
   - Clamp `homeCell` and its immediate `3 × 3` neighborhood to Green (`1`).
4. **Place Authored POIs:** Place region POIs according to thematic danger bands (e.g., `Motel` and `New_Gas_Station_01` in Green/Yellow ring; `Farm_01` in Yellow; `Shelter_01_8` Bunker Alpha on a Yellow/Red border; `Shelter_01_60` Bunker Bravo inside a Red Core; `Port` on Central south coast `y = 18..19`; `Police_Station_01` and `TransportHub` in East City). Ensure all `2 × 2` footprints stay strictly inside their region and never overlap barriers or each other.
5. **Generate Road Network:** Connect `homeCell` → `Motel` → `New_Gas_Station_01` → `Farm_01` → `Shelter_01_8` → `Port` → `Tower_town` → `Tower_01_16` → `Tower_02_17` (and East City roads to `Police_Station_01` / `TransportHub`) using weighted A* preferring flat terrain, marking traversed cells with `HasRoad = true` and directional bitmask `RoadEdges (N|E|S|W)`.
6. **Place 16 Bot Bases:** Distribute 16 named bot home cells across regions (6 Central, 3 East, 3 North, 2 West, 2 Islands) with minimum spacing `≥ 5` cells from `homeCell` and `≥ 4` cells from POIs and each other.
7. **Assign Biome Subtypes & Cell Seeds:** Split wild cells cleanly between Forest/Quarry/Meadow according to macro-noise patches so adjacent cells form coherent forests and limestone ridges rather than random checkerboards. Each cell receives a unique `cellSeed = Hash(worldSeed, gx, gy)`.

---

## 3. Persistence, Storage & World Regeneration

### 3.1 On-Disk Directory Layout (`<persistentDataPath>/openworld_64/`)
Replaces single-blob location serialization for open-world cells with a lazy chunk store:
```
openworld_64/
  world_meta.json          # ~40-80 KB: seed, worldTimeSec, playerCell, fog[4096], unlockedPasses, radioState, activeEvents[], bots[16]
  cells/
    c_28_34.json           # Home cell (only created when visited or modified)
    c_29_34.json           # Visited wild cell
    c_35_29.json           # Persistent Bot Base cell
```
Writes are atomic (`write .tmp` → `File.Replace`) so a crash never corrupts a cell.

### 3.2 Cell Lifecycle & Regeneration Rules
Each `CellSaveData` stores:
- `int Gx, Gy`, `double LastVisitedWorldTimeSec`, `double LastRegenWorldTimeSec`
- `bool HasPlayerBuildings` (true whenever `BuilderModel` has `≥ 1` foundation, wall, furniture, chest, trap, or turret)
- `string BotOwnerId` (non-null for the 16 Bot Base cells)
- Native serialized `LocationModel` state slice: `ResourceObjects` (remaining tree/ore/berry amounts), `Chests` (item stacks), `DroppedLoot/Corpses`, `Avatars` (alive zombies/animals), and `BuilderModel` (foundations, walls, workbenches, chests, spikes, turrets).

Regeneration on entering cell `(gx, gy)` after `dt = worldTimeSec - LastRegenWorldTimeSec`:
- **Home, Player Outposts (`HasPlayerBuildings == true`), and Bot Bases (`BotOwnerId != null`):** **0% reset — 100% persistent permanently.**
- **Empty wild cells (`HasPlayerBuildings == false`, non-POI):** Every `24` in-game hours (`86,400` sim seconds) of player absence restores `+20%` of missing wild resource nodes (trees/rocks/ore/berries) and repopulates `+25%` of roaming zombies/deer up to the cell's blueprint cap, plus refreshes loot containers after `72` in-game hours. Full recovery takes 5 in-game days.
- **Surface POI cells (Motel, Farm, Police, Gas Station):** Chests and enemies reset every `48` in-game hours when empty; underground bunker instances (`bunker_level_1..4`) reset every `12` hours (preserving Legacy rebalance).

---

## 4. Fog of War, Discovery, Radio & Cell-Bound Events

### 4.1 Per-Cell Fog State (`byte Fog[4096]`)
- `0 = Unexplored`: Hidden under 3D fog clouds on the map; exact biome details and POIs concealed (only macro-region barrier silhouettes such as mountains/ocean are hinted).
- `1 = RadioHinted`: Covered by a translucent 35° Radio compass sector arc (exact cell remains fogged until entered).
- `2 = Scouted`: Revealed by activating a Watchtower (`R = 4` Chebyshev radius around the tower) — terrain, roads, and POI icons are visible on the 3D map, but the cell is not yet Fast-Travel eligible until visited (or adjacent to a visited cell).
- `3 = Visited`: Player physically stepped into the cell. Permanently revealed on the 3D map and eligible for Fast Travel.

### 4.2 Discovery Notifications
On first transition of a cell to `Visited (3)`:
- If the cell belongs to a major POI (`Shelter_01_8`, `Farm_01`, `Motel`, `Police_Station_01`, `Port`, Watchtower, etc.), immediately mark all cells of its `2×2` footprint as `Scouted`/`Visited`, show a top-center HUD toast (`"Обнаружен Бункер Альфа [39, 43]"`), play discovery SFX, and log it in the map legend.
- If the cell is a Bot Base (`BotOwnerId != null`), show `"Найдена база выжившего: Kira_99 [35, 29]"` and pin the bot's base icon on the 3D map.

### 4.3 CB Radio System (`buildingsite_radiotable`, Lv. 6)
Three functions available via the Radio interface (and automatic passive broadcast while player is anywhere on the map once built at Home):
1. **Daily Bunker Code:** Classic 5-digit Bunker Alpha code.
2. **Directional Bearing Scan** (1 scan per 4 in-game hours): Selects the nearest undiscovered major POI (or high-tier Bot Base once all region POIs are found), computes true angle `θ` and noisy distance band `[d - 2, d + 2]` from player's Home/current cell, prints `"Сигнал: Бункер Альфа — СВ, ~13–17 клеток"`, and renders a translucent `35°` compass wedge on the 3D Grid Map that persists until the POI is discovered.
3. **Raid Intercept Channel (Passive):** Whenever a Raider bot squad locks onto a player Home or Outpost, Radio intercepts their movement `1–2` in-game hours before arrival (`"Перехват рации: отряд 'Kira_99' идёт к форпосту [31, 34], ~1.5 ч"`), showing a pulsing red raid vector on the 3D map.

### 4.4 Cell-Bound Dynamic Events
Existing classic events (`Airdrop`, `Dealer`, `PlaneCrash` early-game, `RestStop` Chopper event) spawn directly onto unoccupied Green/Yellow wild cells (`HasPlayerBuildings == false`, not a POI or Bot Base) with a live countdown timer (`30–90` real minutes). They appear on the 3D Grid Map as pulsing beacons (even through fog, just like classic LDOE radio-announced drops), can be reached on foot or via Fast Travel, and attract nearby wandering bots who can contest the loot.

---

## 5. Movement, Fast Travel & Two-Phase Seamless Streaming

### 5.1 Phase 1 — Instant Edge-Swap (`M1–M2a`, Playable First)
- Reaching the `N / S / E / W` border strip (`< 2.5 m` from cell edge) of `(gx, gy)` checks if the neighbor `(gx + dx, gy + dy)` is passable (not an ocean/mountain/locked Watchtower barrier).
- If passable:
  1. Serialize current `LocationModel` asynchronously into `cells/c_XX_YY.json`.
  2. Load or generate neighbor `(gx + dx, gy + dy)` directly inside the battle scene controller **without** switching to `global_map` and **without** loading `clean_scene` (~`0.2 s` crossfade).
  3. Place player (and Chopper if riding) at the mirrored edge coordinate on the new cell (e.g., exiting East at `(78.5, 0, 31.2)` enters neighbor West at `(3.0, 0, 31.2)`), preserving heading, HP, stamina, buffs, and equipped weapon.
  4. Strip internal perimeter cliffs/walls on passable edges of wild templates while keeping cliffs/walls strictly on impassable barrier edges.

### 5.2 Phase 2 — True Seamless `3×3` Streaming (`M2b`)
- Introduces `OpenWorldLocationModel` wrapping the same `CellSaveData` files (`cells/c_XX_YY.json`) for an active `3 × 3` window (`240 × 240 m` around the player's current cell).
- World coordinates map directly: `worldPos = (gx * 80 + localX, y, gy * 80 + localZ)` (with optional floating-origin recenter every 8 cells to maintain float precision).
- Stepping across a cell line shifts the `3 × 3` window: back-row 3 cells flush to `cells/c_XX_YY.json` and despawn; front-row 3 cells stream in asynchronously via Addressables + rebuild the active `3 × 3` NavMesh patch via `NavMeshBuilder.UpdateNavMeshDataAsync` (`~20–35 ms` off main thread).
- Combat, gunfire, zombie aggro, and Chopper driving continue seamlessly across cell lines with zero pause or fade.

### 5.3 Fast Travel Rules & Formulas (`M` → 3D Grid Map)
- **Eligible targets:** Any cell with `Fog == Visited (3)` OR any passable cell orthogonally adjacent to a `Visited (3)` cell (the active exploration frontier). Deep fog cells cannot be jumped to directly.
- **Pathfinding:** A* over the `64 × 64` grid (`4`-way + diagonal `√2` cost), blocked by impassable barriers and locked Watchtower passes (`OceanWater` requires Boat from `Port`; `SwampRiver` requires ATV).
- **Costs (`D` = weighted A* path length in cells, `D_road` = road cells along path, `D_offroad = D - D_road`):**
  - **Run (on foot):**
    $$\text{Energy} = \lceil 3.5 \cdot D \rceil, \quad \text{SimTime} = 180 \text{ s} \cdot D$$
    *(Example: `10` cells = `35` energy out of `200`, `30` in-game minutes.)*
  - **Chopper (requires Chopper built & fueled):**
    $$\text{Fuel} = \lceil 1.2 \cdot (0.7 \cdot D_{\text{road}} + D_{\text{offroad}}) \rceil, \quad \text{Energy} = 0, \quad \text{SimTime} = 72 \text{ s} \cdot D$$
    *(Example: `15` cells with `10` on road = `ceil(1.2 × 12) = 15` fuel, `0` energy, `2.5×` faster, Chopper parks at target cell with full saddlebags.)*
  - **Boat / ATV:** Uses Boat fuel across ocean cells / ATV fuel across swamp cells with analogous formulas.

---

## 6. 3D Tactical Grid Map (`M`)

Replaces the legacy fixed-point `GlobalMap.unity` navigation screen with an interactive **3D Isometric Grid Map** sharing LDOE's warm lit-diorama visual style:
- **Camera & Controls:** Pan (drag / WASD), zoom (scroll wheel: macro 5-region overview ↔ zoomed `10×10` tactical neighborhood), center-on-player (`Space`), close (`M` / `Esc`).
- **Visual Layers:**
  1. **Base 3D Terrain Grid (`64 × 64` GPU-instanced tiles):** Biome surface color & elevation relief (meadow, pine, limestone, oak, snow, swamp, ocean), road splines connecting cells with `RoadEdges`, prominent 3D barrier meshes (highway wall, mountain ridge, swamp river).
  2. **Danger Fade Overlay:** Crisp subtle cell borders tinted Green / Yellow / Red on explored cells so danger gradients are immediately legible.
  3. **3D Miniatures:** Scaled landmark props on discovered POIs (Bunker hatch, Farm barn, Motel, Police HQ, Watchtowers, Player Home & Outposts, discovered Bot Bases) + animated beacons for active Events.
  4. **Per-Cell 3D Fog Layer:** Soft dark/parchment cloud tiles covering `Unexplored (0)` cells, lifting smoothly with particle fade upon discovery.
  5. **Tactical Overlays:** Translucent 35° Radio bearing wedges, pulsing red Raider movement arrows (when intercepted by Radio), A* path line on cell selection with exact Run Energy / Chopper Fuel cost tooltip and action buttons.

---

## 7. Living Persistent Bot-Players & Rust-Style Raids

### 7.1 16 Persistent Named Survivors (`BotProfile`)
Stored in `world_meta.json`, each bot has a persistent identity, home cell, evolving base, inventory, and progression:
- **Distribution:** 6 in Central Valley, 3 in East City, 3 in North Oak/Winter, 2 in West Swamp, 2 in Islands.
- **4 Archetypes:**
  - `Scavenger` (4 bots): Farms green/yellow cells, avoids fights, flees early, moderate wooden bases.
  - `Builder` (4 bots): Focuses on fortifying a multi-room stone/metal base with spikes and turrets, rich crafting chests.
  - `BunkerHunter` (4 bots): Gears up to tier 3–4, contests Airdrops and red zones, carries military loot and cards.
  - `Raider` (4 bots): Actively scouts neighboring cells for bases (both other bots and the player), builds C4/iron hatchets, launches Rust-style raids.

### 7.2 Off-Screen World Simulation Tick (`BotSimService`)
Runs every `10` in-game minutes (and catches up cleanly during Fast Travel or sleep/time-skip):
1. **Goal Selection:** Based on archetype, HP, inventory fullness, and world day: `FarmResources`, `LootPoiOrEvent`, `ReturnHomeAndUpgrade`, `ScoutMap`, `RaidTarget`.
2. **Grid Movement:** Bots advance along grid cells (`1` cell per `15–25` in-game minutes). Their `currentCell` is real — if the player enters `(gx, gy)` while `bot.CurrentCell == (gx, gy)`, **that exact bot spawns in 3D** with their current armor, weapon, HP, and carried loot! Killing them drops their real inventory and puts them on a `48`-hour respawn/recovery timer at their base with stripped starter gear.
3. **Base Evolution:** When a bot returns home with farmed resources, its real `cells/c_XX_YY.json` `BuilderModel` upgrades over game days (adds floors, upgrades walls `Lv.1 → Lv.2 → Lv.3 → Lv.4`, places workbenches, adds chests populated with real farmed loot, installs spikes/turrets).

### 7.3 Smart Tactical Combat AI (`BotTacticalAiController`)
Replaces native LDOE's simplistic straight-line bot chase with a utility-based state machine evaluated every `0.25 s`:
- **Ranged Kiting (`EngageRanged`):** Maintains `65–85%` of weapon range, strafes perpendicular to player line of fire, backs off when player closes with melee.
- **Melee Flanking (`EngageMelee`):** Approaches at an angle, backs off briefly between heavy swings instead of face-tanking blindly.
- **Cover & Healing (`TakeCoverAndHeal`):** When `HP < 55%` and holding bandages/medkits/food, breaks line of sight behind the nearest tree, rock, or wall for `2.5 s` and heals (consumes real item from bot's inventory!).
- **Opportunistic Looting (`LootContainer`):** Loots nearby chests/Airdrops/corpses when out of combat.
- **Tactical Retreat (`FleeToBorder`):** When `HP < 25%` (or outgunned with broken weapon/no meds), sprints to the nearest cell border; if they exit alive, they move to the neighbor cell in `BotSimService`, keep their loot, and increment `GrudgeAgainstPlayer`.

### 7.4 Rust-Style Scouting & Raids on Player Bases / Outposts
- **Grace Period:** For the first **3 in-game days** (and while player Level `< 10` or Home has `< 3` chests), Raider bots only scout and never breach the starter Home base. Unprotected Outposts placed in Yellow/Red zones can be raided earlier once discovered.
- **Discovery & Risk Scoring:** When a scouting bot enters a cell with `HasPlayerBuildings == true`, it records the cell in `knownPlayerBases` with:
  - `WealthScore = 50 × chestCount + 40 × workbenchCount + 0.1 × estimatedRareItemValue`
  - `DefenseScore = sum(wallTier² × 15) + 35 × spikeCount + 180 × turretCount`
- **Raid Trigger:** A Raider bot (or any bot with `GrudgeAgainstPlayer ≥ 1` after being raided/attacked) initiates a raid when `bot.RaidPower + GrudgeBonus > target.DefenseScore × 0.7` and `WealthScore ≥ 200` (with a minimum `3`-day cooldown per target base).
- **Early Warning & Resolution:**
  - The raiding bot (plus 1–2 squadmates at high tiers) travels cell-by-cell toward the target cell. If the player owns a CB Radio, an intercept alert fires `1–2` in-game hours before arrival.
  - **Live Defense (player is in the cell):** Bots spawn at the perimeter with iron hatchets/C4, breach the weakest wall segment, take real damage from spikes and turrets, fight the player using `BotTacticalAiController`, and try to grab chest loot and escape to the border.
  - **Offline/Away Resolution (player does not arrive in time):** Deterministic combat simulation resolves breach cost (walls destroyed, spikes/turrets damaged or killing raiders!). If raiders survive and breach chests, they steal up to `12` item stacks, record `RaidLogEntry`, and carry those exact stacks back to **their own persistent base cell** (`cells/c_botX_botY.json`) — allowing the player to track the raider and recover stolen loot via counter-raid!

---

## 8. Architecture Diagram & Module Boundaries

All new open-world logic lives in an isolated namespace `Client.Core.OpenWorld` inside `src/Client/Core/OpenWorld/` with thin, well-defined hooks into existing `Client.dll` classes (zero removal of serialized fields; `python3 tools/re/verify_dll_abi.py Client` must remain `[PASS]` at every commit):

```mermaid
flowchart LR
    subgraph OpenWorldCore["Client.Core.OpenWorld (New Isolated Layer)"]
        Gen["WorldGenerator64\n(seed -> 64x64 blueprint)"]
        Store["CellDiskStore\n(world_meta + cells/c_XX_YY)"]
        Path["GridPathfinder\n(A* + barriers + energy/fuel)"]
        Sim["BotAndEventSim\n(16 bots, raids, events)"]
        Radio["RadioBearingService\n(35° arc + raid intercept)"]
    end

    subgraph RuntimeAdapters["Thin Integration Hooks in Client.dll"]
        Map3D["OpenWorldMap3DController\n(64x64 instanced 3D map)"]
        Nav["CellTransitionManager\n(Phase 1 EdgeSwap -> Phase 2 3x3 Stream)"]
        BotAI["BotTacticalAiController\n(kite, cover+heal, flee, breach)"]
        Battle["Native BattleController / Builder / Inventory / Craft"]
    end

    Gen --> Store
    Store <--> Nav
    Store <--> Sim
    Sim --> Radio
    Radio --> Map3D
    Path --> Map3D
    Map3D -->|"Run (Energy) / Chopper (Fuel)"| Nav
    Nav <--> Battle
    BotAI <--> Battle
    Battle -->|"Build / Loot / Kill"| Store
```

---

## 9. Traced Worked Example (Real Numbers)

1. **Day 1, 08:00 — Fresh Start:** `worldSeed = 8842109`. `WorldGenerator64` places `homeCell = [28, 34]` (Green, `danger = 1`), `Motel = [31, 32]` (Green), `Shelter_01_8` Bunker Alpha `2×2` at `[39..40, 43..44]` (Yellow/Red border), `Tower_town = [46, 33]`, bot `Valkyrie` base at `[32, 31]`, bot `Kira_99` (Raider) base at `[35, 29]`. Only `fog[28, 34] = 3` (`1 / 4,096` visited).
2. **Day 1, 09:15 — Border Walk & Smart Bot Encounter:** Player walks East to `x = 78.8 m` in `[28, 34]` → transitions seamlessly to `[29, 34]` at `x = 2.5 m` (`fog[29, 34] = 3`, wild Green Pine Forest), then East to `[30, 34]` (Yellow ring of Red Core `[33, 35]`). `BotSimService` reports `Valkyrie.CurrentCell == [30, 34]` → `Valkyrie` spawns in 3D with leather armor, crowbar, `2` bandages, and `14` pine logs. At `22 / 100 HP`, `BotTacticalAiController` triggers `FleeToBorder`, escapes South to `[30, 33]`, retains logs, and increments `Grudge = 1`.
3. **Day 3, 14:00 — Radio Bearing & Discovery:** Player reaches Level 6, crafts `buildingsite_radiotable` at Home `[28, 34]`, and runs a scan. Nearest undiscovered major POI is `Shelter_01_8` at `[39, 43]` (`Δx = +11, Δy = +9`, `dist = 14.2`, angle `39°` NE). Radio reports `"Сигнал: Бункер Альфа — СВ, ~12–16 клеток"` and projects a `35°` NE arc on the 3D Grid Map. Player pushes NE through fog, steps into `[39, 43]` → toast `"Обнаружен Бункер Альфа [39, 43]"`, all 4 cells `[39..40, 43..44]` unlock, elevator enters `bunker_level_1`.
4. **Day 8, 11:00 — Chopper Fast Travel:** From Home `[28, 34]`, player opens 3D Grid Map (`M`) and selects visited `[39, 43]`. `GridPathfinder` finds a `15`-cell A* route (`10` paved road cells, `5` off-road cells):
   - **Run option:** `ceil(15 × 3.5) = 53` Energy, `+45` in-game min.
   - **Chopper option:** `ceil(1.2 × (10 × 0.7 + 5)) = ceil(14.4) = 15` Fuel, `0` Energy, `+18` in-game min. Player rides Chopper directly to `[39, 43]` with saddlebags intact.
5. **Day 11, 19:30 — Rust-Style Raid & Counter-Raid:** Raider `Kira_99` (`RaidPower = 240`, base `[35, 29]`) scouts player's Outpost at `[31, 34]` (`4` chests + `2` workbenches → `WealthScore = 380`; `8` Lv.1 wooden walls + `0` turrets → `DefenseScore = 120`). Because `240 > 120 × 0.7` and `380 ≥ 200`, `Kira_99` departs `[35, 29]` toward `[31, 34]` (`4` cells away ≈ `1.5` in-game hours). Home CB Radio fires an intercept warning (`"Перехват рации: 'Kira_99' идёт к форпосту [31, 34], ~1.5 ч"`). Player fast-travels to `[31, 34]` (`3` cells = `11` Energy), defends live (or, if away, loses `6` stacks which are physically deposited into `cells/c_35_29.json` chests for a counter-raid).

---

## 10. Phased Implementation Milestones & Verification

Each milestone produces a playable, ABI-verified macOS build (`[PASS] Client`) with automated headless tests + live E2E verification (and mandatory save directory cleanup after every automated test):

1. **Milestone 1 — World Core, Generator, Persistence & Border Transitions (`M1`):**
   - `WorldGenerator64` (5 regions, barriers, Watchtower passes, Red→Yellow→Green fade, roads, POIs), `CellDiskStore` (lazy `cells/c_XX_YY.json`, Outpost permanence, 24h wild regen), `FogState[4096]` + Discovery notifications, Phase-1 instant N/S/E/W border transitions, Radio directional bearing scan, cell-bound Events.
   - *Verification:* Headless generator invariant tests (all 5 regions connected via passes, Home green buffer, zero POI overlaps, fade monotonicity, deterministic seed repeatability) + live E2E border walk + cell save/reload persistence test.
2. **Milestone 2 — 3D Tactical Grid Map (`M`) & Fast Travel (`M2`):**
   - GPU-instanced `64 × 64` 3D Grid Map scene/overlay, fog clouds, barrier meshes, danger tints, POI miniatures, Radio 35° arc, A* `GridPathfinder` with Run Energy & Chopper Fuel road-discount calculation and Fast Travel execution.
   - *Verification:* A* barrier/pass unit tests + live E2E screenshots of 3D Grid Map (overview + zoomed + Radio arc + Fast Travel route).
3. **Milestone 3 — Living Bot-Players, Tactical AI & Rust-Style Raids (`M3`):**
   - `BotSimService` (16 named bots, 10-min ticks, off-screen farming/base growth, field encounter spawning), `BotTacticalAiController` (kite, cover+heal, flee, wall breach), Rust-style scouting/wealth-vs-defense raid planner, Radio raid intercept, live & deterministic offline raid resolution with counter-raidable stolen loot.
   - *Verification:* 30-day headless bot simulation test (verifying base growth, zero runaway wealth, raid trigger + loot transfer to raider base) + live E2E combat/heal/flee/raid test.
4. **Milestone 4 — Full Seamless `3×3` Streaming & Async NavMesh (`M4`):**
   - `OpenWorldLocationModel` + `3 × 3` async Addressables chunk streamer + `NavMeshBuilder.UpdateNavMeshDataAsync` over the exact `CellDiskStore` format built in M1, eliminating border fades completely.
   - *Verification:* Live E2E continuous walk & Chopper drive across 4 consecutive cells with FPS telemetry, zero NavMesh stalls, and `0` exceptions.
