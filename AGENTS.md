# AGENTS.md — LDOE Unity 6 Port (`perf/v3-2x-opt`)

Single source of truth for AI coding agents working in this repository.

## 1. Repository Map

| Path | Role | Compile / Verification |
|---|---|---|
| `src/` (`src/Ldoe.sln`, 57 `.csproj`) | Decompiled LDOE v1.55.2 C# assemblies built into `unity_client/Assets/Plugins/*.dll` | `./scripts/ldoe build-dll Client` (~11s full / ~1.8s warm, cached ABI check) |
| `src/LdoeCustom/` | **Fast-compiling custom overrides (`LdoeCustom.dll`, 7 files)**: Classic Legacy/Non-P2W overrides dispatched via thin `LegacyOverridesHook` in `Client.dll` | `./scripts/ldoe build-dll LdoeCustom` (**~0.5s**, 0 ABI risk) |
| `src/Client/LdoeCustom/` | Thin hooks & runtime helpers inside `Client.dll`: `Hooks/` (`DevBootConfig`, `LegacyOverridesHook`), `Runtime/` (`RuntimeFileLogger`, `RuntimeStaticBatcher`) | Part of `Client.dll` |
| `unity_client/Assets/LdoeRuntime/` | `Ldoe.Runtime.asmdef` — Addressables GUID alias locator + dev-only `LdoeDebugOverlay`, `LdoeLiveBridge` (TCP NDJSON control), `RuntimePerfBench` (`#if LDOE_DEV \|\| DEVELOPMENT_BUILD \|\| UNITY_EDITOR`) | Unity (~0.8 s) |
| `unity_client/Assets/LdoeDev/` | `Ldoe.Dev.Editor.asmdef` — Editor-only build pipelines (`Build/`), `LocationLauncherWindow`, `SavePresetManager`, `LdoeEditorDaemon` (`Tools/`), `Catalog/catalog.json`, `Presets/` | Unity Editor (~0.8 s) |
| `unity_client/Assets/LdoeTests/` | `Ldoe.Tests.PlayMode.asmdef` — Strongly typed Unity Test Framework suite (`Harness/`, `Locations/`, `Regressions/`, `Perf/`, `Tools/`) | `./scripts/ldoe test ...` |
| `scripts/ldoe` | Unified CLI for builds, tests, location smoke checks, catalog, save dumps, patches, daemon, iOS deploy | `./scripts/ldoe --help` |
| `artifacts/` | Git-ignored test runs (`summary.md`, `errors.log`, `locations_report.jsonl`, `shots/*.png`), daemon IPC | Read `summary.md` first, never raw `unity_test.log` |

## 2. Hard Rules (Never Violate)

1. **`Client.dll` ABI is locked.** After ANY edit in `src/<Asm>/`, run `./scripts/ldoe build-dll <Asm>` (verifies `missing_types=0` against `superseded/original_dummy_dlls/` and syncs `.dll` + `.pdb`). Never delete/rename serialized MonoBehaviour/ScriptableObject classes or fields.
2. **Keep decompiled edits thin and tagged.** Put new logic in `src/Client/LdoeCustom/` or `unity_client/Assets/Ldoe*/`. Every edit inside decompiled `src/` files must carry a `// LDOE_PATCH: <reason>` comment (inspect via `./scripts/ldoe patches`).
3. **Never touch `Assets/Plugins/*.dll.meta` (`isExplicitlyReferenced: 1`).** Custom Unity code lives in `.asmdef` folders with `"overrideReferences": true` and `"precompiledReferences": ["Client.dll", ...]`, giving full static typing and sub-second recompiles.
4. **Never run two Unity processes on `unity_client/` simultaneously.** `scripts/ldoe` enforces `artifacts/.unity.lock` and auto-routes commands through the persistent Editor daemon (`./scripts/ldoe daemon start`) when running.
5. **No `[InitializeOnLoad]` test verifiers, no `/tmp/*.flag` sentinels, no hardcoded `/Users/...` paths.** All automated checks belong in `unity_client/Assets/LdoeTests/` as `[UnityTest]` using `LdoeTestSession` and `ReportArtifacts`.
6. **Check real IDs before writing code.** Never guess location/item/dialog IDs — query `./scripts/ldoe catalog <locations|items|dialogs|avatars> [query]`.
7. **Git safety:** Author strictly `Nikita Alutis` (no AI attribution). Never `git push`, `rm -rf`, or mutate live player saves without explicit user confirmation.

## 3. Essential Commands

