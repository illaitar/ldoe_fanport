# LDOE Unity 6 — Architecture & Codebase Map

## High-Level Layering

The repository separates **decompiled game assemblies** (`src/`) from **our own Unity runtime, editor, and test assemblies** (`unity_client/Assets/Ldoe*/`):

| Layer | Path | Built By | Ships in Release? | Notes |
|---|---|---|---|---|
| **Decompiled Game DLLs** | `src/*/` (56 `.csproj`, `src/Ldoe.sln`) | `dotnet build` → `Assets/Plugins/*.dll` | Yes | **ABI-locked** against `superseded/original_dummy_dlls/` via `tools/re/verify_dll_abi.py` so every ripped prefab/scene/ScriptableObject deserializes untouched. |
| **Custom Game Internals** | `src/Client/LdoeCustom/` | Part of `Client.dll` | Yes | Isolated home for Classic Legacy overrides (`Overrides/`), runtime logger/batcher (`Runtime/`), and minimal boot hooks (`Hooks/DevBootConfig.cs`). Decompiled files only hold 1-line hook calls. |
| **Unity Runtime Layer** | `unity_client/Assets/LdoeRuntime/` (`Ldoe.Runtime.asmdef`) | Unity (~1 s) | Yes (`Debug/` stripped without `LDOE_DEV`) | Pure Addressables GUID alias locator (`LdoeApkGuidAliasLocator.cs`) + dev-only `LdoeDebugOverlay` and `RuntimePerfBench` under `#if LDOE_DEV \|\| DEVELOPMENT_BUILD \|\| UNITY_EDITOR`. Preserved in `Assets/link.xml`. |
| **Unity Editor Tooling** | `unity_client/Assets/LdoeDev/` (`Ldoe.Dev.Editor.asmdef`) | Unity Editor (~1 s) | No (`Editor` only) | Modular build pipelines (`Build/`), `LocationLauncherWindow` & `SavePresetManager` (`Tools/`), and versioned save presets (`Presets/`). |
| **PlayMode Test Suite** | `unity_client/Assets/LdoeTests/` (`Ldoe.Tests.PlayMode.asmdef`) | Unity Test Framework (~1 s) | No (`UNITY_INCLUDE_TESTS`) | Strongly typed PlayMode harness (`LdoeTestSession`, `LocationHealthChecks`), per-location smoke matrix, regression suites, and performance benchmarks. |
| **Ripped Unity Assets** | `unity_client/Assets/{Scenes,Mesh,Material,...}` | Unity AssetDatabase | Yes (Addressables) | Ignored by git except `Assets/Editor/` (ripped editor helpers), `Assets/Ldoe*/`, `Assets/link.xml`, `Packages/`, `ProjectSettings/`. |

---

## Why `.asmdef` + `overrideReferences` Matters

All 105 managed plugin DLLs in `unity_client/Assets/Plugins/*.dll.meta` have `isExplicitlyReferenced: 1` so Unity's default `Assembly-CSharp` / `Assembly-CSharp-Editor` do not collide with ripped `Assets/Scripts/Assembly-CSharp/`.

Every custom Unity assembly (`Ldoe.Runtime`, `Ldoe.Dev.Editor`, `Ldoe.Tests.PlayMode`) sets:
- `"overrideReferences": true`
- `"precompiledReferences": ["Client.dll", "Kefir.Ldoe.Common.Models.dll", ...]`

This gives full compile-time typing (`GameManager.Instance`, `LocationsManager`, `BattleController`, `BuilderController`, `Player`, `References`) and ~1 s incremental recompilation without rebuilding the 15,394-file `Client.dll`.

---

## Boot Pipeline & `DevBootConfig` Hooks

Normal boot runs `Start.unity` → `GameManager` → `GameLoader`:
1. `LoadReferencesStep` loads bundled `StreamingAssets/refs/*` on a background thread and runs `LdoeCustom.Overrides.LegacyOverridesPipeline.Apply(repositories)`.
2. `LoadPlayerStep` initializes `TsNow` offline and loads local save via `CryptoManager` → `SaveRootPath.Get()`.
3. `StartSceneInitializationStep` invokes `SingleSceneSelector`, optionally shows `customization`, and switches to `"battle"` or `"global_map"`.

`LdoeCustom.Hooks.DevBootConfig` adds three minimal, zero-ABI-impact hooks (no-op when unset):
1. **`SaveRootPath.Get()`** — redirects save folder to `LDOE_SAVE_DIR` / `DevBootConfig.SaveDirOverride` so tests and presets never touch live saves.
2. **`StartSceneInitializationStep.ShowCustomizationDialogOrStartGame()`** — skips character customization when `SkipCustomization` is true.
3. **`SingleSceneSelector.Start()`** — jumps directly to `StartLocationId` + `StartLevel` (with optional `FreshLocation` reload) by calling `GlobalMapMovement.SetLocation` and resolving the exact target scene from `References.LocationsView`.

---

## Hard Rules

- **Never break `Client.dll` ABI:** always run `./scripts/ldoe build-dll Client` after editing `src/Client/`. `missing_types` must stay `0`.
- **Keep `.dll` and `.pdb` in sync:** `scripts/ldoe doctor` verifies `Client.dll` and `Client.pdb` timestamps match.
- **No new monolithic `[InitializeOnLoad]` verifiers or `/tmp/*.flag` sentinels:** write NUnit `[UnityTest]` suites in `Assets/LdoeTests/` using `LdoeTestSession` and `ReportArtifacts`.
- **No hardcoded machine paths:** use `scripts/ldoe`, `UNITY_EDITOR_DIR`, `LDOE_ARTIFACTS_DIR`, and `Directory.Build.props`.
