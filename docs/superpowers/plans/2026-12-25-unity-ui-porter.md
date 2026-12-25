# Unity UI Porter & Renderer Plugin (`addons/unity_ui_porter`) Implementation Plan

> **For agentic workers:** Execute task-by-task with TDD, clean boundaries, headless unit tests, live Metal captures, and blind visual QA (`visual-qa-critic-v2`).

**Goal:** Build the hybrid Godot plugin `addons/unity_ui_porter` (uGUI 2-pass layout/renderer + UI Toolkit UXML/USS Flexbox + serialized C# `MonoBehaviour` bindings + `.tscn` / `*Bindings.gd` exporter + Godot EditorPlugin dock), upgrade `packs/ui.ldoepak` to v3, and migrate all 16 UI views in `client/src/ui/views/` with Before/After Metal proof collages.

**Architecture:** Python extractor v3 compiles all 1,303 uGUI trees + 7 UXML/USS screens + C# controller serialized field bindings into backward-compatible `packs/ui.ldoepak` v3. `client/addons/unity_ui_porter/` provides native Godot runtime nodes (`UnityCanvas`, `UnityLayoutGroup`, `UnityImage`, `UnityWidgetControls`, `UnityStateController`, `UnityUiBindings`, `UnityUxmlView`, `UnityUiRuntime`), an AOT `.tscn` + `*Bindings.gd` exporter (`UnityTscnExporter`, `UnityUiPorterCli`), and a Godot `EditorPlugin` dock. All 16 views migrate in 3 verified waves onto ported `.tscn` scenes and C# bindings.

**Tech Stack:** Python 3.12 (`UnityPy`, `zstandard`, `Pillow`), Godot 4.8 (GDScript, Forward+ Metal), `packs/ui.ldoepak` (`LPK1` Zstd).

## Global Constraints
- Author all git commits as `Nikita Alutis <illaitar@users.noreply.github.com>`; never add `Co-Authored-By`; never run `git push` without explicit confirmation.
- Keep all code in pure GDScript / Python with zero AI/Russian comments; keep user-facing game text in authentic Russian (`I2.Loc`).
- Archive all 39 baseline `BEFORE` screenshots before modifying any UI view; produce side-by-side `ДО | ПОСЛЕ` collages for every migrated screen.
- Every wave must pass `TestUnityUiPorter.tscn` + all 7 game headless suites (`415+ PASSED, 0 FAILED, 0 SCRIPT ERROR`) + blind QA (`0 CRITICAL, 0 MAJOR`).

---

### Task 1: Upgrade APK UI Extractor to v3 (`unity_ui.py` + `compile_uxml.py` + `compile_ui.py`)

**Files:**
- Modify: `tools/apk_compiler/unity_ui.py`
- Create: `tools/apk_compiler/compile_uxml.py`
- Modify: `tools/apk_compiler/compile_ui.py`
- Test: `tools/apk_compiler/test_ui_v3.py`

**Interfaces:**
- Produces: `packs/ui.ldoepak` v3 containing backward-compatible uGUI JSON trees enriched with `bindings` (C# `MonoBehaviour` serialized node/sprite/list fields), `image.ppu_mult`, `scroll_rect.{viewport,content,h_bar,v_bar}`, `slider.{fill_rect,handle_rect,direction}`, `toggle`, `aspect_fitter`, `anim_states`, plus all 7 UI Toolkit screens under `uxml/<Name>`.
- Re-runs `compile_ui.py` and validates via `test_ui_v3.py` (verifying `ConversionPanel` bindings `MaterialCells[4]`, `FuelCell`, `ResultCell`, `RecipesButton`, `ProgressBar`, `FuelBar`, `CraftDialogNew` bindings, and `uxml/NewTrophyRoadDialog` rules & elements).

### Task 2: Build Core Godot Addon `client/addons/unity_ui_porter/`

**Files:**
- Create: `client/addons/unity_ui_porter/plugin.cfg`
- Create: `client/addons/unity_ui_porter/plugin.gd`
- Create: `client/addons/unity_ui_porter/runtime/UnityCanvas.gd`
- Create: `client/addons/unity_ui_porter/runtime/UnityLayoutGroup.gd`
- Create: `client/addons/unity_ui_porter/runtime/UnityImage.gd`
- Create: `client/addons/unity_ui_porter/runtime/UnityWidgetControls.gd`
- Create: `client/addons/unity_ui_porter/runtime/UnityStateController.gd`
- Create: `client/addons/unity_ui_porter/runtime/UnityUiBindings.gd`
- Create: `client/addons/unity_ui_porter/runtime/UnityUxmlView.gd`
- Create: `client/addons/unity_ui_porter/runtime/UnityUiRuntime.gd`
- Create: `client/addons/unity_ui_porter/exporter/UnityTscnExporter.gd`
- Create: `client/addons/unity_ui_porter/exporter/UnityUiPorterCli.gd`
- Create: `client/addons/unity_ui_porter/editor/UnityUiDock.gd`
- Create: `client/addons/unity_ui_porter/editor/UnityUiDock.tscn`
- Modify: `client/project.godot` (enable `unity_ui_porter` plugin in `[editor_plugins]`)
- Modify: `client/src/ui/runtime/UnityUiBuilder.gd` (delegate to `UnityUiRuntime` for seamless backward compatibility)
- Test: `client/src/tests/TestUnityUiPorter.gd` + `client/src/tests/TestUnityUiPorter.tscn`

**Interfaces:**
- Produces: `UnityUiRuntime.instantiate(ui_key, viewport_size, open_dialog) -> UnityUiInstance`, `UnityTscnExporter.export_screen(ui_key, out_tscn, out_bindings_gd) -> Dictionary`, `UnityUiBindings.get_node_ref(script, field) -> Control`, `UnityUxmlView.set_element_class(ctrl, cls_name, enabled)`.

### Task 3: Batch-Export All Target APK Screens into `client/ui_ported/*.tscn` + `*Bindings.gd`

**Files:**
- Create: `client/ui_ported/*.tscn` and `client/ui_ported/*Bindings.gd` (via `UnityUiPorterCli.gd --preset ldoe_all`)
- Verify every generated `.tscn` loads cleanly via `ResourceLoader.load()` with zero errors in `TestUnityUiPorter.tscn`.

### Task 4: Wave 1 Migration (5 Core Gameplay Views)

**Files:**
- Modify: `client/src/ui/views/BattleHudView.gd`
- Modify: `client/src/ui/views/InventoryDialogView.gd`
- Modify: `client/src/ui/views/LootDialogView.gd`
- Modify: `client/src/ui/views/CraftDialogView.gd`
- Modify: `client/src/ui/views/DeathAndUtilityViews.gd`
- Verify: `TestRunner.tscn`, `FullUxAudit.tscn`, blind QA critic on all Wave 1 screens (`ux_01..ux_04`, `ux_06..ux_13`, `ux_18`, `ux_19`, `03b`, `03c`).

### Task 5: Wave 2 Migration (6 Map / Bunker / System Views)

**Files:**
- Modify: `client/src/ui/views/GlobalMapView.gd`
- Modify: `client/src/ui/views/LiftDialogView.gd`
- Modify: `client/src/ui/views/BunkerCouponView.gd`
- Modify: `client/src/ui/views/TerminalDialogView.gd`
- Modify: `client/src/ui/views/BravoTerminalView.gd`
- Modify: `client/src/ui/views/PerkModalView.gd`
- Modify: `client/src/ui/views/SettingsDialogView.gd`
- Verify: `TestRunner.tscn` + `TestBravo.tscn`, `FullUxAudit.tscn`, blind QA critic on Wave 2 screens (`ux_05`, `ux_14..ux_17`, `ux_20`, `ux_34`, `ux_35`, `09e`).

### Task 6: Wave 3 Migration (5 Progression / Base / Endgame Views + `UiSpriteHelper`)

**Files:**
- Modify: `client/src/ui/views/ProgressionViews.gd` (migrating Survivor's Path onto live UXML/USS `NewTrophyRoadDialog.tscn` + Raiders + Settlement)
- Modify: `client/src/ui/views/BaseAdvancedViews.gd` (`RecyclingPanel`, `AcidBathDialog`, `WorkbenchUpgradeDialog`, Furniture)
- Modify: `client/src/ui/views/DogAndVehicleViews.gd` (`DogPanel`, `TransportPanelATV`, Boat)
- Modify: `client/src/ui/views/PortAndLabViews.gd` (`GenesisReputationDialog`, `LaboratoryTerminalPerksDialog`, Port Delivery)
- Modify: `client/src/ui/views/UiSpriteHelper.gd`
- Verify: all 7 headless test suites (`415+ PASSED, 0 FAILED`) + `TestUnityUiPorter.tscn`.

### Task 7: Final `ДО | ПОСЛЕ` Collages, Full Blind Visual QA & macOS Build

**Files:**
- Create: `tools/apk_compiler/make_ui_before_after.py`
- Run `FullUxAudit.tscn` + `FinalVisualAudit.tscn` → capture `ui_before_after/after/*.png`
- Generate `ui_before_after/comparisons/*.png` side-by-side `ДО | ПОСЛЕ` collages + master overview grids
- Blind visual QA (`visual-qa-critic-v2`) across all migrated screens (`0 CRITICAL, 0 MAJOR`)
- Local git commit (`Nikita Alutis`), export & ad-hoc sign `export/macos/LDOE v2.app`.
