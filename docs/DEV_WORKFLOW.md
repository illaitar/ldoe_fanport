# LDOE Development, Location Testing & Debugging Workflow

All common operations go through `./scripts/ldoe`.

## 1. Environment Health & DLL Builds

```bash
# Verify Unity, dotnet, monodis, Client.dll/pdb sync, ABI parity, refs, git status
./scripts/ldoe doctor

# Rebuild Client.dll (copies .dll + .pdb to Assets/Plugins and verifies 100% ABI parity)
./scripts/ldoe build-dll Client

# Rebuild any other src/ assembly (e.g. URP, Utils, ThirdParty)
./scripts/ldoe build-dll URP Utils

# Fast headless Unity script compile check (verifies Ldoe.Runtime, Ldoe.Dev.Editor, Ldoe.Tests.PlayMode)
./scripts/ldoe compile-check
```

IDE tip: open `src/Ldoe.sln` in Rider or VS Code for full IntelliSense across all 56 assemblies.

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
# macOS ARM64 Metal (fast player-only rebuild reusing Addressables)
./scripts/ldoe mac --player-only
./scripts/ldoe mac --player-only --dev     # includes LdoeDebugOverlay & RuntimePerfBench

# iOS incremental Addressables + Xcode export + install OVER app on iPhone (preserves saves)
./scripts/ldoe ios 8
./scripts/ldoe ios 8 --dev                 # dev build with 3-finger Debug Overlay
./scripts/ldoe ios 8 --export-only         # reuse built iOS Addressables

# Pull persistent logs (Documents/Logs/) from iPhone into logs/ios/<timestamp>/
./scripts/ldoe logs
```
