# Open World 64×64 Mode — Implementation Plan (M1–M4)

> **For agentic workers:** Implementing sequentially across Milestones M1 → M2 → M3 → M4 on branch `feat/openworld-64x64`, with TDD unit tests (`tests/OpenWorldTests`), ABI verification (`python3 tools/re/verify_dll_abi.py Client`), Unity macOS player rebuilds, live E2E visual screenshot audits, and mandatory save directory cleanup after every test run.

**Goal:** Deliver the complete Open World `64×64` mode per `docs/superpowers/specs/2026-12-28-openworld-64x64-design.md`: deterministic 5-region `64×64` world with difficulty fades and Watchtower barrier passes, lazy per-cell disk persistence with Outposts and gradual wild regen, per-cell fog of war + discovery toasts + CB Radio 35° bearing scans + cell-bound events, interactive 3D Tactical Grid Map (`M`) with A* Run/Chopper Fast Travel, 16 persistent autonomous bot-players with tactical combat AI and Rust-style raids, and seamless `3×3` neighbor streaming with async NavMesh updates.

**Architecture:** Pure .NET Standard 2.1 world/simulation core in `src/Client/Core/OpenWorld/` (zero Unity dependencies, shared directly with `tests/OpenWorldTests`), bridged to native LDOE `Client.dll` via thin Unity runtime adapters in `src/Client/Assets/Core/Game/OpenWorld/`.

**Tech Stack:** C# (.NET Standard 2.1 / .NET 7 test runner), Newtonsoft.Json, Unity 6 (`6000.3.29f1` ARM64 Metal), URP, Unity.AI.Navigation (`NavMeshBuilder.UpdateNavMeshDataAsync`), Unity.InputSystem.

## Global Constraints

- `python3 tools/re/verify_dll_abi.py Client` must return `[PASS]` (`missing_types=0`, `missing_fields=0`) after every `Client.dll` rebuild.
- Never touch `client/` (legacy Godot port).
- Never use `rm -rf` on variable paths; move test save outputs to `superseded/`.
- Always clear `~/Library/Application Support/Illaitar/Last Day on Earth/` after every automated E2E test run.
- Git commit author strictly `Nikita Alutis <illaitar@users.noreply.github.com>`, no `Co-Authored-By`, no `git push` without explicit confirmation.
- Code/comments/commits strictly in English with zero AI clutter.

---

## Milestone 1: World Core (`64×64`), Persistence, Fog, Radio, Events & Border Transitions

### Task 1.1: Core Open World Data Model & Deterministic `WorldGenerator64`
**Files:**
- Create: `src/Client/Core/OpenWorld/WorldTypes.cs`
- Create: `src/Client/Core/OpenWorld/WorldGenerator64.cs`
- Create: `tests/OpenWorldTests/OpenWorldTests.csproj`
- Create: `tests/OpenWorldTests/Program.cs`

**Interfaces:**
- Produces: `WorldDefinition WorldGenerator64.Generate(ulong seed)` containing `CellBlueprint[4096]`, `PoiRecord[]`, `BarrierPassRecord[]`, `BotProfile[16]`, `GridCoord HomeCell`.
- Invariants verified by unit tests:
  - Deterministic across repeated calls for the same seed and varied across 10 different seeds.
  - All 5 regions present with exact barrier lines and 4 Watchtower pass cells (`[46,33]`, `[30,48]`, `[15,34]`, `[38,12]`).
  - `HomeCell` inside `[26..30, 32..36]` with `5×5` Green safety buffer.
  - `Red (3) → Yellow (2) → Green (1)` monotonicity (no Red cell directly touches a Green cell without a Yellow transition except across impassable barriers).
  - Zero POI overlaps; all `2×2` POIs strictly inside their region.
  - Connected road network touching `HomeCell`, `Motel`, `New_Gas_Station_01`, `Farm_01`, `Shelter_01_8`, `Port`, and Watchtowers.
  - 16 named bots placed with spacing `≥ 5` from Home and `≥ 4` from POIs/each other.

