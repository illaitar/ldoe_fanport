# LDOE Development, Location Testing & Debugging Workflow

All common operations go through `./scripts/ldoe`.

## 1. Environment Health & DLL Builds

```bash
# Verify Unity, dotnet, monodis, Client.dll/pdb sync, ABI parity, refs, git status
./scripts/ldoe doctor

# Rebuild fast custom overrides DLL (~0.5s, 0 ABI risk!)
./scripts/ldoe build-dll LdoeCustom

# Rebuild Client.dll (auto --no-restore, cached ABI check, skips copy if unchanged)
./scripts/ldoe build-dll Client [--fast]

# Rebuild any other src/ assembly (e.g. URP, Utils, ThirdParty)
./scripts/ldoe build-dll URP Utils

# Fast Unity script compile check (uses persistent daemon if alive, ~1.5s)
./scripts/ldoe compile-check
```

IDE tip: open `src/Ldoe.sln` in Rider or VS Code for full IntelliSense across all 57 assemblies.

---

## 1.5. Ultra-Fast Standalone Debugging (`hotpatch`, `live`, `sweep`, `find`)

Because `builds/LDOE_Playable.app` uses Mono, C# edits do not require rebuilding the macOS player in Unity Editor:

```bash
# 1. Build LDOE_Playable.app ONCE with --dev (bakes in LdoeLiveBridge + LdoeDebugOverlay + LdoeCustom.dll)
./scripts/ldoe mac --player-only --dev

# 2. After any C# edit, hotpatch DLLs straight into LDOE_Playable.app in ~50ms (no Unity!)
./scripts/ldoe hotpatch --build LdoeCustom
./scripts/ldoe hotpatch --build Client --run

# 3. Persistent Live Debug Bridge over local TCP (~0.8-1.5s per location/query, ~600 MB RAM)
./scripts/ldoe live start --preset armed_explorer
./scripts/ldoe live enter Farm_01 --check-save --shot artifacts/farm.png
./scripts/ldoe live enter Act_1_Airdrop
./scripts/ldoe live scene-tree Builder
./scripts/ldoe live ui-tree
./scripts/ldoe live inspect BuilderController
./scripts/ldoe live give wood_1 40
./scripts/ldoe live errors
./scripts/ldoe live stop

# 4. Parallel 4-worker sweep across all playable locations (~35-50s total!)
./scripts/ldoe sweep --workers 4 --preset armed_explorer

# 5. Unified SQLite index for C# symbols, Prefab<->Script GUIDs, and RE tables (~2-10ms queries)
./scripts/ldoe index
./scripts/ldoe find sym BuilderController
./scripts/ldoe find method ReloadLocation
./scripts/ldoe find prefab BuilderController
./scripts/ldoe find re TryToExecute
```

---

## 2. Testing Individual Locations

Every location test boots into an **isolated temporary save** (`artifacts/runs/<ts>/sandbox_save`), never mutating your live save, and runs `LocationHealthChecks`:
- `0` exceptions and `0` errors during load + settle
- Expected `LocationDescription.Id` loaded
- Alive player with finite coordinates + NavMesh check
- `0` `Hidden/InternalErrorShader` / null shaders
- Synchronous `CryptoManager.FlushSaveSync()` + `GetData()` round-trip (catches serialization hangs)
- Camera screenshot + structured JSON line in `artifacts/runs/<ts>/locations_report.jsonl`

```bash
# Test a single location (level 0 by default)
./scripts/ldoe test-location Farm_01

# Test a specific Bunker floor
./scripts/ldoe test-location Shelter_01_8 --level 1

# Test with a specific save preset from unity_client/Assets/LdoeDev/Presets/<name>/
./scripts/ldoe test-location Farm_01 --preset armed_explorer

# Regenerate default versioned presets (fresh_lv1, home_builder, armed_explorer)
./scripts/ldoe generate-presets

# Run the full multi-location smoke matrix (Base_01, Trees_01_1, Stones_01_5, Farm_01, Motel, Bunker L0/L1, Tower_town, Port)
./scripts/ldoe test-locations
```

---

## 3. Running Regression & Performance Suites

```bash
# Run all regression tests
./scripts/ldoe test Ldoe.Tests.Regressions

# Run a single suite
./scripts/ldoe test BuilderModeTests
./scripts/ldoe test FarmPuppySerializationTests
./scripts/ldoe test BunkerCoopEntryTests
./scripts/ldoe test GlobalMapFogTests
./scripts/ldoe test CombatAndBotAiTests
./scripts/ldoe test ClassicLegacyModeTests
./scripts/ldoe test BootAndDialogsTests

# Run PlayMode performance benchmarks (writes artifacts/runs/<ts>_bench_<tag>/perf_<tag>.txt)
./scripts/ldoe bench baseline
```

### Adding a New Bug Regression Test (Template)

Create or extend a test in `unity_client/Assets/LdoeTests/Regressions/`:

```csharp
[UnityTest]
public IEnumerator MyBug_DoesNotReoccur()
{
    yield return LdoeTestSession.EnsureBooted("Base_01", 0);
    using (LogScope logs = new LogScope())
    {
        yield return LdoeTestSession.EnterLocation("Farm_01", 0, fresh: true);
        // Strongly typed access to LdoeTestSession.GM, CurrentBattle, PlayerActionsHelper...
        logs.AssertClean("MyBug");
    }
}
```

---

## 4. Interactive Debugging in Editor & On Device

### Unity Editor — `LDOE → Location Launcher`
- Pick any location ID + floor (`0..3`), pick `Live Save` or an isolated preset (`fresh_lv1`, `home_builder`, `armed_explorer`), and click **Play Directly Here** to jump straight into that location without going through customization or GlobalMap.
- While already in PlayMode, click **Teleport Now** to switch locations instantaneously, or **Snapshot Current Save** to capture a repro state as a reusable preset.

### In-Game Debug Overlay (`LdoeDebugOverlay`)
Enabled automatically in Unity Editor and whenever built with `--dev` (`LDOE_DEV` define). Completely stripped from release builds.
- **Toggle:** `F1` on macOS/Editor, or **3-finger tap** on iPhone.
- **Tabs:**
  - `Locations` — filter/search all `GlobalMapDescription` locations, choose floor, Teleport / Reload / GlobalMap.
  - `Player` — Heal + full food/water/energy, Godmode toggle, Give Item by ID + count, Clear GlobalMap fog.
  - `Diag` — active scene & `LocationModel.Id`, player position & NavMesh status, `InputStateMachine` state, open dialog, live FPS, last 20 `[EXC]/[ERR]` from `RuntimeFileLogger`, **Test Save Sync Now**.

---

## 5. Building & Deploying macOS / iOS

```bash
# macOS ARM64 Metal (uses daemon if alive; --scripts-only skips asset re-serialization)
./scripts/ldoe mac --player-only [--scripts-only]
./scripts/ldoe mac --player-only --dev     # includes LdoeDebugOverlay, LdoeLiveBridge & RuntimePerfBench

# One-time APFS CoW iOS workspace (keeps unity_client/Library macOS-only, eliminates target-switch reimports)
./scripts/ldoe ios-workspace init

# iOS incremental Addressables + Append Xcode export + install OVER app on iPhone (preserves saves)
./scripts/ldoe ios 8
./scripts/ldoe ios 8 --dev                 # fast Debug IL2CPP + dwarf + 3-finger Debug Overlay
./scripts/ldoe ios 8 --export-only [--scripts-only]  # reuse built iOS Addressables

# Pull persistent logs (Documents/Logs/) from iPhone into logs/ios/<timestamp>/
./scripts/ldoe logs
```