```bash
# Fast standalone live debugging (~1s per command, no Unity Editor needed!)
./scripts/ldoe hotpatch --build LdoeCustom  # rebuild LdoeCustom.dll (~0.5s) & patch into LDOE_Playable.app (50ms)
./scripts/ldoe live start --preset armed_explorer
./scripts/ldoe live enter Farm_01 --check-save --shot artifacts/farm.png
./scripts/ldoe live scene-tree Builder
./scripts/ldoe live ui-tree
./scripts/ldoe live inspect BuilderController
./scripts/ldoe live errors
./scripts/ldoe live stop
./scripts/ldoe sweep --workers 4            # parallel 4-worker sweep across all playable locations (~40s)

# Instant SQLite code / Prefab<->Script / RE lookup (~2-10ms)
./scripts/ldoe index                        # build/refresh artifacts/ldoe_index.sqlite
./scripts/ldoe find sym BuilderController   # C# type + file:line + Unity fileID
./scripts/ldoe find method ReloadLocation   # C# method lookup
./scripts/ldoe find inherits ControllerBase # subtypes
./scripts/ldoe find prefab BuilderController # Unity prefabs/scenes using that script!
./scripts/ldoe find re TryToExecute         # decompile/re_index RVA symbol lookup
./scripts/ldoe find str "farm_puppy"        # RE string table lookup

# One-command smart verification (rebuilds changed src/ DLLs, checks compile, runs fast tests)
./scripts/ldoe check                 # fast smoke + builder checks
./scripts/ldoe check --all           # full regressions + location matrix

# Persistent Editor daemon (cuts Editor tests to ~5-20s & speeds up mac/ios builds)
./scripts/ldoe daemon start          # launch once in background
./scripts/ldoe daemon status
./scripts/ldoe daemon stop

# Build & health
./scripts/ldoe doctor
./scripts/ldoe build-dll LdoeCustom  # ~0.5s
./scripts/ldoe build-dll Client [--fast]
./scripts/ldoe compile-check

# Testing locations & regressions in Unity Editor (always read printed summary.md)
./scripts/ldoe test-location Farm_01
./scripts/ldoe test-location Shelter_01_8 --level 1 --preset armed_explorer
./scripts/ldoe test-locations
./scripts/ldoe test-all-locations --shard 1/4
./scripts/ldoe test Ldoe.Tests.Regressions
./scripts/ldoe test BuilderModeTests
./scripts/ldoe bench baseline

# Introspection (instant, no Unity needed)
./scripts/ldoe catalog locations farm
./scripts/ldoe catalog items wood
./scripts/ldoe catalog dialogs
./scripts/ldoe save dump armed_explorer --summary
./scripts/ldoe save dump fresh_lv1 --key player.character.stats
./scripts/ldoe patches

# Builds & iOS
./scripts/ldoe mac --player-only [--dev] [--scripts-only]
./scripts/ldoe ios-workspace init           # one-time APFS CoW unity_client_ios/ (no Library target switch)
./scripts/ldoe ios 8 [--dev] [--export-only] [--scripts-only]
./scripts/ldoe logs
```

## 4. Key Runtime Type Map (`Client.dll`)

```text
GameManager.Instance
├── LoadCompleted : bool
├── References : Client.Models.References.References
│   ├── GlobalMaps["0"].Locations : Dictionary<string, GlobalMapLocationDescription>
│   ├── LocationsView[levelId].Scene : string ("battle", "bunker_lobby", "bunker_level_0", ...)
│   ├── InventoryStacks, BuildInventoryStack(id, initNode)
│   ├── BuilderFoundaments, BuilderWalls, BuilderFurnitures, FurnitureViews, Workbenches, Dialogs
├── Player : Assets.Core.Models.Users.Player
│   ├── Character : CharacterModel (Position, Stats["health"|"hunger"|"thirst"], Inventories, Hit())
│   ├── GlobalMapMovement : GlobalMapMovement (HomeLocationId, SetLocation(), IsInsideLocation)
│   └── Resources["level"], Context.SyncModels.UserModel.Resources.Get<RenewableResource>("energy")
├── LocationsManager : LocationsManager (Current : LocationModel, GlobalMap.ReloadLocation(), LeaveLocation())
├── GameSceneManager : GameSceneManager (CurrentScene.View.Id, IsLoading, SwitchLevel(sceneId))
├── CryptoManager : CryptoManager (SaveInProgress, FlushSaveSync(), GetData(refs), SetForcedSave())
├── ModelView.DialogsModel (ShowDialogAsync, ShowOverlayDialog, HideDialog, HideAllOverlayDialogs)
└── InputController.InputModel.StateMachine (State : InputState)

Scene controllers (FindFirstObjectByType<T>()):
├── BattleController (BuilderController, BattleUiController, BattleUiModelView, DialogsController, CharacterGeneration)
└── GlobalMapController (Container, GlobalMapUiController)
```

## 5. Known Gotchas

- **Home location ID is `"home"`** (not `"Base_01"`, though `SingleSceneSelector` & `LdoeTestSession.ResolveLocationId` accept `"Base_01"` as an alias).
- **Resource item IDs:** raw wood/stone are `"wood_1"` / `"stone_1"`, processed are `"resource_plank_1"`, `"resource_bar_1"`, `"resource_stoneblock"`. Always check `./scripts/ldoe catalog items <q>`.
- **Async save race:** `CryptoManager` runs periodic `SaveJob` coroutines. Always `yield return LdoeTestSession.WaitForSaveIdle();` before `ReloadLocation()` or `FlushSaveSync()`, otherwise `SaveJob` logs `save_error: change_data_while_saving`.
- **Unity fake-null trap:** Never use C# `?.` on `UnityEngine.Object` fields (e.g., `scheme?.activeSelf` throws `UnassignedReferenceException`); always check `obj != null`.
- **Namespace quirk:** `BuilderModel` is in `namespace Core.Models.Builder` (not `Assets.Core.Models.Builder`).
- **`Ldoe.Runtime` stripping:** Any new type in `LdoeRuntime` required at runtime on iOS is preserved via `unity_client/Assets/link.xml`.

## 6. Adding a Bug Regression Test

1. Add a `[UnityTest]` method to an existing fixture in `unity_client/Assets/LdoeTests/Regressions/` (or create a new file there).
2. Boot/reset via `yield return LdoeTestSession.EnsureBooted("home", 0);` and `yield return LdoeTestSession.ResetForTest();`.
3. Wrap assertions in `using (LogScope logs = new LogScope()) { ... logs.AssertClean("MyTest"); }`.
4. Use `ReflectionInspect.Get/Call/SetField` ONLY for genuinely private fields (it throws `MissingMemberException` immediately if renamed).
5. Run `./scripts/ldoe test MyTestName` and inspect `summary.md`.

Further details: [docs/ARCHITECTURE.md](docs/ARCHITECTURE.md), [docs/DEV_WORKFLOW.md](docs/DEV_WORKFLOW.md).