### Task 1.2: Lazy Atomic `CellDiskStore` + Outpost Permanence & 24h Gradual Wild Regen
**Files:**
- Create: `src/Client/Core/OpenWorld/CellDiskStore.cs`
- Modify: `tests/OpenWorldTests/Program.cs`

**Interfaces:**
- Produces: `CellDiskStore(string rootDir)`, `SaveWorldMeta(WorldMetaSave)`, `LoadWorldMeta()`, `SaveCell(CellSaveEnvelope)`, `LoadCell(int gx, int gy)`, `ApplyAbsenceRegen(CellSaveEnvelope, CellBlueprint, double nowSec)`.
- Unit tests: atomic write/reload round-trip, lazy creation (unvisited cells create no file), Home/Outpost/BotBase `0%` reset after 10 days, empty wild cell `+20%` per 24h recovery up to `100%` cap after 5 days, 12h underground bunker reset tracking.

### Task 1.3: `GridPathfinder` (A* + Barriers + Run Energy & Chopper Fuel Formulas)
**Files:**
- Create: `src/Client/Core/OpenWorld/GridPathfinder.cs`
- Modify: `tests/OpenWorldTests/Program.cs`

**Interfaces:**
- Produces: `FastTravelPlan GridPathfinder.FindPath(WorldDefinition, WorldMetaSave, GridCoord from, GridCoord to, TravelCapabilities caps)` returning `Reachable`, `BlockedReason`, `Path`, `WeightedDistance`, `RoadDistance`, `RunEnergyCost`, `RunSimTimeSec`, `ChopperFuelCost`, `ChopperSimTimeSec`.
- Unit tests: barrier blocks path when Watchtower locked; unlocking pass opens path; Fast Travel rejects deep fog (`Fog == 0` with no visited neighbor) and accepts visited & frontier cells; exact formula verification (`ceil(3.5 * D)` Energy, `ceil(1.2 * (0.7 * D_road + D_offroad))` Fuel).

### Task 1.4: `RadioBearingService`, `DynamicEventService` & `OpenWorldSession`
**Files:**
- Create: `src/Client/Core/OpenWorld/RadioBearingService.cs`
- Create: `src/Client/Core/OpenWorld/DynamicEventService.cs`
- Create: `src/Client/Core/OpenWorld/OpenWorldSession.cs`
- Modify: `tests/OpenWorldTests/Program.cs`

**Interfaces:**
- Produces: daily 5-digit Bunker code, `ScanNearestUndiscoveredPoi(...)` (35° arc, Russian compass bearing, noisy `[d-2, d+2]` range, 4h cooldown), `TickEvents(double worldTimeSec)` (spawns `Airdrop`, `Dealer`, `PlaneCrash`, `RestStop` on free wild cells), `EnterCell(gx, gy)` updating `Fog[4096]` and emitting discovery toast events.

### Task 1.5: Unity M1 Runtime Hooks (`OpenWorldRuntime`, `OpenWorldHudOverlay`, Border Transitions, Radio & Outpost Building)
**Files:**
- Create: `src/Client/Assets/Core/Game/OpenWorld/OpenWorldRuntime.cs`
- Create: `src/Client/Assets/Core/Game/OpenWorld/OpenWorldHudOverlay.cs`
- Modify: `src/Client/Assets/Core/Manager/GameManager.cs`
- Modify: `src/Client/Assets/Core/Game/Battle/BattleController.cs`
- Modify: `src/Client/Assets/Core/Game/Battle/Builder/RadioStructureController.cs`
- Modify: `src/Client/Core/Manager/GameLoader/GameLoadSteps/LoadReferencesStep.cs`
- Modify: `unity_client/Assets/Scripts/LdoeApkGuidAliasLocator.cs` (add `-ldoe-diag-openworld` E2E test!)

**Verification:**
- `dotnet run --project tests/OpenWorldTests/OpenWorldTests.csproj` → all M1 unit tests PASS.
- `dotnet build src/Client/Client.csproj -c Release` + `python3 tools/re/verify_dll_abi.py Client` → `[PASS]`.
- Rebuild `LDOE_Playable.app` + run live E2E test walking across N/E borders, verifying cell save/reload persistence, barrier warning, discovery toast, Radio scan, and clean HUD screenshots + clear saves.

---

## Milestone 2: 3D Tactical Grid Map (`M`) & Fast Travel

### Task 2.1: GPU-Instanced / Chunked 3D Tactical Grid Map Renderer & Camera (`OpenWorldMap3DController`)
**Files:**
- Create: `src/Client/Assets/Core/Game/OpenWorld/OpenWorldMap3DController.cs`
- Create: `src/Client/Assets/Core/Game/OpenWorld/OpenWorldMapMeshBuilder.cs`
- Modify: `src/Client/Assets/Core/Game/OpenWorld/OpenWorldRuntime.cs`
- Modify: `src/Client/Assets/Core/Game/OpenWorld/OpenWorldHudOverlay.cs`

**Features:**
- Dedicated 3D diorama world layer (`Layer 27` / isolated world origin `(0, -500, 0)`) with dedicated tilted perspective/isometric camera, directional sun lighting, and crisp UI overlay panel.
- Chunked 3D terrain mesh (`4 × 4` chunks of `16 × 16` cells = `4,096` cells) with biome colors, elevation relief (ocean depth, valley, limestone hills, mountain ridge barrier walls, concrete highway wall, swamp river), paved road ribbons, subtle Green/Yellow/Red danger border outlines on discovered cells.
- Per-cell 3D fog-of-war cloud layer covering `Unexplored (0)` cells, smoothly hidden as cells become `Scouted (2)` or `Visited (3)`.
- 3D architectural landmark miniatures for discovered POIs (Bunkers, Farm, Motel, Gas Station, Police, Port, Watchtowers), Home/Outposts, discovered Bot Bases, and pulsing active Event beacons.
- Translucent 35° Radio compass bearing wedges and pulsing red Raid intercept vectors.
- Interactive controls: mouse pan/drag + WASD, scroll zoom (macro overview ↔ zoomed `10×10` tactical neighborhood), `Space` recenter, click any cell to preview A* path + Run Energy / Chopper Fuel cost + execute Fast Travel (`Бежать` / `На Чоппере`), `M` / `Esc` toggle.

**Verification:**
- Rebuild `Client.dll` + ABI `[PASS]` + rebuild `LDOE_Playable.app`.
- Live E2E test capturing screenshots of: 3D Grid Map macro view, zoomed tactical view with Radio bearing wedge + selected cell A* route + Energy/Fuel buttons, and post-Fast-Travel landing at the target cell + energy deduction check + clear saves!

---

## Milestone 3: 16 Living Bot-Players, Smart Tactical AI & Rust-Style Raids

### Task 3.1: Pure-C# `BotSimService` & `RaidResolver`
**Files:**
- Create: `src/Client/Core/OpenWorld/BotSimService.cs`
- Create: `src/Client/Core/OpenWorld/RaidResolver.cs`
- Modify: `src/Client/Core/OpenWorld/OpenWorldSession.cs`
- Modify: `tests/OpenWorldTests/Program.cs`

**Features:**
- 16 named `BotProfile` survivors with 4 archetypes (`Scavenger`, `Builder`, `BunkerHunter`, `Raider`), persistent `homeCell`, `currentCell`, `level`, `gearTier`, `hp`, real `InventoryStacks`, `BaseWallTier (1..4)`, `SpikeCount`, `TurretCount`, `KnownPlayerBases`, `GrudgeAgainstPlayer`.
- 10-minute off-screen simulation ticks (and catch-up across Fast Travel): farming, POI/event looting, returning home to upgrade walls/chests/workbenches/defenses in real `cells/c_XX_YY.json`, bot-vs-bot raids, and Rust-style player base/outpost scouting.
- `WealthScore` vs `DefenseScore` raid planner with 3-day / Lv.10 starter Home grace period, Radio intercept warning (`1–2` in-game hours ahead), and deterministic offline raid resolution depositing stolen stacks directly into `cells/c_botX_botY.json` for counter-raids!

**Unit Tests:**
- 30-day headless simulation test verifying all 16 bots progress naturally without runaway wealth/NaNs, bases grow walls/chests/defenses, Raider scouts detect wealthy undefended outpost, Radio intercept fires before arrival, offline raid respects spikes/turrets and deposits stolen stacks into raider's base cell.

### Task 3.2: Live Field Spawning & Utility `BotTacticalAiController`
**Files:**
- Create: `src/Client/Assets/Core/Game/OpenWorld/BotTacticalAiController.cs`
- Create: `src/Client/Assets/Core/Game/OpenWorld/OpenWorldBotBridge.cs`
- Modify: `src/Client/Assets/Core/Game/OpenWorld/OpenWorldRuntime.cs`

**Features:**
- Spawns real named persistent bots whose `CurrentCell == ActiveCell` using native `LocationModel` character spawning + equips their real gear/weapon + populates their real drop loot on death + renders clean nameplate/archetype badge.
- Utility AI (`0.25 s` tick): `EngageRanged` (kite at `65–85%` weapon range + lateral strafe), `EngageMelee` (flank + step-back), `TakeCoverAndHeal` (move behind nearest obstacle at `<55% HP` and consume real bandage/medkit), `LootContainer`, `BreachWall` (during live raids), `FleeToBorder` (retreat at `<25% HP` → moves bot to neighbor cell in `BotSimService`, keeps loot, adds grudge).
- Live Raid Defense spawning when a Raider squad reaches the player's currently occupied Home/Outpost!

**Verification:**
- Headless 30-day bot sim tests PASS + ABI `[PASS]` + live E2E bot encounter/heal/flee & raid warning screenshot verification + clear saves!

---

## Milestone 4: Full Seamless `3×3` Streaming & Async NavMesh

### Task 4.1: `OpenWorldSeamlessStreamer` & Expanded Async `3×3` NavMesh
**Files:**
- Create: `src/Client/Assets/Core/Game/OpenWorld/OpenWorldSeamlessStreamer.cs`
- Modify: `src/Client/Location/GeneratorController/NavMeshBaking/RegularLocationNavMeshBaker.cs`
- Modify: `src/Client/Assets/Core/Game/Battle/BattleController.cs`
- Modify: `src/Client/Assets/Core/Game/OpenWorld/OpenWorldRuntime.cs`

**Features:**
- Renders and maintains the live `3 × 3` neighborhood (`240 × 240 m`) around `ActiveCell`: center cell runs full native `BattleController` + `LocationController`, while the 8 adjacent cells stream asynchronously as real 3D neighbor terrain/prop/road/barrier/landmark chunks aligned seamlessly at `(dx * cellW, 0, dy * cellD)`!
- Strips internal perimeter exit walls on passable cell seams and displays physical rock/concrete/water walls on impassable barrier edges.
- Asynchronously builds expanded `3 × 3` walkable `NavMeshData` via `NavMeshBuilder.UpdateNavMeshDataAsync` so the player, Chopper, zombies, and tactical bots move smoothly across cell borders without NavMesh cutoffs.
- Crossing a cell boundary triggers an in-place seamless cell shift (re-centering origin, flushing trailing 3 cells to `CellDiskStore`, streaming leading 3 cells in background) with zero loading screen, zero camera cut, and continuous movement!

**Verification:**
- Full end-to-end automated macOS player test walking continuously across 4 consecutive cells, opening the 3D Grid Map (`M`), running a Radio scan, executing Chopper/Run Fast Travel, verifying persistent tree/building/bot state across cell reloads, visually inspecting ALL captured screenshots (`0` exceptions, `0` errors), verifying ABI `[PASS]`, and clearing all test saves!
